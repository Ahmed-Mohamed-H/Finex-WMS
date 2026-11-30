using Finex.Application.Common.Models;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.DTOs.Products;
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Catalog;
using Finex.Application.Interfaces.Products;
using Finex.Application.Mappings.Products;
using Finex.Application.Services.Catalog;
using Finex.Domain.Entities;
using Finex.Domain.Enums.Catalog;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Catalog;
using Finex.Domain.ValueObjects.Products;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ZiggyCreatures.Caching.Fusion;

namespace Finex.Application.Services.Products;

public sealed class ProductService(
    IFinexDbContext dbContext,
    ICategoryCatalogCache catalogCache,
    IFusionCache fusionCache,
    ILogger<ProductService> logger) : IProductService
{
    private const int MaxIdempotencyKeyLength = 128;

    private static readonly Regex ValidIdempotencyKeyRegex = new(
        "^[A-Za-z0-9._-]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly ActivitySource ProductActivitySource = new("Finex.WMS.API");

    private static string ProductByIdCacheKey(int id) => $"catalog:products:id:{id}";
    private static string IdempotencyCacheKey(string actorScope, string key) => $"catalog:products:idempotency:{actorScope}:{key}";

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
        using var activity = StartActivity("ProductService.GetProducts");
        activity?.SetTag("product.category_id", categoryId);
        activity?.SetTag("product.status", status?.ToString());
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        if (page < 1)
            return Error.Validation("Product.InvalidPage", "Page number must be greater than or equal to 1.");

        if (pageSize is < 1 or > 100)
            return Error.Validation("Product.InvalidPageSize", "Page size must be between 1 and 100.");

        if (status.HasValue && !Enum.IsDefined(status.Value))
            return Error.Validation("Product.InvalidStatus", "Invalid product status filter.");

        if (storageZone.HasValue && !Enum.IsDefined(storageZone.Value))
            return Error.Validation("Product.InvalidStorageZone", "Invalid storage zone filter.");

        if (trackingMode.HasValue && !Enum.IsDefined(trackingMode.Value))
            return Error.Validation("Product.InvalidTrackingMode", "Invalid tracking mode filter.");

        var query = dbContext.Products.AsNoTracking();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        if (storageZone.HasValue)
            query = query.Where(p => p.PhysicalProperties.StorageZone == storageZone.Value);

        if (trackingMode.HasValue)
            query = query.Where(p => p.TrackingMode == trackingMode.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Sku.StartsWith(term) ||
                (p.UnitBarcode != null && p.UnitBarcode == term) ||
                (p.CartonBarcode != null && p.CartonBarcode == term) ||
                p.Name.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);

        var items = totalCount == 0
            ? []
            : await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductSummaryDto(
                    p.Id,
                    p.Sku,
                    p.UnitBarcode,
                    p.CartonBarcode,
                    p.Name,
                    p.CategoryId,
                    p.Category.Code,
                    p.Category.Name,
                    p.PhysicalProperties.PackagingType,
                    p.PhysicalProperties.PackCapacity,
                    p.PhysicalProperties.StorageZone,
                    p.TrackingMode,
                    p.Status))
                .ToListAsync(ct);

        activity?.SetTag("product.total_count", totalCount);
        logger.LogDebug("Retrieved {Count} of {Total} products.", items.Count, totalCount);

        return new PagedData<ProductSummaryDto>(items, page, pageSize, totalCount);
    }

    public async Task<Result<ProductDetailsDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.GetProductById");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        var cacheKey = ProductByIdCacheKey(id);
        var cacheHit = true;

        var dto = await fusionCache.GetOrSetAsync<ProductDetailsDto?>(
            key: cacheKey,
            factory: async (ctx, token) =>
            {
                cacheHit = false;
                var entity = await dbContext.Products
                    .AsNoTracking()
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id, token);

                if (entity is null)
                {
                    ctx.Options.SetDuration(TimeSpan.Zero);
                    return null;
                }

                return entity.ToDetailsDto();
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(15))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(true, TimeSpan.FromHours(1), TimeSpan.FromSeconds(10))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(5)),
            token: ct);

        activity?.SetTag("cache.hit", cacheHit);

        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.NotFound");
            logger.LogWarning("Product {ProductId} was not found.", id);
            return Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");
        }

        return dto;
    }

    public async Task<Result<ProductDetailsDto>> GetProductBySkuAsync(string sku, CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.GetProductBySku");

        if (string.IsNullOrWhiteSpace(sku))
            return Error.Validation("Product.InvalidSku", "SKU is required.");

        var normalizedSku = sku.Trim().ToUpperInvariant();
        activity?.SetTag("product.sku", normalizedSku);

        var entity = await dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Sku == normalizedSku, ct);

        if (entity is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.NotFound");
            return Error.NotFound("Product.NotFound", $"Product with SKU '{normalizedSku}' was not found.");
        }

        return entity.ToDetailsDto();
    }

    public async Task<Result<ProductDetailsDto>> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.GetProductByBarcode");

        if (string.IsNullOrWhiteSpace(barcode))
            return Error.Validation("Product.InvalidBarcode", "Barcode is required.");

        var normalizedBarcode = barcode.Trim();
        activity?.SetTag("product.barcode", normalizedBarcode);

        var entity = await dbContext.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(
                p => p.UnitBarcode == normalizedBarcode || p.CartonBarcode == normalizedBarcode,
                ct);

        if (entity is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.NotFound");
            return Error.NotFound("Product.NotFound", $"Product with barcode '{normalizedBarcode}' was not found.");
        }

        return entity.ToDetailsDto();
    }

    public async Task<Result<ProductDetailsDto>> CreateProductAsync(
        CreateProductDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.CreateProduct");
        var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        activity?.SetTag("product.sku", normalizedSku);
        activity?.SetTag("product.category_id", dto.CategoryId);

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength || !ValidIdempotencyKeyRegex.IsMatch(trimmedKey))
            {
                return Error.Validation(
                    "Product.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = NormalizeActorScope(actorId);
            scopedIdemCacheKey = IdempotencyCacheKey(actorScope, trimmedKey);
            requestFingerprint = ComputeCreateFingerprint(dto);

            var cached = await fusionCache.TryGetAsync<IdempotentCreateEntry>(scopedIdemCacheKey, token: ct);
            if (cached.HasValue)
            {
                if (!string.Equals(cached.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "Product.IdempotencyKeyReused");
                    logger.LogWarning(
                        "Rejected CreateProduct request: Idempotency-Key '{IdempotencyKey}' for actor '{ActorScope}' was reused with a different payload.",
                        trimmedKey,
                        actorScope);

                    return Error.Conflict(
                        "Product.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                logger.LogInformation("Replayed idempotent CreateProduct request for SKU {Sku}.", normalizedSku);
                return cached.Value.Response;
            }
        }

        var categoryResult = await ResolveCategoryAndSchemaAsync(dto.CategoryId, ct);
        if (categoryResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, categoryResult.Error.Code);
            return categoryResult.Error;
        }

        var (categoryNode, effectiveSchema) = categoryResult.Value;
        var targetStatus = dto.ActivateImmediately ? ProductStatus.Active : ProductStatus.Draft;

        var specsResult = ValidateAndNormalizeSpecs(
            dto.TechnicalSpecs,
            effectiveSchema,
            enforceRequired: targetStatus == ProductStatus.Active);

        if (specsResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, specsResult.Error.Code);
            logger.LogWarning("Product creation rejected ({ErrorCode}) for SKU {Sku}.", specsResult.Error.Code, normalizedSku);
            return specsResult.Error;
        }

        var normalizedUnitBarcode = NormalizeOptional(dto.UnitBarcode);
        var normalizedCartonBarcode = NormalizeOptional(dto.CartonBarcode);

        var uniquenessResult = await CheckUniquenessSingleRoundTripAsync(
            normalizedSku,
            normalizedUnitBarcode,
            normalizedCartonBarcode,
            excludeProductId: null,
            ct);

        if (uniquenessResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, uniquenessResult.Error.Code);
            logger.LogWarning("Product creation rejected ({ErrorCode}) for SKU {Sku}.", uniquenessResult.Error.Code, normalizedSku);
            return uniquenessResult.Error;
        }

        PhysicalProperties physicalProps;
        try
        {
            physicalProps = new PhysicalProperties(
                dto.PhysicalProperties.GrossWeightGrams,
                dto.PhysicalProperties.NetWeightGrams,
                dto.PhysicalProperties.LengthCm,
                dto.PhysicalProperties.WidthCm,
                dto.PhysicalProperties.HeightCm,
                dto.PhysicalProperties.PackagingType,
                dto.PhysicalProperties.PackCapacity,
                dto.PhysicalProperties.StorageZone,
                dto.PhysicalProperties.CartonsPerPallet);
        }
        catch (ArgumentException ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.InvalidPhysicalProperties");
            logger.LogWarning(ex, "Invalid physical properties for SKU {Sku}.", normalizedSku);
            return Error.Validation("Product.InvalidPhysicalProperties", "Physical properties values are invalid.");
        }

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
            await dbContext.ExecuteInTransactionAsync(async token =>
            {
                dbContext.Products.Add(product);
                await dbContext.SaveChangesAsync(token);
            }, ct);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.DuplicateConflict");
            logger.LogWarning(ex, "Unique constraint conflict while creating product {Sku}.", normalizedSku);
            return Error.Conflict("Product.DuplicateConflict", "A product with the same SKU or barcode already exists.");
        }

        var detailsDto = product.ToDetailsDtoWithCategory(categoryNode.Code, categoryNode.Name);

        await fusionCache.SetAsync(
            ProductByIdCacheKey(product.Id),
            detailsDto,
            options => options.SetDuration(TimeSpan.FromMinutes(15)),
            token: ct);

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
            "Created product {ProductId} ({Sku}) with status {Status} under category {CategoryCode}.",
            product.Id,
            product.Sku,
            product.Status,
            categoryNode.Code);

        return detailsDto;
    }

    public async Task<Result<ProductDetailsDto>> UpdateProductAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.UpdateProduct");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        if (!TryDecodeRowVersion(dto.RowVersion, out var clientRowVersion))
            return Error.Validation("Product.InvalidRowVersion", "RowVersion must be a valid concurrency token.");

        var categoryResult = await ResolveCategoryAndSchemaAsync(dto.CategoryId, ct);
        if (categoryResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, categoryResult.Error.Code);
            return categoryResult.Error;
        }

        var (categoryNode, effectiveSchema) = categoryResult.Value;
        var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        var normalizedUnitBarcode = NormalizeOptional(dto.UnitBarcode);
        var normalizedCartonBarcode = NormalizeOptional(dto.CartonBarcode);

        var uniquenessResult = await CheckUniquenessSingleRoundTripAsync(
            normalizedSku,
            normalizedUnitBarcode,
            normalizedCartonBarcode,
            excludeProductId: id,
            ct);

        if (uniquenessResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, uniquenessResult.Error.Code);
            return uniquenessResult.Error;
        }

        Product? updatedProduct = null;
        Error? domainError = null;

        try
        {
            await dbContext.ExecuteInTransactionAsync(async token =>
            {
                var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, token);
                if (product is null)
                {
                    domainError = Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");
                    return;
                }

                if (product.Status == ProductStatus.Archived)
                {
                    domainError = Error.Conflict("Product.ArchivedLocked", "Archived products cannot be modified.");
                    return;
                }

                var specsResult = ValidateAndNormalizeSpecs(
                    dto.TechnicalSpecs,
                    effectiveSchema,
                    enforceRequired: product.Status == ProductStatus.Active);

                if (specsResult.IsFailure)
                {
                    domainError = specsResult.Error;
                    return;
                }

                PhysicalProperties physicalProps;
                try
                {
                    physicalProps = new PhysicalProperties(
                        dto.PhysicalProperties.GrossWeightGrams,
                        dto.PhysicalProperties.NetWeightGrams,
                        dto.PhysicalProperties.LengthCm,
                        dto.PhysicalProperties.WidthCm,
                        dto.PhysicalProperties.HeightCm,
                        dto.PhysicalProperties.PackagingType,
                        dto.PhysicalProperties.PackCapacity,
                        dto.PhysicalProperties.StorageZone,
                        dto.PhysicalProperties.CartonsPerPallet);
                }
                catch (ArgumentException ex)
                {
                    logger.LogWarning(ex, "Invalid physical properties while updating product {ProductId}.", id);
                    domainError = Error.Validation("Product.InvalidPhysicalProperties", "Physical properties values are invalid.");
                    return;
                }

                dbContext.Products.Entry(product).Property(p => p.RowVersion).OriginalValue = clientRowVersion;

                product.Sku = normalizedSku;
                product.UnitBarcode = normalizedUnitBarcode;
                product.CartonBarcode = normalizedCartonBarcode;
                product.Name = dto.Name.Trim();
                product.Description = NormalizeOptional(dto.Description);
                product.CategoryId = dto.CategoryId;
                product.PhysicalProperties = physicalProps;
                product.TechnicalSpecs = specsResult.Value;
                product.TrackingMode = dto.TrackingMode;
                product.ShelfLifeDays = dto.ShelfLifeDays;
                product.MaxStackLayers = dto.MaxStackLayers;
                product.MinStockLevel = dto.MinStockLevel;
                product.UpdatedAtUtc = DateTimeOffset.UtcNow;

                await dbContext.SaveChangesAsync(token);
                updatedProduct = product;
            }, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.ConcurrencyConflict");
            logger.LogWarning("Concurrency conflict while updating product {ProductId}.", id);
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified by another user. Reload and retry.");
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Product.DuplicateConflict");
            logger.LogWarning(ex, "Unique constraint conflict while updating product {ProductId}.", id);
            return Error.Conflict("Product.DuplicateConflict", "A product with the same SKU or barcode already exists.");
        }

        if (domainError is not null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, domainError.Code);
            return domainError;
        }

        var detailsDto = updatedProduct!.ToDetailsDtoWithCategory(categoryNode.Code, categoryNode.Name);

        await fusionCache.SetAsync(
            ProductByIdCacheKey(id),
            detailsDto,
            options => options.SetDuration(TimeSpan.FromMinutes(15)),
            token: ct);

        logger.LogInformation("Updated product {ProductId} ({Sku}).", id, updatedProduct.Sku);
        return detailsDto;
    }

    public async Task<Result> ActivateProductAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.ActivateProduct");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        Error? stateError = null;
        string? sku = null;

        try
        {
            await dbContext.ExecuteInTransactionAsync(async token =>
            {
                var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, token);
                if (product is null)
                {
                    stateError = Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");
                    return;
                }

                if (product.Status == ProductStatus.Active)
                {
                    sku = product.Sku;
                    return;
                }

                if (product.Status == ProductStatus.Archived)
                {
                    stateError = Error.Conflict("Product.InvalidStateTransition", "Archived products cannot be activated.");
                    return;
                }

                var categoryResult = await ResolveCategoryAndSchemaAsync(product.CategoryId, token);
                if (categoryResult.IsFailure)
                {
                    stateError = categoryResult.Error;
                    return;
                }

                var (_, effectiveSchema) = categoryResult.Value;

                var specsResult = ValidateAndNormalizeSpecs(product.TechnicalSpecs, effectiveSchema, enforceRequired: true);
                if (specsResult.IsFailure)
                {
                    stateError = specsResult.Error;
                    return;
                }

                if (product.TrackingMode == TrackingMode.BatchAndExpiry && product.ShelfLifeDays is not > 0)
                {
                    stateError = Error.Validation("Product.ShelfLifeRequired", "ShelfLifeDays must be greater than 0 for BatchAndExpiry products.");
                    return;
                }

                product.TechnicalSpecs = specsResult.Value;
                product.Status = ProductStatus.Active;
                product.UpdatedAtUtc = DateTimeOffset.UtcNow;

                await dbContext.SaveChangesAsync(token);
                sku = product.Sku;
            }, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified concurrently. Please retry.");
        }

        if (stateError is not null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, stateError.Code);
            return stateError;
        }

        await fusionCache.RemoveAsync(ProductByIdCacheKey(id), token: ct);
        logger.LogInformation("Activated product {ProductId} ({Sku}).", id, sku);
        return Result.Success();
    }

    public async Task<Result> DiscontinueProductAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.DiscontinueProduct");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        Error? stateError = null;
        string? sku = null;

        try
        {
            await dbContext.ExecuteInTransactionAsync(async token =>
            {
                var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, token);
                if (product is null)
                {
                    stateError = Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");
                    return;
                }

                if (product.Status == ProductStatus.Discontinued)
                {
                    sku = product.Sku;
                    return;
                }

                if (product.Status != ProductStatus.Active)
                {
                    stateError = Error.Conflict("Product.InvalidStateTransition", "Only Active products can be discontinued.");
                    return;
                }

                product.Status = ProductStatus.Discontinued;
                product.UpdatedAtUtc = DateTimeOffset.UtcNow;

                await dbContext.SaveChangesAsync(token);
                sku = product.Sku;
            }, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified concurrently. Please retry.");
        }

        if (stateError is not null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, stateError.Code);
            return stateError;
        }

        await fusionCache.RemoveAsync(ProductByIdCacheKey(id), token: ct);
        logger.LogInformation("Discontinued product {ProductId} ({Sku}).", id, sku);
        return Result.Success();
    }

    public async Task<Result> ArchiveProductAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("ProductService.ArchiveProduct");
        activity?.SetTag("product.id", id);

        if (id < 1)
            return Error.Validation("Product.InvalidId", "Product ID must be a positive integer.");

        Error? stateError = null;
        string? sku = null;

        try
        {
            await dbContext.ExecuteInTransactionAsync(async token =>
            {
                var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, token);
                if (product is null)
                {
                    stateError = Error.NotFound("Product.NotFound", $"Product with ID '{id}' was not found.");
                    return;
                }

                if (product.Status == ProductStatus.Archived)
                {
                    sku = product.Sku;
                    return;
                }

                product.Status = ProductStatus.Archived;
                product.UpdatedAtUtc = DateTimeOffset.UtcNow;

                await dbContext.SaveChangesAsync(token);
                sku = product.Sku;
            }, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Error.Conflict("Product.ConcurrencyConflict", "The product was modified concurrently. Please retry.");
        }

        if (stateError is not null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, stateError.Code);
            return stateError;
        }

        await fusionCache.RemoveAsync(ProductByIdCacheKey(id), token: ct);
        logger.LogInformation("Archived product {ProductId} ({Sku}).", id, sku);
        return Result.Success();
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

    private async Task<Result> CheckUniquenessSingleRoundTripAsync(
        string sku,
        string? unitBarcode,
        string? cartonBarcode,
        int? excludeProductId,
        CancellationToken ct)
    {
        var query = dbContext.Products.AsNoTracking();
        if (excludeProductId.HasValue)
            query = query.Where(p => p.Id != excludeProductId.Value);

        var conflicts = await query
            .Where(p =>
                p.Sku == sku ||
                (unitBarcode != null && (p.UnitBarcode == unitBarcode || p.CartonBarcode == unitBarcode)) ||
                (cartonBarcode != null && (p.UnitBarcode == cartonBarcode || p.CartonBarcode == cartonBarcode)))
            .Select(p => new { p.Sku, p.UnitBarcode, p.CartonBarcode })
            .Take(3)
            .ToListAsync(ct);

        if (conflicts.Count == 0)
            return Result.Success();

        if (conflicts.Any(c => string.Equals(c.Sku, sku, StringComparison.OrdinalIgnoreCase)))
            return Error.Conflict("Product.DuplicateSku", $"A product with SKU '{sku}' already exists.");

        if (unitBarcode is not null && conflicts.Any(c =>
                string.Equals(c.UnitBarcode, unitBarcode, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.CartonBarcode, unitBarcode, StringComparison.OrdinalIgnoreCase)))
        {
            return Error.Conflict("Product.DuplicateUnitBarcode", $"Unit barcode '{unitBarcode}' is already assigned to another product.");
        }

        return Error.Conflict("Product.DuplicateCartonBarcode", $"Carton barcode '{cartonBarcode}' is already assigned to another product.");
    }

    private static Result<Dictionary<string, object?>> ValidateAndNormalizeSpecs(
        IDictionary<string, object?>? rawSpecs,
        EffectiveCategorySchemaDto schema,
        bool enforceRequired)
    {
        var normalized = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var definitionsByKey = schema.Attributes.ToDictionary(a => a.Key, StringComparer.OrdinalIgnoreCase);

        if (rawSpecs is not null)
        {
            foreach (var (rawKey, rawValue) in rawSpecs)
            {
                if (!definitionsByKey.TryGetValue(rawKey, out var def))
                    return Error.Validation("Product.UnknownTechnicalSpec", $"Attribute '{rawKey}' is not defined in the category schema.");

                var unwrapped = UnwrapJsonElement(rawValue);
                if (unwrapped is null)
                {
                    normalized[def.Key] = null;
                    continue;
                }

                var coercedResult = CoerceAndValidateValue(def, unwrapped);
                if (coercedResult.IsFailure)
                    return coercedResult.Error;

                normalized[def.Key] = coercedResult.Value;
            }
        }

        if (enforceRequired)
        {
            foreach (var attr in schema.Attributes.Where(a => a.IsRequired))
            {
                if (!normalized.TryGetValue(attr.Key, out var val) ||
                    val is null ||
                    (val is string s && string.IsNullOrWhiteSpace(s)))
                {
                    return Error.Validation("Product.RequiredTechnicalSpecMissing", $"Required technical specification '{attr.Key}' is missing.");
                }
            }
        }

        return normalized;
    }

    private static Result<object> CoerceAndValidateValue(AttributeDefinitionDto def, object value)
    {
        switch (def.DataType)
        {
            case AttributeDataType.String:
                {
                    var str = value.ToString()?.Trim();
                    if (string.IsNullOrEmpty(str))
                        return Error.Validation("Product.InvalidSpecValue", $"Specification '{def.Key}' cannot be empty.");

                    if (def.AllowedValues is { Count: > 0 })
                    {
                        var matched = def.AllowedValues.FirstOrDefault(
                            allowed => string.Equals(allowed, str, StringComparison.OrdinalIgnoreCase));

                        if (matched is null)
                            return Error.Validation("Product.InvalidSpecAllowedValue", $"Value for '{def.Key}' is not in the allowed values list.");

                        return matched;
                    }

                    return str;
                }

            case AttributeDataType.Number:
                {
                    if (value is int or long or float or double or decimal)
                        return Convert.ToDecimal(value, CultureInfo.InvariantCulture);

                    if (value is string s && decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
                        return num;

                    return Error.Validation("Product.InvalidSpecType", $"Specification '{def.Key}' expects a numeric value.");
                }

            case AttributeDataType.Boolean:
                {
                    if (value is bool b)
                        return b;

                    if (value is string s && bool.TryParse(s, out var parsedBool))
                        return parsedBool;

                    return Error.Validation("Product.InvalidSpecType", $"Specification '{def.Key}' expects a boolean value ('true' or 'false').");
                }

            default:
                return Error.Validation("Product.InvalidSpecType", $"Unsupported data type for specification '{def.Key}'.");
        }
    }

    private static object? UnwrapJsonElement(object? value)
    {
        if (value is not JsonElement element)
            return value;

        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDecimal(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            _ => element.GetRawText()
        };
    }

    private static string NormalizeActorScope(string? actorId)
    {
        if (string.IsNullOrWhiteSpace(actorId))
            return "anonymous";

        var sanitized = new string(actorId.Trim().Where(ch => char.IsLetterOrDigit(ch) || ch is '.' or '_' or '-' or '@').ToArray());
        return string.IsNullOrEmpty(sanitized) ? "anonymous" : sanitized;
    }

    private static string ComputeCreateFingerprint(CreateProductDto dto)
    {
        var canonicalSpecs = dto.TechnicalSpecs is null || dto.TechnicalSpecs.Count == 0
            ? []
            : dto.TechnicalSpecs
                .Select(kvp => new KeyValuePair<string, object?>(
                    kvp.Key.Trim().ToLowerInvariant(),
                    NormalizeSpecValueForFingerprint(kvp.Value)))
                .OrderBy(kvp => kvp.Key, StringComparer.Ordinal)
                .ToList();

        var canonicalPayload = new
        {
            Sku = dto.Sku.Trim().ToUpperInvariant(),
            UnitBarcode = NormalizeOptional(dto.UnitBarcode),
            CartonBarcode = NormalizeOptional(dto.CartonBarcode),
            Name = dto.Name.Trim(),
            Description = NormalizeOptional(dto.Description),
            dto.CategoryId,
            PhysicalProperties = new
            {
                GrossWeightGrams = dto.PhysicalProperties.GrossWeightGrams.ToString("G29", CultureInfo.InvariantCulture),
                NetWeightGrams = dto.PhysicalProperties.NetWeightGrams.ToString("G29", CultureInfo.InvariantCulture),
                LengthCm = dto.PhysicalProperties.LengthCm.ToString("G29", CultureInfo.InvariantCulture),
                WidthCm = dto.PhysicalProperties.WidthCm.ToString("G29", CultureInfo.InvariantCulture),
                HeightCm = dto.PhysicalProperties.HeightCm.ToString("G29", CultureInfo.InvariantCulture),
                dto.PhysicalProperties.PackagingType,
                dto.PhysicalProperties.PackCapacity,
                dto.PhysicalProperties.StorageZone,
                dto.PhysicalProperties.CartonsPerPallet
            },
            TechnicalSpecs = canonicalSpecs,
            dto.TrackingMode,
            dto.ShelfLifeDays,
            dto.MaxStackLayers,
            dto.MinStockLevel,
            dto.ActivateImmediately
        };

        var canonicalJson = JsonSerializer.Serialize(canonicalPayload);
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalJson));
        return Convert.ToHexString(hashBytes);
    }

    private static object? NormalizeSpecValueForFingerprint(object? rawValue)
    {
        var unwrapped = UnwrapJsonElement(rawValue);

        return unwrapped switch
        {
            null => null,
            string s => string.IsNullOrWhiteSpace(s) ? null : s.Trim(),
            bool b => b,
            int or long or float or double or decimal =>
                Convert.ToDecimal(unwrapped, CultureInfo.InvariantCulture).ToString("G29", CultureInfo.InvariantCulture),
            _ => unwrapped.ToString()?.Trim()
        };
    }

    private static bool TryDecodeRowVersion(string rowVersionBase64, out byte[] rowVersion)
    {
        rowVersion = [];
        if (string.IsNullOrWhiteSpace(rowVersionBase64))
            return false;

        try
        {
            rowVersion = Convert.FromBase64String(rowVersionBase64);
            return rowVersion.Length == 8;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static Activity? StartActivity(string operationName)
        => Activity.Current?.Source.StartActivity(operationName, ActivityKind.Internal)
           ?? ProductActivitySource.StartActivity(operationName, ActivityKind.Internal);

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        => ex.InnerException is SqlException { Number: 2601 or 2627 };
}