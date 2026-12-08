using System.Buffers.Binary;
using System.Diagnostics;
using Finex.Application.Common.Models;
using Finex.Application.Common.Observability;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.DTOs.Products;
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Catalog;
using Finex.Application.Interfaces.Persistence;
using Finex.Application.Interfaces.Products;
using Finex.Application.Mappings.Products;
using Finex.Application.Services.Catalog;
using Finex.Domain.Entities;
using Finex.Domain.Entities.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ZiggyCreatures.Caching.Fusion;

namespace Finex.Application.Services.Products;

public sealed class ProductService(
    IFinexDbContext dbContext,
    ICategoryCatalogCache catalogCache,
    IFusionCache fusionCache,
    IProductSpecValidator specValidator,
    IProductFingerprintService fingerprintService,
    IDbExceptionClassifier dbExceptionClassifier,
    ILogger<ProductService> logger) : IProductService
{
    private const int MaxIdempotencyKeyLength = 128;
    private const int MaxSearchTermLength = 100;

    private static long _catalogVersion;

    private static string ProductByIdCacheKey(int id) => $"catalog:products:id:{id}";
    private static string ProductBySkuCacheKey(string sku) => $"catalog:products:sku:{sku}";
    private static string ProductByBarcodeCacheKey(string barcode) => $"catalog:products:bc:{barcode}";
    private static string IdempotencyCacheKey(string actorScope, string key) => $"catalog:products:idem:{actorScope}:{key}";

    private static string ProductListCacheKey(
        long version,
        int? categoryId,
        ProductStatus? status,
        StorageZoneType? storageZone,
        TrackingMode? trackingMode,
        string? normalizedSearch,
        int page,
        int pageSize)
        => $"catalog:products:list:v{version}:c{categoryId}:s{status}:z{storageZone}:t{trackingMode}:q{normalizedSearch}:p{page}:ps{pageSize}";

    private sealed record IdempotentCreateEntry(string PayloadHash, ProductDetailsDto Response);

    public async Task<Result<PagedData<ProductSummaryDto>>> GetProductsAsync(
        int? categoryId = null,
        ProductStatus? status = null,
        StorageZoneType? storageZone = null,
        TrackingMode? trackingMode = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.GetProducts");
        activity?.SetTag("product.category_id", categoryId);
        activity?.SetTag("product.status", status?.ToString());
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        if (page < 1)
            return Error.Validation("Product.InvalidPage", "Page number must be greater than or equal to 1.");

        if (pageSize is < 1 or > 100)
            return Error.Validation("Product.InvalidPageSize", "Page size must be between 1 and 100.");

        if (status.HasValue && !CatalogReferenceMetadata.IsValidStatus(status.Value))
            return Error.Validation("Product.InvalidStatus", "Invalid product status filter.");

        if (storageZone.HasValue && !CatalogReferenceMetadata.IsValidStorageZone(storageZone.Value))
            return Error.Validation("Product.InvalidStorageZone", "Invalid storage zone filter.");

        if (trackingMode.HasValue && !CatalogReferenceMetadata.IsValidTrackingMode(trackingMode.Value))
            return Error.Validation("Product.InvalidTrackingMode", "Invalid tracking mode filter.");

        string? term = null;
        if (!string.IsNullOrWhiteSpace(search))
        {
            term = search.Trim();
            if (term.Length > MaxSearchTermLength)
                return Error.Validation("Product.SearchTooLong", $"Search query cannot exceed {MaxSearchTermLength} characters.");
        }

        var currentVersion = Volatile.Read(ref _catalogVersion);
        var listCacheKey = ProductListCacheKey(
            currentVersion, categoryId, status, storageZone, trackingMode, term, page, pageSize);

        var cachedList = await fusionCache.TryGetAsync<PagedData<ProductSummaryDto>>(listCacheKey, token: ct);
        if (cachedList.HasValue)
        {
            activity?.SetTag("cache.hit", true);
            activity?.SetTag("product.total_count", cachedList.Value.TotalCount);
            return cachedList.Value;
        }

        activity?.SetTag("cache.hit", false);

        var pagedData = await fusionCache.GetOrSetAsync<PagedData<ProductSummaryDto>>(
            key: listCacheKey,
            factory: async (ctx, token) =>
            {
                var versionBeforeQuery = Volatile.Read(ref _catalogVersion);
                var snapshot = await catalogCache.GetSnapshotAsync(token);

                var query = dbContext.Products.AsNoTracking();

                if (categoryId.HasValue)
                    query = query.Where(p => p.CategoryId == categoryId.Value);

                if (status.HasValue)
                    query = query.Where(p => p.Status == status.Value);

                if (storageZone.HasValue)
                    query = query.Where(p => p.PhysicalProperties.StorageZone == storageZone.Value);

                if (trackingMode.HasValue)
                    query = query.Where(p => p.TrackingMode == trackingMode.Value);

                if (term is not null)
                {
                    var upperTerm = term.ToUpperInvariant();
                    query = query.Where(p =>
                        p.Sku.StartsWith(upperTerm) ||
                        (p.UnitBarcode != null && p.UnitBarcode == term) ||
                        (p.CartonBarcode != null && p.CartonBarcode == term) ||
                        p.Name.Contains(term));
                }

                var totalCount = await query.CountAsync(token);

                List<ProductSummaryDto> items;
                if (totalCount == 0)
                {
                    items = [];
                }
                else
                {
                    var rows = await query
                        .OrderBy(p => p.Name)
                        .ThenBy(p => p.Id)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .Select(ProductProjections.ToSummaryRow)
                        .ToListAsync(token);

                    items = new List<ProductSummaryDto>(rows.Count);
                    foreach (var row in rows)
                        items.Add(row.HydrateSummary(snapshot.ById));
                }

                if (Volatile.Read(ref _catalogVersion) != versionBeforeQuery)
                    ctx.Options.SetDuration(TimeSpan.Zero);

                return new PagedData<ProductSummaryDto>(items, page, pageSize, totalCount);
            },
            options => options
                .SetDuration(TimeSpan.FromSeconds(25))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(850), TimeSpan.FromSeconds(5)),
            token: ct);

        activity?.SetTag("product.total_count", pagedData.TotalCount);
        logger.LogDebug("Retrieved {Count} of {Total} products.", pagedData.Items.Count, pagedData.TotalCount);
        return pagedData;
    }

    public async Task<Result<ProductDetailsDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.GetProductById");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        var dto = await GetCachedDetailsAsync(
            ProductByIdCacheKey(id),
            activity,
            token => dbContext.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(ProductProjections.ToDetailsRow)
                .FirstOrDefaultAsync(token),
            ct);

        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.NotFound");
            return Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");
        }

        return dto;
    }

    public async Task<Result<ProductDetailsDto>> GetProductBySkuAsync(string sku, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.GetProductBySku");

        if (string.IsNullOrWhiteSpace(sku))
            return Error.Validation("Product.InvalidSku", "SKU is required.");

        var normalizedSku = sku.Trim().ToUpperInvariant();
        activity?.SetTag("product.sku", normalizedSku);

        var dto = await GetCachedDetailsAsync(
            ProductBySkuCacheKey(normalizedSku),
            activity,
            token => dbContext.Products
                .AsNoTracking()
                .Where(p => p.Sku == normalizedSku)
                .Select(ProductProjections.ToDetailsRow)
                .FirstOrDefaultAsync(token),
            ct);

        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.NotFound");
            return Error.NotFound("Product.NotFound", $"Product with SKU '{normalizedSku}' was not found.");
        }

        return dto;
    }

    public async Task<Result<ProductDetailsDto>> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.GetProductByBarcode");

        if (string.IsNullOrWhiteSpace(barcode))
            return Error.Validation("Product.InvalidBarcode", "Barcode is required.");

        var normalizedBarcode = barcode.Trim();
        activity?.SetTag("product.barcode", normalizedBarcode);

        var dto = await GetCachedDetailsAsync(
            ProductByBarcodeCacheKey(normalizedBarcode),
            activity,
            token =>
            {
                var unitMatch = dbContext.Products
                    .AsNoTracking()
                    .Where(p => p.UnitBarcode == normalizedBarcode)
                    .Select(ProductProjections.ToDetailsRow);

                var cartonMatch = dbContext.Products
                    .AsNoTracking()
                    .Where(p => p.CartonBarcode == normalizedBarcode)
                    .Select(ProductProjections.ToDetailsRow);

                return unitMatch.Concat(cartonMatch).FirstOrDefaultAsync(token);
            },
            ct);

        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.NotFound");
            return Error.NotFound("Product.NotFound", $"Product with barcode '{normalizedBarcode}' was not found.");
        }

        return dto;
    }

    public async Task<Result<ProductDetailsDto>> CreateProductAsync(
        CreateProductDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.CreateProduct");
        var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        activity?.SetTag("product.sku", normalizedSku);
        activity?.SetTag("product.category_id", dto.CategoryId);

        var categoryResult = await ResolveCategoryAndSchemaAsync(dto.CategoryId, ct);
        if (categoryResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, categoryResult.Error.Code);
            return categoryResult.Error;
        }

        var (categoryNode, effectiveSchema) = categoryResult.Value;
        var targetStatus = dto.ActivateImmediately ? ProductStatus.Active : ProductStatus.Draft;

        var specsResult = specValidator.ValidateAndNormalizeSpecs(
            dto.TechnicalSpecs,
            effectiveSchema,
            enforceRequired: targetStatus == ProductStatus.Active);

        if (specsResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, specsResult.Error.Code);
            return specsResult.Error;
        }

        var normalizedUnitBarcode = NormalizeOptional(dto.UnitBarcode);
        var normalizedCartonBarcode = NormalizeOptional(dto.CartonBarcode);

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength ||
                trimmedKey.AsSpan().IndexOfAnyExcept(CatalogReferenceMetadata.AllowedIdempotencyKeyChars) >= 0)
            {
                return Error.Validation(
                    "Product.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = fingerprintService.ComputeActorScopeHash(actorId);
            scopedIdemCacheKey = IdempotencyCacheKey(actorScope, trimmedKey);
            requestFingerprint = fingerprintService.ComputeCanonicalCreateFingerprint(
                dto,
                normalizedSku,
                normalizedUnitBarcode,
                normalizedCartonBarcode,
                specsResult.Value);

            var cachedIdem = await fusionCache.TryGetAsync<IdempotentCreateEntry>(scopedIdemCacheKey, token: ct);
            if (cachedIdem.HasValue)
            {
                if (!string.Equals(cachedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "Product.IdempotencyKeyReused");
                    return Error.Conflict(
                        "Product.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return cachedIdem.Value.Response;
            }
        }

        var physicalProps = new PhysicalProperties(
            dto.PhysicalProperties.GrossWeightGrams,
            dto.PhysicalProperties.NetWeightGrams,
            dto.PhysicalProperties.LengthCm,
            dto.PhysicalProperties.WidthCm,
            dto.PhysicalProperties.HeightCm,
            dto.PhysicalProperties.PackagingType,
            dto.PhysicalProperties.PackCapacity,
            dto.PhysicalProperties.StorageZone,
            dto.PhysicalProperties.CartonsPerPallet);

        var product = new Product
        {
            Sku = normalizedSku,
            UnitBarcode = normalizedUnitBarcode,
            CartonBarcode = normalizedCartonBarcode,
            Name = dto.Name.Trim(),
            Description = NormalizeOptional(dto.Description),
            CategoryId = dto.CategoryId,
            PhysicalProperties = physicalProps,
            TechnicalSpecs = specsResult.Value,
            TrackingMode = dto.TrackingMode,
            ShelfLifeDays = dto.ShelfLifeDays,
            MaxStackLayers = dto.MaxStackLayers,
            MinStockLevel = dto.MinStockLevel,
            Status = targetStatus,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        try
        {
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out var target))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.DuplicateConflict");
            return MapDuplicateConflictError(target, normalizedSku, normalizedUnitBarcode, normalizedCartonBarcode);
        }

        Interlocked.Increment(ref _catalogVersion);
        await InvalidateProductKeysAsync(
            product.Id,
            oldSku: null,
            newSku: product.Sku,
            oldUnitBarcode: null,
            newUnitBarcode: product.UnitBarcode,
            oldCartonBarcode: null,
            newCartonBarcode: product.CartonBarcode,
            ct);

        var detailsDto = product.ToDetailsDtoWithCategory(categoryNode.Code, categoryNode.Name);

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateEntry(requestFingerprint, detailsDto),
                options => options.SetDuration(TimeSpan.FromHours(24)),
                token: ct);
        }

        activity?.SetTag("product.id", product.Id);
        logger.LogInformation(
            "Created product {ProductId} ({Sku}) with status {Status}.",
            product.Id, product.Sku, product.Status);

        return detailsDto;
    }

    public async Task<Result<ProductDetailsDto>> UpdateProductAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.UpdateProduct");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        if (!TryDecodeRowVersion(dto.RowVersion, out var clientRowVersion))
            return Error.Validation("Product.InvalidRowVersion", "RowVersion must be a valid non-zero concurrency token.");

        var categoryResult = await ResolveCategoryAndSchemaAsync(dto.CategoryId, ct);
        if (categoryResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, categoryResult.Error.Code);
            return categoryResult.Error;
        }

        var (categoryNode, effectiveSchema) = categoryResult.Value;

        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product is null)
            return Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");

        if (product.Status == ProductStatus.Archived)
            return Error.Conflict("Product.ArchivedLocked", "Archived products cannot be modified.");

        var shelfLifeResult = ValidateActiveShelfLifeRule(dto.TrackingMode, dto.ShelfLifeDays, product.Status);
        if (shelfLifeResult.IsFailure)
            return shelfLifeResult.Error;

        var specsResult = specValidator.ValidateAndNormalizeSpecs(
            dto.TechnicalSpecs,
            effectiveSchema,
            enforceRequired: product.Status == ProductStatus.Active);

        if (specsResult.IsFailure)
            return specsResult.Error;

        var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        var normalizedUnitBarcode = NormalizeOptional(dto.UnitBarcode);
        var normalizedCartonBarcode = NormalizeOptional(dto.CartonBarcode);

        var oldSku = product.Sku;
        var oldUnitBarcode = product.UnitBarcode;
        var oldCartonBarcode = product.CartonBarcode;

        dbContext.Products.Entry(product).Property(p => p.RowVersion).OriginalValue = clientRowVersion;

        product.Sku = normalizedSku;
        product.UnitBarcode = normalizedUnitBarcode;
        product.CartonBarcode = normalizedCartonBarcode;
        product.Name = dto.Name.Trim();
        product.Description = NormalizeOptional(dto.Description);
        product.CategoryId = dto.CategoryId;
        product.PhysicalProperties = new PhysicalProperties(
            dto.PhysicalProperties.GrossWeightGrams,
            dto.PhysicalProperties.NetWeightGrams,
            dto.PhysicalProperties.LengthCm,
            dto.PhysicalProperties.WidthCm,
            dto.PhysicalProperties.HeightCm,
            dto.PhysicalProperties.PackagingType,
            dto.PhysicalProperties.PackCapacity,
            dto.PhysicalProperties.StorageZone,
            dto.PhysicalProperties.CartonsPerPallet);
        product.TechnicalSpecs = specsResult.Value;
        product.TrackingMode = dto.TrackingMode;
        product.ShelfLifeDays = dto.ShelfLifeDays;
        product.MaxStackLayers = dto.MaxStackLayers;
        product.MinStockLevel = dto.MinStockLevel;
        product.UpdatedAtUtc = DateTimeOffset.UtcNow;

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.ConcurrencyConflict");
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified by another user. Reload and retry.");
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out var target))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.DuplicateConflict");
            return MapDuplicateConflictError(target, normalizedSku, normalizedUnitBarcode, normalizedCartonBarcode);
        }

        Interlocked.Increment(ref _catalogVersion);
        await InvalidateProductKeysAsync(
            id,
            oldSku,
            normalizedSku,
            oldUnitBarcode,
            normalizedUnitBarcode,
            oldCartonBarcode,
            normalizedCartonBarcode,
            ct);

        logger.LogInformation("Updated product {ProductId} ({Sku}).", id, product.Sku);
        return product.ToDetailsDtoWithCategory(categoryNode.Code, categoryNode.Name);
    }

    public async Task<Result> ActivateProductAsync(int id, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("ProductService.ActivateProduct");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product is null)
            return Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");

        if (product.Status == ProductStatus.Active)
            return Result.Success();

        if (product.Status == ProductStatus.Archived)
            return Error.Conflict("Product.InvalidStateTransition", "Archived products cannot be activated.");

        var shelfLifeResult = ValidateActiveShelfLifeRule(
            product.TrackingMode, product.ShelfLifeDays, ProductStatus.Active);
        if (shelfLifeResult.IsFailure)
            return shelfLifeResult.Error;

        var categoryResult = await ResolveCategoryAndSchemaAsync(product.CategoryId, ct);
        if (categoryResult.IsFailure)
            return categoryResult.Error;

        var (_, effectiveSchema) = categoryResult.Value;

        var specsResult = specValidator.ValidateAndNormalizeSpecs(
            product.TechnicalSpecs, effectiveSchema, enforceRequired: true);
        if (specsResult.IsFailure)
            return specsResult.Error;

        product.TechnicalSpecs = specsResult.Value;
        product.Status = ProductStatus.Active;
        product.UpdatedAtUtc = DateTimeOffset.UtcNow;

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified concurrently. Please retry.");
        }

        Interlocked.Increment(ref _catalogVersion);
        await InvalidateProductKeysAsync(
            id, product.Sku, product.Sku, product.UnitBarcode, product.UnitBarcode, product.CartonBarcode, product.CartonBarcode, ct);

        logger.LogInformation("Activated product {ProductId} ({Sku}).", id, product.Sku);
        return Result.Success();
    }

    public Task<Result> DiscontinueProductAsync(int id, CancellationToken ct = default)
        => TransitionSimpleStatusAsync(
            id,
            targetStatus: ProductStatus.Discontinued,
            requiredCurrentStatus: ProductStatus.Active,
            invalidTransitionMessage: "Only Active products can be discontinued.",
            operationName: "ProductService.DiscontinueProduct",
            ct);

    public Task<Result> ArchiveProductAsync(int id, CancellationToken ct = default)
        => TransitionSimpleStatusAsync(
            id,
            targetStatus: ProductStatus.Archived,
            requiredCurrentStatus: null,
            invalidTransitionMessage: "Product cannot be archived.",
            operationName: "ProductService.ArchiveProduct",
            ct);

    private async Task<Result> TransitionSimpleStatusAsync(
        int id,
        ProductStatus targetStatus,
        ProductStatus? requiredCurrentStatus,
        string invalidTransitionMessage,
        string operationName,
        CancellationToken ct)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(operationName);
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        var meta = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new { p.Status, p.Sku, p.UnitBarcode, p.CartonBarcode, p.RowVersion })
            .FirstOrDefaultAsync(ct);

        if (meta is null)
            return Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");

        if (meta.Status == targetStatus)
            return Result.Success();

        if (requiredCurrentStatus.HasValue && meta.Status != requiredCurrentStatus.Value)
            return Error.Conflict("Product.InvalidStateTransition", invalidTransitionMessage);

        var now = DateTimeOffset.UtcNow;
        var affected = await dbContext.Products
            .Where(p => p.Id == id && p.RowVersion == meta.RowVersion)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.Status, targetStatus)
                .SetProperty(p => p.UpdatedAtUtc, now),
                ct);

        if (affected == 0)
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified concurrently. Please retry.");

        Interlocked.Increment(ref _catalogVersion);
        await InvalidateProductKeysAsync(
            id, meta.Sku, meta.Sku, meta.UnitBarcode, meta.UnitBarcode, meta.CartonBarcode, meta.CartonBarcode, ct);

        logger.LogInformation("Transitioned product {ProductId} ({Sku}) to {Status}.", id, meta.Sku, targetStatus);
        return Result.Success();
    }

    private async Task<ProductDetailsDto?> GetCachedDetailsAsync(
        string cacheKey,
        Activity? activity,
        Func<CancellationToken, Task<ProductDetailsRow?>> queryFunc,
        CancellationToken ct)
    {
        var cached = await fusionCache.TryGetAsync<ProductDetailsDto>(cacheKey, token: ct);
        if (cached.HasValue)
        {
            activity?.SetTag("cache.hit", true);
            return cached.Value;
        }

        activity?.SetTag("cache.hit", false);

        return await fusionCache.GetOrSetAsync<ProductDetailsDto?>(
            key: cacheKey,
            factory: async (ctx, token) =>
            {
                var versionBeforeQuery = Volatile.Read(ref _catalogVersion);
                var row = await queryFunc(token);

                if (row is null)
                {
                    ctx.Options.SetDuration(TimeSpan.Zero);
                    return null;
                }

                var snapshot = await catalogCache.GetSnapshotAsync(token);
                var dto = row.HydrateDetails(snapshot.ById);

                if (Volatile.Read(ref _catalogVersion) != versionBeforeQuery)
                    ctx.Options.SetDuration(TimeSpan.Zero);

                return dto;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(10))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(true, TimeSpan.FromHours(1), TimeSpan.FromSeconds(15))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(850), TimeSpan.FromSeconds(5)),
            token: ct);
    }

    private async Task InvalidateProductKeysAsync(
        int id,
        string? oldSku,
        string newSku,
        string? oldUnitBarcode,
        string? newUnitBarcode,
        string? oldCartonBarcode,
        string? newCartonBarcode,
        CancellationToken ct)
    {
        await fusionCache.RemoveAsync(ProductByIdCacheKey(id), token: ct);
        await fusionCache.RemoveAsync(ProductBySkuCacheKey(newSku), token: ct);

        if (!string.IsNullOrEmpty(oldSku) && !string.Equals(oldSku, newSku, StringComparison.Ordinal))
            await fusionCache.RemoveAsync(ProductBySkuCacheKey(oldSku), token: ct);

        if (!string.IsNullOrEmpty(newUnitBarcode))
            await fusionCache.RemoveAsync(ProductByBarcodeCacheKey(newUnitBarcode), token: ct);

        if (!string.IsNullOrEmpty(oldUnitBarcode) && !string.Equals(oldUnitBarcode, newUnitBarcode, StringComparison.Ordinal))
            await fusionCache.RemoveAsync(ProductByBarcodeCacheKey(oldUnitBarcode), token: ct);

        if (!string.IsNullOrEmpty(newCartonBarcode))
            await fusionCache.RemoveAsync(ProductByBarcodeCacheKey(newCartonBarcode), token: ct);

        if (!string.IsNullOrEmpty(oldCartonBarcode) && !string.Equals(oldCartonBarcode, newCartonBarcode, StringComparison.Ordinal))
            await fusionCache.RemoveAsync(ProductByBarcodeCacheKey(oldCartonBarcode), token: ct);
    }

    private async Task<Result<(CategorySnapshotNode Category, EffectiveCategorySchemaDto Schema)>> ResolveCategoryAndSchemaAsync(
        int categoryId,
        CancellationToken ct)
    {
        var snapshot = await catalogCache.GetSnapshotAsync(ct);

        if (!snapshot.ById.TryGetValue(categoryId, out var categoryNode))
            return Error.NotFound("Product.CategoryNotFound", $"Product category with ID '{categoryId}' was not found.");

        if (!categoryNode.IsActive)
            return Error.Conflict("Product.InactiveCategory", $"Category '{categoryNode.Code}' is inactive.");

        if (!snapshot.EffectiveSchemaById.TryGetValue(categoryId, out var effectiveSchema) || effectiveSchema is null)
            return Error.Validation("Product.MissingCategorySchema", $"No attribute schema could be resolved for category '{categoryNode.Code}'.");

        return (categoryNode, effectiveSchema);
    }

    private static Result ValidateActiveShelfLifeRule(
        TrackingMode trackingMode,
        int? shelfLifeDays,
        ProductStatus status)
    {
        if (status == ProductStatus.Active &&
            trackingMode == TrackingMode.BatchAndExpiry &&
            shelfLifeDays is not > 0)
        {
            return Error.Validation(
                "Product.ShelfLifeRequired",
                "ShelfLifeDays must be greater than 0 for active BatchAndExpiry products.");
        }

        return Result.Success();
    }

    private static Error MapDuplicateConflictError(
        UniqueConstraintTarget target,
        string sku,
        string? unitBarcode,
        string? cartonBarcode)
        => target switch
        {
            UniqueConstraintTarget.Sku => Error.Conflict(
                "Product.DuplicateSku", $"A product with SKU '{sku}' already exists."),
            UniqueConstraintTarget.UnitBarcode => Error.Conflict(
                "Product.DuplicateUnitBarcode", $"Unit barcode '{unitBarcode}' is already assigned to another product."),
            UniqueConstraintTarget.CartonBarcode => Error.Conflict(
                "Product.DuplicateCartonBarcode", $"Carton barcode '{cartonBarcode}' is already assigned to another product."),
            _ => Error.Conflict(
                "Product.DuplicateConflict", "A product with the same SKU or barcode already exists.")
        };

    private static bool TryDecodeRowVersion(string rowVersionBase64, out byte[] rowVersion)
    {
        rowVersion = [];
        if (string.IsNullOrWhiteSpace(rowVersionBase64))
            return false;

        Span<byte> buffer = stackalloc byte[8];
        if (!Convert.TryFromBase64String(rowVersionBase64, buffer, out var bytesWritten) || bytesWritten != 8)
            return false;

        if (BinaryPrimitives.ReadUInt64BigEndian(buffer) == 0)
            return false;

        rowVersion = buffer.ToArray();
        return true;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}