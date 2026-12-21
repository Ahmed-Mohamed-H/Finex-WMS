using System.Buffers;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Finex.Application.Common.Models;
using Finex.Application.Common.Observability;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Warehouses;
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Persistence;
using Finex.Application.Interfaces.Warehouses;
using Finex.Application.Mappings.Warehouses;
using Finex.Domain.Entities.Warehouses;
using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZiggyCreatures.Caching.Fusion;

namespace Finex.Application.Services.Warehouses;

public sealed class WarehouseService(
    IFinexDbContext dbContext,
    IServiceScopeFactory scopeFactory,
    IDbExceptionClassifier dbExceptionClassifier,
    IFusionCache fusionCache,
    ILogger<WarehouseService> logger) : IWarehouseService
{
    // =========================================================
    // Constants & SIMD Character Sets (Aligned with DB Schema)
    // =========================================================

    private const int MaxIdempotencyKeyLength = 128;
    private const int MaxSearchTermLength = 100;

    private const int MaxWarehouseCodeLength = 15;
    private const int MaxPlantCodeLength = 30;
    private const int MaxWarehouseNameLength = 150;
    private const int MaxGovernorateLength = 100;
    private const int MaxCityLength = 100;
    private const int MaxAddressLength = 300;

    private const int MaxZoneCodeLength = 5;
    private const int MaxZoneNameLength = 120;
    private const int MaxAisleCodeLength = 5;
    private const int MaxRackCodeLength = 5;
    private const int MaxLocationBarcodeLength = 50;

    private const int MaxAisleWidthCm = 5000;
    private const decimal MaxDockDistanceMeters = 100_000m;
    private const long MaxRackLoadWeightGrams = 500_000_000L;

    private const int MaxRackLevel = 50;
    private const int MaxBinsPerLevel = 100;
    private const int MaxBinsPerBatch = 500;
    private const int MaxBinDimensionCm = 10_000;
    private const long MaxBinWeightGrams = 100_000_000L;

    private const double SlowQueryThresholdMs = 8.0;
    private const double SlowScannerQueryThresholdMs = 3.0;
    private const double SlowWriteThresholdMs = 25.0;

    private const string DefaultDockZoneCode = "Z0";
    private const string DefaultDockZoneName = "Default Receiving Dock";
    private const string DefaultDockAisleCode = "A00";
    private const string DefaultDockRackCode = "R00";
    private const int DefaultDockLevelNumber = 1;
    private const int DefaultDockBinNumber = 1;

    private const string WarehousesListTag = "warehouses:list";

    private static readonly SearchValues<char> AllowedIdempotencyKeyChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789._-");

    private static readonly SearchValues<char> AllowedHierarchyCodeChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-");

    private static readonly SearchValues<char> AllowedLocationBarcodeChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_");

    // =========================================================
    // Cache Key Builders & Idempotency Records
    // =========================================================

    private static string WarehouseByIdCacheKey(int id) => $"warehouses:id:{id}";
    private static string AislesByZoneCacheKey(int zoneId) => $"warehouses:zones:{zoneId}:aisles";
    private static string RacksByAisleCacheKey(int aisleId) => $"warehouses:aisles:{aisleId}:racks";
    private static string BinsByRackCacheKey(int rackId) => $"warehouses:racks:{rackId}:bins";
    private static string BinByBarcodeCacheKey(string normalizedBarcode) => $"warehouses:bins:bc:{normalizedBarcode}";

    private static string WarehouseListCacheKey(
        WarehouseType? warehouseType,
        WarehouseStatus? status,
        string? normalizedGov,
        string? normalizedSearch,
        int page,
        int pageSize)
        => $"warehouses:list:v1:t{(int?)warehouseType ?? -1}:s{(int?)status ?? -1}:g{normalizedGov ?? ""}:q{normalizedSearch ?? ""}:p{page}:ps{pageSize}";

    private sealed record BulkGenerateBinsTxOutcome(
    BulkGenerateBinsResultDto? Response,
    Error? Error,
    int AisleId = 0,
    string WarehouseCode = "",
    string ZoneCode = "",
    string AisleCode = "",
    string RackCode = "",
    double LockMs = 0,
    double FetchMs = 0,
    double SaveMs = 0);


    private static string WarehouseIdempotencyCacheKey(string actorScope, string key)
        => $"warehouses:idem:{actorScope}:{key}";

    private static string ZoneIdempotencyCacheKey(int warehouseId, string actorScope, string key)
        => $"warehouses:{warehouseId}:zones:idem:{actorScope}:{key}";

    private static string AisleIdempotencyCacheKey(int zoneId, string actorScope, string key)
        => $"warehouses:zones:{zoneId}:aisles:idem:{actorScope}:{key}";

    private static string RackIdempotencyCacheKey(int aisleId, string actorScope, string key)
        => $"warehouses:aisles:{aisleId}:racks:idem:{actorScope}:{key}";

    private static string BulkBinsIdempotencyCacheKey(int rackId, string actorScope, string key)
        => $"warehouses:racks:{rackId}:bins:bulk:idem:{actorScope}:{key}";

    private sealed record IdempotentCreateWarehouseEntry(string PayloadHash, WarehouseDetailsDto Response);
    private sealed record IdempotentCreateZoneEntry(string PayloadHash, WarehouseZoneDto Response);
    private sealed record IdempotentCreateAisleEntry(string PayloadHash, WarehouseAisleDto Response);
    private sealed record IdempotentCreateRackEntry(string PayloadHash, WarehouseRackDto Response);
    private sealed record IdempotentBulkGenerateBinsEntry(string PayloadHash, BulkGenerateBinsResultDto Response);
    private sealed class IdempotencyLockEntry
    {
        public SemaphoreSlim Semaphore { get; } = new(1, 1);
        public int RefCount { get; set; }
    }

    private sealed class IdempotencyLockLease(string key, IdempotencyLockEntry entry) : IDisposable
    {
        private bool _acquired;
        private bool _disposed;

        public void MarkAcquired() => _acquired = true;

        public void Dispose()
        {
            if (_disposed)
                return;

            bool shouldDispose;
            lock (IdempotencyLocksSync)
            {
                if (_disposed)
                    return;

                _disposed = true;
                if (_acquired)
                    entry.Semaphore.Release();

                entry.RefCount--;
                shouldDispose = entry.RefCount == 0;
                if (shouldDispose)
                    IdempotencyLocks.Remove(key);
            }

            if (shouldDispose)
                entry.Semaphore.Dispose();
        }
    }

    private static readonly Lock IdempotencyLocksSync = new();
    private static readonly Dictionary<string, IdempotencyLockEntry> IdempotencyLocks = new(StringComparer.Ordinal);

    private static async Task<IdempotencyLockLease> AcquireIdempotencyLockAsync(
        string scopedIdemCacheKey,
        CancellationToken ct)
    {
        IdempotencyLockEntry entry;
        lock (IdempotencyLocksSync)
        {
            if (!IdempotencyLocks.TryGetValue(scopedIdemCacheKey, out entry!))
            {
                entry = new IdempotencyLockEntry();
                IdempotencyLocks[scopedIdemCacheKey] = entry;
            }

            entry.RefCount++;
        }

        var lease = new IdempotencyLockLease(scopedIdemCacheKey, entry);
        try
        {
            await entry.Semaphore.WaitAsync(ct);
            lease.MarkAcquired();
            return lease;
        }
        catch
        {
            lease.Dispose();
            throw;
        }
    }
    // =========================================================
    // Read Operations (Sub-Millisecond FusionCache + Flat SQL)
    // =========================================================

    public async Task<Result<PagedData<WarehouseSummaryDto>>> GetWarehousesAsync(
        WarehouseType? warehouseType = null,
        WarehouseStatus? status = null,
        string? governorate = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.GetWarehouses",
            ActivityKind.Internal);

        activity?.SetTag("warehouse.type", warehouseType?.ToString());
        activity?.SetTag("warehouse.status", status?.ToString());
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        if (page < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.InvalidPage");
            logger.LogWarning("Rejected GetWarehouses request: invalid page {Page}.", page);
            return Error.Validation("Warehouse.InvalidPage", "Page number must be greater than or equal to 1.");
        }

        if (pageSize is < 1 or > 100)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.InvalidPageSize");
            logger.LogWarning("Rejected GetWarehouses request: invalid pageSize {PageSize}.", pageSize);
            return Error.Validation("Warehouse.InvalidPageSize", "Page size must be between 1 and 100.");
        }

        if (warehouseType.HasValue && !Enum.IsDefined(warehouseType.Value))
            return Error.Validation("Warehouse.InvalidType", "Invalid warehouse type filter.");

        if (status.HasValue && !Enum.IsDefined(status.Value))
            return Error.Validation("Warehouse.InvalidStatus", "Invalid warehouse status filter.");

        string? normalizedGov = null;
        if (!string.IsNullOrWhiteSpace(governorate))
        {
            normalizedGov = governorate.Trim();
            if (normalizedGov.Length > MaxGovernorateLength)
            {
                logger.LogWarning("Rejected GetWarehouses request: governorate length {Length} exceeded limit.", normalizedGov.Length);
                return Error.Validation("Warehouse.GovernorateTooLong", $"Governorate filter cannot exceed {MaxGovernorateLength} characters.");
            }
        }

        string? term = null;
        if (!string.IsNullOrWhiteSpace(search))
        {
            term = search.Trim();
            if (term.Length > MaxSearchTermLength)
            {
                logger.LogWarning("Rejected GetWarehouses request: search length {Length} exceeded limit.", term.Length);
                return Error.Validation("Warehouse.SearchTooLong", $"Search query cannot exceed {MaxSearchTermLength} characters.");
            }
        }

        var listCacheKey = WarehouseListCacheKey(
            warehouseType,
            status,
            normalizedGov?.ToUpperInvariant(),
            term?.ToUpperInvariant(),
            page,
            pageSize);

        activity?.SetTag("query.has_search", term is not null);

        var isCacheHit = true;
        var sw = Stopwatch.StartNew();

        var pagedData = await fusionCache.GetOrSetAsync<PagedData<WarehouseSummaryDto>>(
            key: listCacheKey,
            factory: async (ctx, token) =>
            {
                isCacheHit = false;
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.GetWarehouses.DbQuery",
                    ActivityKind.Internal);

                var querySw = Stopwatch.StartNew();

                await using var scope = scopeFactory.CreateAsyncScope();
                var scopedDb = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

                var query = scopedDb.Warehouses.AsNoTracking();

                if (warehouseType.HasValue)
                    query = query.Where(w => w.WarehouseType == warehouseType.Value);

                if (status.HasValue)
                    query = query.Where(w => w.Status == status.Value);

                if (normalizedGov is not null)
                    query = query.Where(w => w.Governorate == normalizedGov);

                if (term is not null)
                {
                    var upperTerm = term.ToUpperInvariant();
                    var escapedPrefix = EscapeLikePattern(upperTerm) + "%";
                    var escapedContains = "%" + EscapeLikePattern(term) + "%";

                    query = query.Where(w =>
                        EF.Functions.Like(w.Code, escapedPrefix, "\\") ||
                        (w.PlantCode != null && EF.Functions.Like(w.PlantCode, escapedPrefix, "\\")) ||
                        EF.Functions.Like(w.Name, escapedContains, "\\") ||
                        EF.Functions.Like(w.City, escapedContains, "\\"));
                }

                var totalCount = await query.CountAsync(token);

                List<WarehouseSummaryDto> items;
                if (totalCount == 0)
                {
                    items = [];
                }
                else
                {
                    var baseWarehouses = await query
                        .OrderBy(w => w.Code)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .Select(w => new
                        {
                            w.Id,
                            w.Code,
                            w.Name,
                            w.WarehouseType,
                            w.PlantCode,
                            w.Governorate,
                            w.City,
                            w.Status
                        })
                        .ToListAsync(token);

                    var warehouseIds = baseWarehouses.Select(w => w.Id).ToList();

                    var zoneCounts = await scopedDb.WarehouseZones
                        .AsNoTracking()
                        .Where(z => warehouseIds.Contains(z.WarehouseId))
                        .GroupBy(z => z.WarehouseId)
                        .Select(g => new { WarehouseId = g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.WarehouseId, x => x.Count, token);

                    var binStats = await scopedDb.StorageBins
                        .AsNoTracking()
                        .Where(b => warehouseIds.Contains(b.WarehouseRack.WarehouseAisle.WarehouseZone.WarehouseId))
                        .GroupBy(b => b.WarehouseRack.WarehouseAisle.WarehouseZone.WarehouseId)
                        .Select(g => new
                        {
                            WarehouseId = g.Key,
                            TotalBinsCount = g.Count(),
                            TotalCapacityWeightGrams = g.Sum(b => (long?)b.MaxWeightGrams) ?? 0L,
                            OccupiedWeightGrams = g.Sum(b => (long?)b.OccupiedWeightGrams) ?? 0L,
                            ReservedWeightGrams = g.Sum(b => (long?)b.ReservedWeightGrams) ?? 0L
                        })
                        .ToDictionaryAsync(x => x.WarehouseId, token);

                    items = new List<WarehouseSummaryDto>(baseWarehouses.Count);
                    foreach (var w in baseWarehouses)
                    {
                        zoneCounts.TryGetValue(w.Id, out var zonesCount);
                        binStats.TryGetValue(w.Id, out var stats);

                        var row = new WarehouseSummaryRow(
                            w.Id,
                            w.Code,
                            w.Name,
                            w.WarehouseType,
                            w.PlantCode,
                            w.Governorate,
                            w.City,
                            w.Status,
                            zonesCount,
                            stats?.TotalBinsCount ?? 0,
                            stats?.TotalCapacityWeightGrams ?? 0L,
                            stats?.OccupiedWeightGrams ?? 0L,
                            stats?.ReservedWeightGrams ?? 0L);

                        items.Add(row.ToSummaryDto());
                    }
                }

                querySw.Stop();
                dbSpan?.SetTag("db.rows", items.Count);
                dbSpan?.SetTag("db.total_count", totalCount);
                dbSpan?.SetTag("db.elapsed_ms", querySw.Elapsed.TotalMilliseconds);

                if (querySw.Elapsed.TotalMilliseconds > SlowQueryThresholdMs)
                {
                    logger.LogWarning(
                        "Slow warehouse list query ({ElapsedMs:F2} ms): Type={WarehouseType}, Status={Status}, Gov={Governorate}, HasSearch={HasSearch}, Page={Page}, PageSize={PageSize}.",
                        querySw.Elapsed.TotalMilliseconds,
                        warehouseType,
                        status,
                        normalizedGov,
                        term is not null,
                        page,
                        pageSize);
                }

                return new PagedData<WarehouseSummaryDto>(items, page, pageSize, totalCount);
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(3))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(
                    isEnabled: true,
                    maxDuration: TimeSpan.FromMinutes(15),
                    throttleDuration: TimeSpan.FromSeconds(5))
                .SetFactoryTimeouts(
                    softTimeout: TimeSpan.FromMilliseconds(150),
                    hardTimeout: TimeSpan.FromSeconds(3)),
            tags: [WarehousesListTag],
            token: ct);

        sw.Stop();
        activity?.SetTag("cache.hit", isCacheHit);
        activity?.SetTag("warehouse.total_count", pagedData.TotalCount);
        activity?.SetTag("elapsed_ms", sw.Elapsed.TotalMilliseconds);

        return pagedData;
    }

    public async Task<Result<WarehouseDetailsDto>> GetWarehouseByIdAsync(int id, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.GetWarehouseById",
            ActivityKind.Internal);
        activity?.SetTag("warehouse.id", id);

        if (id < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.InvalidId");
            return Error.Validation("Warehouse.InvalidId", "Warehouse ID must be a positive integer.");
        }

        var isCacheHit = true;
        var sw = Stopwatch.StartNew();

        var dto = await fusionCache.GetOrSetAsync<WarehouseDetailsDto?>(
            key: WarehouseByIdCacheKey(id),
            factory: async (ctx, token) =>
            {
                isCacheHit = false;
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.GetWarehouseById.DbQuery",
                    ActivityKind.Internal);

                var querySw = Stopwatch.StartNew();
                await using var scope = scopeFactory.CreateAsyncScope();
                var scopedDb = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

                var warehouse = await scopedDb.Warehouses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == id, token);

                if (warehouse is null)
                {
                    ctx.Options.SetDuration(TimeSpan.Zero);
                    return null;
                }

                var zoneRows = await scopedDb.WarehouseZones
                    .AsNoTracking()
                    .Where(z => z.WarehouseId == id)
                    .OrderBy(z => z.Code)
                    .Select(z => new WarehouseZoneRowDTO(
                        z.Id,
                        z.WarehouseId,
                        z.Code,
                        z.Name,
                        z.ZoneType,
                        z.VelocityClass,
                        z.IsActive,
                        z.Aisles.Count()))
                    .ToListAsync(token);

                var zonesDto = new List<WarehouseZoneDto>(zoneRows.Count);
                foreach (var z in zoneRows)
                    zonesDto.Add(z.ToDto());

                var resultDto = warehouse.ToDetailsDto() with { Zones = zonesDto };

                querySw.Stop();
                dbSpan?.SetTag("db.zones_count", zonesDto.Count);
                dbSpan?.SetTag("db.elapsed_ms", querySw.Elapsed.TotalMilliseconds);

                if (querySw.Elapsed.TotalMilliseconds > SlowQueryThresholdMs)
                {
                    logger.LogWarning(
                        "Slow GetWarehouseById query ({ElapsedMs:F2} ms) for WarehouseId={WarehouseId}.",
                        querySw.Elapsed.TotalMilliseconds, id);
                }

                return resultDto;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(5))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(true, TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(5))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(150), TimeSpan.FromSeconds(3)),
            token: ct);

        sw.Stop();
        activity?.SetTag("cache.hit", isCacheHit);
        activity?.SetTag("elapsed_ms", sw.Elapsed.TotalMilliseconds);

        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.NotFound");
            return Error.NotFound("Warehouse.NotFound", $"Warehouse with ID '{id}' was not found.");
        }

        return dto;
    }

    public async Task<Result<IReadOnlyList<WarehouseAisleDto>>> GetAislesByZoneAsync(
        int zoneId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.GetAislesByZone",
            ActivityKind.Internal);
        activity?.SetTag("zone.id", zoneId);

        if (zoneId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.InvalidId");
            return Error.Validation("WarehouseZone.InvalidId", "Zone ID must be a positive integer.");
        }

        var isCacheHit = true;
        var sw = Stopwatch.StartNew();

        var aisles = await fusionCache.GetOrSetAsync<List<WarehouseAisleDto>?>(
            key: AislesByZoneCacheKey(zoneId),
            factory: async (ctx, token) =>
            {
                isCacheHit = false;
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.GetAislesByZone.DbQuery",
                    ActivityKind.Internal);

                var querySw = Stopwatch.StartNew();
                await using var scope = scopeFactory.CreateAsyncScope();
                var scopedDb = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

                var rows = await scopedDb.WarehouseAisles
                    .AsNoTracking()
                    .Where(a => a.WarehouseZoneId == zoneId)
                    .OrderBy(a => a.Code)
                    .Select(a => new WarehouseAisleRowDTO(
                        a.Id,
                        a.WarehouseZoneId,
                        a.Code,
                        a.EntranceDistanceFromDockMeters,
                        a.AisleWidthCm,
                        a.IsActive,
                        a.Racks.Count()))
                    .ToListAsync(token);

                if (rows.Count == 0)
                {
                    var zoneExists = await scopedDb.WarehouseZones
                        .AsNoTracking()
                        .AnyAsync(z => z.Id == zoneId, token);

                    if (!zoneExists)
                    {
                        ctx.Options.SetDuration(TimeSpan.Zero);
                        return null;
                    }
                }

                var result = new List<WarehouseAisleDto>(rows.Count);
                foreach (var row in rows)
                    result.Add(row.ToDto());

                querySw.Stop();
                dbSpan?.SetTag("db.rows", result.Count);
                dbSpan?.SetTag("db.elapsed_ms", querySw.Elapsed.TotalMilliseconds);

                if (querySw.Elapsed.TotalMilliseconds > SlowQueryThresholdMs)
                {
                    logger.LogWarning(
                        "Slow GetAislesByZone query ({ElapsedMs:F2} ms) for ZoneId={ZoneId}.",
                        querySw.Elapsed.TotalMilliseconds, zoneId);
                }

                return result;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(5))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(true, TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(5))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(150), TimeSpan.FromSeconds(3)),
            token: ct);

        sw.Stop();
        activity?.SetTag("cache.hit", isCacheHit);
        activity?.SetTag("elapsed_ms", sw.Elapsed.TotalMilliseconds);

        if (aisles is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.NotFound");
            return Error.NotFound("WarehouseZone.NotFound", $"Warehouse zone with ID '{zoneId}' was not found.");
        }

        return aisles;
    }

    public async Task<Result<IReadOnlyList<WarehouseRackDto>>> GetRacksByAisleAsync(
        int aisleId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.GetRacksByAisle",
            ActivityKind.Internal);
        activity?.SetTag("aisle.id", aisleId);

        if (aisleId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.InvalidId");
            return Error.Validation("WarehouseAisle.InvalidId", "Aisle ID must be a positive integer.");
        }

        var isCacheHit = true;
        var sw = Stopwatch.StartNew();

        var racks = await fusionCache.GetOrSetAsync<List<WarehouseRackDto>?>(
            key: RacksByAisleCacheKey(aisleId),
            factory: async (ctx, token) =>
            {
                isCacheHit = false;
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.GetRacksByAisle.DbQuery",
                    ActivityKind.Internal);

                var querySw = Stopwatch.StartNew();
                await using var scope = scopeFactory.CreateAsyncScope();
                var scopedDb = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

                var rows = await scopedDb.WarehouseRacks
                    .AsNoTracking()
                    .Where(r => r.WarehouseAisleId == aisleId)
                    .OrderBy(r => r.Code)
                    .Select(r => new WarehouseRackRowDTO(
                        r.Id,
                        r.WarehouseAisleId,
                        r.Code,
                        r.Side,
                        r.TotalDistanceFromDockMeters,
                        r.MaxLoadWeightGrams,
                        r.IsActive,
                        r.Bins.Count()))
                    .ToListAsync(token);

                if (rows.Count == 0)
                {
                    var aisleExists = await scopedDb.WarehouseAisles
                        .AsNoTracking()
                        .AnyAsync(a => a.Id == aisleId, token);

                    if (!aisleExists)
                    {
                        ctx.Options.SetDuration(TimeSpan.Zero);
                        return null;
                    }
                }

                var result = new List<WarehouseRackDto>(rows.Count);
                foreach (var row in rows)
                    result.Add(row.ToDto());

                querySw.Stop();
                dbSpan?.SetTag("db.rows", result.Count);
                dbSpan?.SetTag("db.elapsed_ms", querySw.Elapsed.TotalMilliseconds);

                if (querySw.Elapsed.TotalMilliseconds > SlowQueryThresholdMs)
                {
                    logger.LogWarning(
                        "Slow GetRacksByAisle query ({ElapsedMs:F2} ms) for AisleId={AisleId}.",
                        querySw.Elapsed.TotalMilliseconds, aisleId);
                }

                return result;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(5))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(true, TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(5))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(150), TimeSpan.FromSeconds(3)),
            token: ct);

        sw.Stop();
        activity?.SetTag("cache.hit", isCacheHit);
        activity?.SetTag("elapsed_ms", sw.Elapsed.TotalMilliseconds);

        if (racks is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.NotFound");
            return Error.NotFound("WarehouseAisle.NotFound", $"Warehouse aisle with ID '{aisleId}' was not found.");
        }

        return racks;
    }

    public async Task<Result<IReadOnlyList<StorageBinSummaryDto>>> GetBinsByRackAsync(
        int rackId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.GetBinsByRack",
            ActivityKind.Internal);
        activity?.SetTag("rack.id", rackId);

        if (rackId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.InvalidId");
            return Error.Validation("WarehouseRack.InvalidId", "Rack ID must be a positive integer.");
        }

        var isCacheHit = true;
        var sw = Stopwatch.StartNew();

        var bins = await fusionCache.GetOrSetAsync<List<StorageBinSummaryDto>?>(
            key: BinsByRackCacheKey(rackId),
            factory: async (ctx, token) =>
            {
                isCacheHit = false;
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.GetBinsByRack.DbQuery",
                    ActivityKind.Internal);

                var querySw = Stopwatch.StartNew();
                await using var scope = scopeFactory.CreateAsyncScope();
                var scopedDb = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

                var rows = await scopedDb.StorageBins
                    .AsNoTracking()
                    .Where(b => b.WarehouseRackId == rackId)
                    .OrderBy(b => b.LevelNumber)
                    .ThenBy(b => b.BinNumber)
                    .Select(b => new StorageBinSummaryRowDTO(
                        b.Id,
                        b.WarehouseRackId,
                        b.LevelNumber,
                        b.BinNumber,
                        b.BinCode,
                        b.LocationBarcode,
                        b.BinRole,
                        b.LengthCm,
                        b.WidthCm,
                        b.HeightCm,
                        b.MaxWeightGrams,
                        b.MaxWeightGrams - (b.OccupiedWeightGrams + b.ReservedWeightGrams),
                        (long)b.LengthCm * b.WidthCm * b.HeightCm,
                        ((long)b.LengthCm * b.WidthCm * b.HeightCm) - (b.OccupiedVolumeCm3 + b.ReservedVolumeCm3),
                        b.AllowMixedSkus,
                        b.AllowMixedBatches,
                        b.Status))
                    .ToListAsync(token);

                if (rows.Count == 0)
                {
                    var rackExists = await scopedDb.WarehouseRacks
                        .AsNoTracking()
                        .AnyAsync(r => r.Id == rackId, token);

                    if (!rackExists)
                    {
                        ctx.Options.SetDuration(TimeSpan.Zero);
                        return null;
                    }
                }

                var result = new List<StorageBinSummaryDto>(rows.Count);
                foreach (var row in rows)
                    result.Add(row.ToSummaryDto());

                querySw.Stop();
                dbSpan?.SetTag("db.rows", result.Count);
                dbSpan?.SetTag("db.elapsed_ms", querySw.Elapsed.TotalMilliseconds);

                if (querySw.Elapsed.TotalMilliseconds > SlowQueryThresholdMs)
                {
                    logger.LogWarning(
                        "Slow GetBinsByRack query ({ElapsedMs:F2} ms) for RackId={RackId}.",
                        querySw.Elapsed.TotalMilliseconds, rackId);
                }

                return result;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(3))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(true, TimeSpan.FromMinutes(15), TimeSpan.FromSeconds(5))
                .SetFactoryTimeouts(TimeSpan.FromMilliseconds(150), TimeSpan.FromSeconds(3)),
            token: ct);

        sw.Stop();
        activity?.SetTag("cache.hit", isCacheHit);
        activity?.SetTag("elapsed_ms", sw.Elapsed.TotalMilliseconds);

        if (bins is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.NotFound");
            return Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found.");
        }

        return bins;
    }

    public async Task<Result<StorageBinDetailsDto>> GetBinByBarcodeAsync(
        string locationBarcode,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.GetBinByBarcode",
            ActivityKind.Internal);

        if (!TryNormalizeLocationBarcode(locationBarcode, out var normalizedBarcode))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.InvalidBarcode");
            return Error.Validation(
                "StorageBin.InvalidBarcode",
                $"Location barcode must be 1-{MaxLocationBarcodeLength} characters containing only letters, digits, hyphens, or underscores.");
        }

        activity?.SetTag("bin.barcode", normalizedBarcode);

        var isCacheHit = true;
        var sw = Stopwatch.StartNew();

        var binDetails = await fusionCache.GetOrSetAsync<StorageBinDetailsDto?>(
            key: BinByBarcodeCacheKey(normalizedBarcode),
            factory: async (ctx, token) =>
            {
                isCacheHit = false;
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.GetBinByBarcode.DbQuery",
                    ActivityKind.Internal);

                var querySw = Stopwatch.StartNew();

                await using var scope = scopeFactory.CreateAsyncScope();
                var scopedDb = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

                // Query A: Single-row Unique Index Seek on LocationBarcode (no Cartesian Join)
                var binRow = await scopedDb.StorageBins
                    .AsNoTracking()
                    .Where(b => b.LocationBarcode == normalizedBarcode)
                    .Select(b => new StorageBinDetailsRowDTO(
                        b.Id,
                        b.WarehouseRack.WarehouseAisle.WarehouseZone.Warehouse.Id,
                        b.WarehouseRack.WarehouseAisle.WarehouseZone.Warehouse.Code,
                        b.WarehouseRack.WarehouseAisle.WarehouseZone.Code,
                        b.WarehouseRack.WarehouseAisle.Code,
                        b.WarehouseRack.Code,
                        b.LevelNumber,
                        b.BinNumber,
                        b.BinCode,
                        b.LocationBarcode,
                        b.BinRole,
                        b.LengthCm,
                        b.WidthCm,
                        b.HeightCm,
                        b.MaxWeightGrams,
                        b.OccupiedWeightGrams,
                        b.ReservedWeightGrams,
                        b.MaxWeightGrams - (b.OccupiedWeightGrams + b.ReservedWeightGrams),
                        (long)b.LengthCm * b.WidthCm * b.HeightCm,
                        b.OccupiedVolumeCm3,
                        b.ReservedVolumeCm3,
                        ((long)b.LengthCm * b.WidthCm * b.HeightCm) - (b.OccupiedVolumeCm3 + b.ReservedVolumeCm3),
                        b.AllowMixedSkus,
                        b.AllowMixedBatches,
                        b.Status,
                        b.RowVersion))
                    .FirstOrDefaultAsync(token);

                if (binRow is null)
                {
                    ctx.Options.SetDuration(TimeSpan.Zero);
                    dbSpan?.SetTag("db.found", false);
                    return null;
                }

                // Query B: Flat FEFO Index Seek on BinStockItems (dropped unused SsccBarcode join)
                var stockItems = await scopedDb.BinStockItems
                    .AsNoTracking()
                    .Where(s => s.StorageBinId == binRow.Id)
                    .OrderBy(s => s.ExpiryDate)
                    .ThenBy(s => s.Id)
                    .Include(s => s.Product)
                    .ToListAsync(token);

                var stockDtos = stockItems.Count == 0
                    ? Array.Empty<BinStockItemDto>()
                    : MapStockItems(stockItems);

                var resultDto = (binRow with { StockItems = stockDtos }).ToDetailsDto();

                querySw.Stop();
                dbSpan?.SetTag("db.found", true);
                dbSpan?.SetTag("db.stock_items_count", stockDtos.Count);
                dbSpan?.SetTag("db.elapsed_ms", querySw.Elapsed.TotalMilliseconds);

                if (querySw.Elapsed.TotalMilliseconds > SlowScannerQueryThresholdMs)
                {
                    logger.LogWarning(
                        "Slow scanner bin lookup ({ElapsedMs:F2} ms) for Barcode={Barcode}, BinId={BinId}, StockItems={StockCount}.",
                        querySw.Elapsed.TotalMilliseconds, normalizedBarcode, binRow.Id, stockDtos.Count);
                }

                return resultDto;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(2))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(
                    isEnabled: true,
                    maxDuration: TimeSpan.FromMinutes(10),
                    throttleDuration: TimeSpan.FromSeconds(3))
                .SetFactoryTimeouts(
                    softTimeout: TimeSpan.FromMilliseconds(50),
                    hardTimeout: TimeSpan.FromSeconds(2)),
            token: ct);

        sw.Stop();
        activity?.SetTag("cache.hit", isCacheHit);
        activity?.SetTag("elapsed_ms", sw.Elapsed.TotalMilliseconds);

        if (binDetails is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.NotFound");
            logger.LogWarning("Scanner barcode lookup not found: {Barcode}.", normalizedBarcode);
            return Error.NotFound("StorageBin.NotFound", $"Storage bin with barcode '{normalizedBarcode}' was not found.");
        }

        activity?.SetTag("bin.id", binDetails.Id);
        activity?.SetTag("bin.status", binDetails.Status.ToString());
        activity?.SetTag("bin.stock_items_count", binDetails.StockItems.Count);

        return binDetails;
    }

    // =========================================================
    // Write Operations (Single Roundtrip + Idempotency + Cache Sync)
    // =========================================================

    public async Task<Result<WarehouseDetailsDto>> CreateWarehouseAsync(
        CreateWarehouseDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.CreateWarehouse",
            ActivityKind.Internal);

        var validationResult = ValidateAndNormalizeCreateDto(
            dto,
            out var normalizedCode,
            out var normalizedPlantCode,
            out var normalizedName,
            out var normalizedGov,
            out var normalizedCity,
            out var normalizedAddress);

        if (validationResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, validationResult.Error.Code);
            return validationResult.Error;
        }

        activity?.SetTag("warehouse.code", normalizedCode);
        activity?.SetTag("warehouse.type", dto.WarehouseType.ToString());

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength ||
                trimmedKey.AsSpan().IndexOfAnyExcept(AllowedIdempotencyKeyChars) >= 0)
            {
                return Error.Validation(
                    "Warehouse.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = ComputeActorScopeHash(actorId);
            scopedIdemCacheKey = WarehouseIdempotencyCacheKey(actorScope, trimmedKey);
            requestFingerprint = ComputeCreateWarehouseFingerprint(
                dto,
                normalizedCode,
                normalizedPlantCode,
                normalizedName,
                normalizedGov,
                normalizedCity,
                normalizedAddress);

            var cachedIdem = await fusionCache.TryGetAsync<IdempotentCreateWarehouseEntry>(scopedIdemCacheKey, token: ct);
            if (cachedIdem.HasValue)
            {
                if (!string.Equals(cachedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.IdempotencyKeyReused");
                    return Error.Conflict(
                        "Warehouse.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return cachedIdem.Value.Response;
            }
        }

        var defaultDockBarcode = WarehouseMapper.BuildLocationBarcode(
            normalizedCode,
            DefaultDockZoneCode,
            DefaultDockAisleCode,
            DefaultDockRackCode,
            DefaultDockLevelNumber,
            DefaultDockBinNumber);

        var defaultReceivingBin = new StorageBin
        {
            LevelNumber = DefaultDockLevelNumber,
            BinNumber = DefaultDockBinNumber,
            BinCode = $"L{DefaultDockLevelNumber}-B{DefaultDockBinNumber:D2}",
            LocationBarcode = defaultDockBarcode,
            BinRole = BinRole.ReceivingDock,
            LengthCm = 1200,
            WidthCm = 800,
            HeightCm = 400,
            MaxWeightGrams = 50_000_000L,
            AllowMixedSkus = true,
            AllowMixedBatches = true,
            Status = BinStatus.Available
        };

        var defaultDockRack = new WarehouseRack
        {
            Code = DefaultDockRackCode,
            Side = RackSide.Left,
            TotalDistanceFromDockMeters = 0m,
            MaxLoadWeightGrams = 100_000_000L,
            IsActive = true,
            Bins = [defaultReceivingBin]
        };

        var defaultDockAisle = new WarehouseAisle
        {
            Code = DefaultDockAisleCode,
            EntranceDistanceFromDockMeters = 0m,
            AisleWidthCm = 400,
            IsActive = true,
            Racks = [defaultDockRack]
        };

        var defaultDockZone = new WarehouseZone
        {
            Code = DefaultDockZoneCode,
            Name = DefaultDockZoneName,
            ZoneType = StorageZoneType.AmbientDry,
            VelocityClass = StorageVelocityClass.FastA,
            IsActive = true,
            Aisles = [defaultDockAisle]
        };

        var warehouse = dto.ToEntity();
        warehouse.Code = normalizedCode;
        warehouse.Name = normalizedName;
        warehouse.PlantCode = normalizedPlantCode;
        warehouse.Governorate = normalizedGov;
        warehouse.City = normalizedCity;
        warehouse.Address = normalizedAddress;
        warehouse.CreatedAtUtc = DateTimeOffset.UtcNow;
        warehouse.Zones = [defaultDockZone];

        var saveSw = Stopwatch.StartNew();
        try
        {
            using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                "WarehouseService.CreateWarehouse.DbSave",
                ActivityKind.Internal);

            dbContext.Warehouses.Add(warehouse);
            await dbContext.SaveChangesAsync(ct);

            saveSw.Stop();
            dbSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out var target))
        {
            if (scopedIdemCacheKey is not null && requestFingerprint is not null)
            {
                var racedIdem = await fusionCache.TryGetAsync<IdempotentCreateWarehouseEntry>(scopedIdemCacheKey, token: ct);
                if (racedIdem.HasValue &&
                    string.Equals(racedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetTag("idempotency.replayed", true);
                    return racedIdem.Value.Response;
                }
            }

            var conflictError = MapDuplicateConflictError(target, normalizedCode, normalizedPlantCode);
            activity?.SetStatus(ActivityStatusCode.Error, conflictError.Code);
            return conflictError;
        }

        await InvalidateWarehouseListCacheAsync(ct);

        var detailsDto = warehouse.ToDetailsDto();

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateWarehouseEntry(requestFingerprint, detailsDto),
                options => options.SetDuration(TimeSpan.FromHours(24)),
                token: ct);
        }

        activity?.SetTag("warehouse.id", warehouse.Id);
        activity?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);

        if (saveSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow warehouse creation ({ElapsedMs:F2} ms) for {WarehouseId} ({Code}).",
                saveSw.Elapsed.TotalMilliseconds, warehouse.Id, warehouse.Code);
        }

        logger.LogInformation(
            "Created warehouse {WarehouseId} ({Code}, Type: {Type}) with default receiving dock {DockBarcode}.",
            warehouse.Id, warehouse.Code, warehouse.WarehouseType, defaultDockBarcode);

        return detailsDto;
    }

    public async Task<Result<WarehouseDetailsDto>> UpdateWarehouseAsync(
        int id,
        UpdateWarehouseDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.UpdateWarehouse",
            ActivityKind.Internal);
        activity?.SetTag("warehouse.id", id);

        if (id < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.InvalidId");
            return Error.Validation("Warehouse.InvalidId", "Warehouse ID must be a positive integer.");
        }

        if (!TryDecodeRowVersion(dto.RowVersion, out var clientRowVersion))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.InvalidRowVersion");
            logger.LogWarning("Rejected UpdateWarehouse for ID {WarehouseId}: invalid RowVersion token.", id);
            return Error.Validation("Warehouse.InvalidRowVersion", "RowVersion must be a valid non-zero concurrency token.");
        }

        var validationResult = ValidateAndNormalizeUpdateDto(
            dto,
            out var normalizedName,
            out var normalizedGov,
            out var normalizedCity,
            out var normalizedAddress);

        if (validationResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, validationResult.Error.Code);
            logger.LogWarning(
                "Rejected UpdateWarehouse for ID {WarehouseId}. Reason: {ErrorCode}",
                id, validationResult.Error.Code);
            return validationResult.Error;
        }

        var totalSw = Stopwatch.StartNew();

        Warehouse? warehouse;
        using (var fetchSpan = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.UpdateWarehouse.DbFetch",
            ActivityKind.Internal))
        {
            var fetchSw = Stopwatch.StartNew();
            warehouse = await dbContext.Warehouses
                .FirstOrDefaultAsync(w => w.Id == id, ct);

            fetchSw.Stop();
            fetchSpan?.SetTag("db.found", warehouse is not null);
            fetchSpan?.SetTag("db.elapsed_ms", fetchSw.Elapsed.TotalMilliseconds);
        }

        if (warehouse is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.NotFound");
            logger.LogWarning("UpdateWarehouse failed: Warehouse {WarehouseId} was not found.", id);
            return Error.NotFound("Warehouse.NotFound", $"Warehouse with ID '{id}' was not found.");
        }

        activity?.SetTag("warehouse.code", warehouse.Code);

        dbContext.Warehouses.Entry(warehouse).Property(w => w.RowVersion).OriginalValue = clientRowVersion;

        dto.ApplyTo(warehouse);
        warehouse.Name = normalizedName;
        warehouse.Governorate = normalizedGov;
        warehouse.City = normalizedCity;
        warehouse.Address = normalizedAddress;
        warehouse.UpdatedAtUtc = DateTimeOffset.UtcNow;

        var saveSw = Stopwatch.StartNew();
        try
        {
            using var saveSpan = FinexTelemetry.ActivitySource.StartActivity(
                "WarehouseService.UpdateWarehouse.DbSave",
                ActivityKind.Internal);

            await dbContext.SaveChangesAsync(ct);

            saveSw.Stop();
            saveSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);
        }
        catch (DbUpdateConcurrencyException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.ConcurrencyConflict");
            logger.LogWarning(
                "Concurrency conflict while updating warehouse {WarehouseId} ({Code}).",
                id, warehouse.Code);
            return Error.Conflict(
                "Warehouse.ConcurrencyConflict",
                "The warehouse was modified by another user. Reload and retry.");
        }

        await InvalidateWarehouseCacheAsync(id, ct);

        var zoneRows = await dbContext.WarehouseZones
            .AsNoTracking()
            .Where(z => z.WarehouseId == id)
            .OrderBy(z => z.Code)
            .Select(z => new WarehouseZoneRowDTO(
                z.Id,
                z.WarehouseId,
                z.Code,
                z.Name,
                z.ZoneType,
                z.VelocityClass,
                z.IsActive,
                z.Aisles.Count()))
            .ToListAsync(ct);

        var zonesDto = new List<WarehouseZoneDto>(zoneRows.Count);
        foreach (var z in zoneRows)
            zonesDto.Add(z.ToDto());

        var resultDto = warehouse.ToDetailsDto() with { Zones = zonesDto };

        totalSw.Stop();
        activity?.SetTag("warehouse.status", warehouse.Status.ToString());
        activity?.SetTag("elapsed_ms", totalSw.Elapsed.TotalMilliseconds);

        if (totalSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow warehouse update ({ElapsedMs:F2} ms, DbSave={SaveMs:F2} ms) for {WarehouseId} ({Code}).",
                totalSw.Elapsed.TotalMilliseconds, saveSw.Elapsed.TotalMilliseconds, id, warehouse.Code);
        }

        logger.LogInformation(
            "Updated warehouse {WarehouseId} ({Code}) to status {Status}.",
            id, warehouse.Code, warehouse.Status);

        return resultDto;
    }
    public async Task<Result<WarehouseZoneDto>> CreateZoneAsync(
    int warehouseId,
    CreateWarehouseZoneDto dto,
    string? idempotencyKey = null,
    string? actorId = null,
    CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.CreateZone",
            ActivityKind.Internal);
        activity?.SetTag("warehouse.id", warehouseId);

        if (warehouseId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.InvalidId");
            return Error.Validation("Warehouse.InvalidId", "Warehouse ID must be a positive integer.");
        }

        var validationResult = ValidateAndNormalizeCreateZoneDto(dto, out var normalizedCode, out var normalizedName);
        if (validationResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, validationResult.Error.Code);
            return validationResult.Error;
        }

        activity?.SetTag("zone.code", normalizedCode);
        activity?.SetTag("zone.type", dto.ZoneType.ToString());
        activity?.SetTag("zone.velocity_class", dto.VelocityClass.ToString());

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength ||
                trimmedKey.AsSpan().IndexOfAnyExcept(AllowedIdempotencyKeyChars) >= 0)
            {
                return Error.Validation(
                    "WarehouseZone.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = ComputeActorScopeHash(actorId);
            scopedIdemCacheKey = ZoneIdempotencyCacheKey(warehouseId, actorScope, trimmedKey);
            requestFingerprint = ComputeCreateZoneFingerprint(
                warehouseId, normalizedCode, normalizedName, dto.ZoneType, dto.VelocityClass, dto.IsActive);

            var cachedIdem = await fusionCache.TryGetAsync<IdempotentCreateZoneEntry>(scopedIdemCacheKey, token: ct);
            if (cachedIdem.HasValue)
            {
                if (!string.Equals(cachedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.IdempotencyKeyReused");
                    return Error.Conflict(
                        "WarehouseZone.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return cachedIdem.Value.Response;
            }
        }

        using var idempotencyLock = scopedIdemCacheKey is not null
            ? await AcquireIdempotencyLockAsync(scopedIdemCacheKey, ct)
            : null;

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            var recheckedIdem = await fusionCache.TryGetAsync<IdempotentCreateZoneEntry>(scopedIdemCacheKey, token: ct);
            if (recheckedIdem.HasValue)
            {
                if (!string.Equals(recheckedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.IdempotencyKeyReused");
                    return Error.Conflict(
                        "WarehouseZone.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return recheckedIdem.Value.Response;
            }
        }

        var zone = dto.ToEntity();
        zone.WarehouseId = warehouseId;
        zone.Code = normalizedCode;
        zone.Name = normalizedName;

        var saveSw = Stopwatch.StartNew();
        try
        {
            using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                "WarehouseService.CreateZone.DbSave",
                ActivityKind.Internal);

            dbContext.WarehouseZones.Add(zone);
            await dbContext.SaveChangesAsync(ct);

            saveSw.Stop();
            dbSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.DuplicateCode");
            return Error.Conflict(
                "WarehouseZone.DuplicateCode",
                $"Zone code '{normalizedCode}' already exists in this warehouse.");
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsForeignKeyViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.NotFound");
            return Error.NotFound("Warehouse.NotFound", $"Warehouse with ID '{warehouseId}' was not found.");
        }

        var zoneDto = zone.ToDto();

        // Persist idempotency BEFORE read-cache invalidation so no concurrent caller misses it.
        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateZoneEntry(requestFingerprint, zoneDto),
                options => options
                    .SetDuration(TimeSpan.FromHours(24))
                    .SetFailSafe(false),
                token: CancellationToken.None);
        }

        await InvalidateWarehouseCacheAsync(warehouseId, CancellationToken.None);

        activity?.SetTag("zone.id", zone.Id);
        activity?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);

        if (saveSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow zone creation ({ElapsedMs:F2} ms) for WarehouseId={WarehouseId}, ZoneId={ZoneId} ({Code}).",
                saveSw.Elapsed.TotalMilliseconds, warehouseId, zone.Id, zone.Code);
        }

        logger.LogInformation(
            "Created zone {ZoneId} ({Code}, Type: {ZoneType}, Velocity: {VelocityClass}) in warehouse {WarehouseId}.",
            zone.Id, zone.Code, zone.ZoneType, zone.VelocityClass, warehouseId);

        return zoneDto;
    }
    public async Task<Result<WarehouseAisleDto>> CreateAisleAsync(
    int zoneId,
    CreateWarehouseAisleDto dto,
    string? idempotencyKey = null,
    string? actorId = null,
    CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.CreateAisle",
            ActivityKind.Internal);
        activity?.SetTag("zone.id", zoneId);

        if (zoneId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.InvalidId");
            return Error.Validation("WarehouseZone.InvalidId", "Zone ID must be a positive integer.");
        }

        var validationResult = ValidateAndNormalizeCreateAisleDto(dto, out var normalizedCode);
        if (validationResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, validationResult.Error.Code);
            return validationResult.Error;
        }

        activity?.SetTag("aisle.code", normalizedCode);

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength ||
                trimmedKey.AsSpan().IndexOfAnyExcept(AllowedIdempotencyKeyChars) >= 0)
            {
                return Error.Validation(
                    "WarehouseAisle.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = ComputeActorScopeHash(actorId);
            scopedIdemCacheKey = AisleIdempotencyCacheKey(zoneId, actorScope, trimmedKey);
            requestFingerprint = ComputeCreateAisleFingerprint(
                zoneId, normalizedCode, dto.EntranceDistanceFromDockMeters, dto.AisleWidthCm, dto.IsActive);

            var cachedIdem = await fusionCache.TryGetAsync<IdempotentCreateAisleEntry>(scopedIdemCacheKey, token: ct);
            if (cachedIdem.HasValue)
            {
                if (!string.Equals(cachedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.IdempotencyKeyReused");
                    return Error.Conflict(
                        "WarehouseAisle.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return cachedIdem.Value.Response;
            }
        }

        using var idempotencyLock = scopedIdemCacheKey is not null
            ? await AcquireIdempotencyLockAsync(scopedIdemCacheKey, ct)
            : null;

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            var recheckedIdem = await fusionCache.TryGetAsync<IdempotentCreateAisleEntry>(scopedIdemCacheKey, token: ct);
            if (recheckedIdem.HasValue)
            {
                if (!string.Equals(recheckedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.IdempotencyKeyReused");
                    return Error.Conflict(
                        "WarehouseAisle.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return recheckedIdem.Value.Response;
            }
        }

        var warehouseId = await dbContext.WarehouseZones
            .AsNoTracking()
            .Where(z => z.Id == zoneId)
            .Select(z => (int?)z.WarehouseId)
            .FirstOrDefaultAsync(ct);

        if (!warehouseId.HasValue)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.NotFound");
            return Error.NotFound("WarehouseZone.NotFound", $"Warehouse zone with ID '{zoneId}' was not found.");
        }

        activity?.SetTag("warehouse.id", warehouseId.Value);

        var aisle = dto.ToEntity();
        aisle.WarehouseZoneId = zoneId;
        aisle.Code = normalizedCode;

        var saveSw = Stopwatch.StartNew();
        try
        {
            using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                "WarehouseService.CreateAisle.DbSave",
                ActivityKind.Internal);

            dbContext.WarehouseAisles.Add(aisle);
            await dbContext.SaveChangesAsync(ct);

            saveSw.Stop();
            dbSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.DuplicateCode");
            return Error.Conflict(
                "WarehouseAisle.DuplicateCode",
                $"Aisle code '{normalizedCode}' already exists in this zone.");
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsForeignKeyViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseZone.NotFound");
            return Error.NotFound("WarehouseZone.NotFound", $"Warehouse zone with ID '{zoneId}' was not found.");
        }

        var aisleDto = aisle.ToDto();

        // Persist idempotency BEFORE read-cache invalidation so no concurrent caller misses it.
        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateAisleEntry(requestFingerprint, aisleDto),
                options => options
                    .SetDuration(TimeSpan.FromHours(24))
                    .SetFailSafe(false),
                token: CancellationToken.None);
        }

        await fusionCache.RemoveAsync(AislesByZoneCacheKey(zoneId), token: CancellationToken.None);
        await InvalidateWarehouseCacheAsync(warehouseId.Value, CancellationToken.None);

        activity?.SetTag("aisle.id", aisle.Id);
        activity?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);

        if (saveSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow aisle creation ({ElapsedMs:F2} ms) for WarehouseId={WarehouseId}, ZoneId={ZoneId}, AisleId={AisleId} ({Code}).",
                saveSw.Elapsed.TotalMilliseconds, warehouseId.Value, zoneId, aisle.Id, aisle.Code);
        }

        logger.LogInformation(
            "Created aisle {AisleId} ({Code}, Width: {WidthCm}cm, DockDist: {DockDist}m) in zone {ZoneId} (Warehouse {WarehouseId}).",
            aisle.Id, aisle.Code, aisle.AisleWidthCm, aisle.EntranceDistanceFromDockMeters, zoneId, warehouseId.Value);

        return aisleDto;
    }
    public async Task<Result<WarehouseRackDto>> CreateRackAsync(
    int aisleId,
    CreateWarehouseRackDto dto,
    string? idempotencyKey = null,
    string? actorId = null,
    CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.CreateRack",
            ActivityKind.Internal);
        activity?.SetTag("aisle.id", aisleId);

        if (aisleId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.InvalidId");
            return Error.Validation("WarehouseAisle.InvalidId", "Aisle ID must be a positive integer.");
        }

        var validationResult = ValidateAndNormalizeCreateRackDto(dto, out var normalizedCode);
        if (validationResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, validationResult.Error.Code);
            return validationResult.Error;
        }

        activity?.SetTag("rack.code", normalizedCode);
        activity?.SetTag("rack.side", dto.Side.ToString());

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength ||
                trimmedKey.AsSpan().IndexOfAnyExcept(AllowedIdempotencyKeyChars) >= 0)
            {
                return Error.Validation(
                    "WarehouseRack.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = ComputeActorScopeHash(actorId);
            scopedIdemCacheKey = RackIdempotencyCacheKey(aisleId, actorScope, trimmedKey);
            requestFingerprint = ComputeCreateRackFingerprint(
                aisleId, normalizedCode, dto.Side, dto.TotalDistanceFromDockMeters, dto.MaxLoadWeightGrams, dto.IsActive);

            var cachedIdem = await fusionCache.TryGetAsync<IdempotentCreateRackEntry>(scopedIdemCacheKey, token: ct);
            if (cachedIdem.HasValue)
            {
                if (!string.Equals(cachedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.IdempotencyKeyReused");
                    return Error.Conflict(
                        "WarehouseRack.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return cachedIdem.Value.Response;
            }
        }

        using var idempotencyLock = scopedIdemCacheKey is not null
            ? await AcquireIdempotencyLockAsync(scopedIdemCacheKey, ct)
            : null;

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            var recheckedIdem = await fusionCache.TryGetAsync<IdempotentCreateRackEntry>(scopedIdemCacheKey, token: ct);
            if (recheckedIdem.HasValue)
            {
                if (!string.Equals(recheckedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.IdempotencyKeyReused");
                    return Error.Conflict(
                        "WarehouseRack.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return recheckedIdem.Value.Response;
            }
        }

        var aisleInfo = await dbContext.WarehouseAisles
            .AsNoTracking()
            .Where(a => a.Id == aisleId)
            .Select(a => new { a.WarehouseZoneId, a.EntranceDistanceFromDockMeters })
            .FirstOrDefaultAsync(ct);

        if (aisleInfo is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.NotFound");
            return Error.NotFound("WarehouseAisle.NotFound", $"Warehouse aisle with ID '{aisleId}' was not found.");
        }

        if (dto.TotalDistanceFromDockMeters < aisleInfo.EntranceDistanceFromDockMeters)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.InvalidDockDistance");
            return Error.Validation(
                "WarehouseRack.InvalidDockDistance",
                $"Rack distance from dock ({dto.TotalDistanceFromDockMeters}m) cannot be less than aisle entrance distance ({aisleInfo.EntranceDistanceFromDockMeters}m).");
        }

        activity?.SetTag("zone.id", aisleInfo.WarehouseZoneId);

        var rack = dto.ToEntity();
        rack.WarehouseAisleId = aisleId;
        rack.Code = normalizedCode;

        var saveSw = Stopwatch.StartNew();
        try
        {
            using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                "WarehouseService.CreateRack.DbSave",
                ActivityKind.Internal);

            dbContext.WarehouseRacks.Add(rack);
            await dbContext.SaveChangesAsync(ct);

            saveSw.Stop();
            dbSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.DuplicateCode");
            return Error.Conflict(
                "WarehouseRack.DuplicateCode",
                $"Rack code '{normalizedCode}' already exists in this aisle.");
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsForeignKeyViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseAisle.NotFound");
            return Error.NotFound("WarehouseAisle.NotFound", $"Warehouse aisle with ID '{aisleId}' was not found.");
        }

        var rackDto = rack.ToDto();

        // Persist idempotency BEFORE read-cache invalidation so no concurrent caller misses it.
        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateRackEntry(requestFingerprint, rackDto),
                options => options
                    .SetDuration(TimeSpan.FromHours(24))
                    .SetFailSafe(false),
                token: CancellationToken.None);
        }

        await fusionCache.RemoveAsync(RacksByAisleCacheKey(aisleId), token: CancellationToken.None);
        await fusionCache.RemoveAsync(AislesByZoneCacheKey(aisleInfo.WarehouseZoneId), token: CancellationToken.None);

        activity?.SetTag("rack.id", rack.Id);
        activity?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);

        if (saveSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow rack creation ({ElapsedMs:F2} ms) for ZoneId={ZoneId}, AisleId={AisleId}, RackId={RackId} ({Code}).",
                saveSw.Elapsed.TotalMilliseconds, aisleInfo.WarehouseZoneId, aisleId, rack.Id, rack.Code);
        }

        logger.LogInformation(
            "Created rack {RackId} ({Code}, Side: {Side}, MaxLoad: {MaxLoadGrams}g, DockDist: {DockDist}m) in aisle {AisleId} (Zone {ZoneId}).",
            rack.Id, rack.Code, rack.Side, rack.MaxLoadWeightGrams, rack.TotalDistanceFromDockMeters, aisleId, aisleInfo.WarehouseZoneId);

        return rackDto;
    }
    public async Task<Result<BulkGenerateBinsResultDto>> BulkGenerateBinsAsync(
    int rackId,
    BulkGenerateBinsDto dto,
    string? idempotencyKey = null,
    string? actorId = null,
    CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehouseService.BulkGenerateBins",
            ActivityKind.Internal);
        activity?.SetTag("rack.id", rackId);

        if (rackId < 1)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.InvalidId");
            return Error.Validation("WarehouseRack.InvalidId", "Rack ID must be a positive integer.");
        }

        var validationResult = ValidateBulkGenerateBinsDto(dto, out var totalNewBins);
        if (validationResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, validationResult.Error.Code);
            return validationResult.Error;
        }

        activity?.SetTag("bins.requested_count", totalNewBins);
        activity?.SetTag("bins.role", dto.BinRole.ToString());

        string? scopedIdemCacheKey = null;
        string? requestFingerprint = null;

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var trimmedKey = idempotencyKey.Trim();
            if (trimmedKey.Length > MaxIdempotencyKeyLength ||
                trimmedKey.AsSpan().IndexOfAnyExcept(AllowedIdempotencyKeyChars) >= 0)
            {
                return Error.Validation(
                    "StorageBin.InvalidIdempotencyKey",
                    $"Idempotency-Key must be at most {MaxIdempotencyKeyLength} characters and contain only letters, numbers, dots, hyphens, or underscores.");
            }

            var actorScope = ComputeActorScopeHash(actorId);
            scopedIdemCacheKey = BulkBinsIdempotencyCacheKey(rackId, actorScope, trimmedKey);
            requestFingerprint = ComputeBulkGenerateBinsFingerprint(rackId, dto);

            var cachedIdem = await fusionCache.TryGetAsync<IdempotentBulkGenerateBinsEntry>(scopedIdemCacheKey, token: ct);
            if (cachedIdem.HasValue)
            {
                if (!string.Equals(cachedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.IdempotencyKeyReused");
                    return Error.Conflict(
                        "StorageBin.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return cachedIdem.Value.Response;
            }
        }

        using var idempotencyLock = scopedIdemCacheKey is not null
            ? await AcquireIdempotencyLockAsync(scopedIdemCacheKey, ct)
            : null;

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            var recheckedIdem = await fusionCache.TryGetAsync<IdempotentBulkGenerateBinsEntry>(scopedIdemCacheKey, token: ct);
            if (recheckedIdem.HasValue)
            {
                if (!string.Equals(recheckedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.IdempotencyKeyReused");
                    return Error.Conflict(
                        "StorageBin.IdempotencyKeyReused",
                        "This Idempotency-Key was already used with a different request payload.");
                }

                activity?.SetTag("idempotency.replayed", true);
                return recheckedIdem.Value.Response;
            }
        }

        var totalSw = Stopwatch.StartNew();
        BulkGenerateBinsTxOutcome txOutcome;

        try
        {
            txOutcome = await dbContext.ExecuteInTransactionAsync(async token =>
            {
                var lockSw = Stopwatch.StartNew();
                var lockAcquired = await dbContext.AcquireRackWriteLockAsync(rackId, token);
                lockSw.Stop();

                if (!lockAcquired)
                {
                    return new BulkGenerateBinsTxOutcome(
                        Response: null,
                        Error: Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found."),
                        LockMs: lockSw.Elapsed.TotalMilliseconds);
                }

                var fetchSw = Stopwatch.StartNew();
                var rackInfo = await dbContext.WarehouseRacks
                    .AsNoTracking()
                    .Where(r => r.Id == rackId)
                    .Select(r => new
                    {
                        r.Id,
                        r.WarehouseAisleId,
                        r.MaxLoadWeightGrams,
                        RackCode = r.Code,
                        AisleCode = r.WarehouseAisle.Code,
                        ZoneCode = r.WarehouseAisle.WarehouseZone.Code,
                        WarehouseCode = r.WarehouseAisle.WarehouseZone.Warehouse.Code,
                        ExistingBins = r.Bins.Select(b => new { b.LevelNumber, b.BinNumber, b.MaxWeightGrams }).ToList()
                    })
                    .FirstOrDefaultAsync(token);
                fetchSw.Stop();

                if (rackInfo is null)
                {
                    return new BulkGenerateBinsTxOutcome(
                        Response: null,
                        Error: Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found."),
                        LockMs: lockSw.Elapsed.TotalMilliseconds,
                        FetchMs: fetchSw.Elapsed.TotalMilliseconds);
                }

                long totalCapacityAfterGeneration;
                try
                {
                    long existingAllocatedWeight = 0L;
                    foreach (var b in rackInfo.ExistingBins)
                        existingAllocatedWeight = checked(existingAllocatedWeight + b.MaxWeightGrams);

                    var addedAllocatedWeight = checked((long)totalNewBins * dto.MaxWeightGrams);
                    totalCapacityAfterGeneration = checked(existingAllocatedWeight + addedAllocatedWeight);
                }
                catch (OverflowException)
                {
                    return new BulkGenerateBinsTxOutcome(
                        Response: null,
                        Error: Error.Validation(
                            "StorageBin.WeightOverflow",
                            "Calculated bin weight capacity exceeds the maximum supported value."),
                        AisleId: rackInfo.WarehouseAisleId,
                        WarehouseCode: rackInfo.WarehouseCode,
                        ZoneCode: rackInfo.ZoneCode,
                        AisleCode: rackInfo.AisleCode,
                        RackCode: rackInfo.RackCode,
                        LockMs: lockSw.Elapsed.TotalMilliseconds,
                        FetchMs: fetchSw.Elapsed.TotalMilliseconds);
                }

                if (totalCapacityAfterGeneration > rackInfo.MaxLoadWeightGrams)
                {
                    return new BulkGenerateBinsTxOutcome(
                        Response: null,
                        Error: Error.Validation(
                            "StorageBin.ExceedsRackLoadLimit",
                            $"Total bin weight capacity ({totalCapacityAfterGeneration:N0} g) exceeds rack structural limit ({rackInfo.MaxLoadWeightGrams:N0} g)."),
                        AisleId: rackInfo.WarehouseAisleId,
                        WarehouseCode: rackInfo.WarehouseCode,
                        ZoneCode: rackInfo.ZoneCode,
                        AisleCode: rackInfo.AisleCode,
                        RackCode: rackInfo.RackCode,
                        LockMs: lockSw.Elapsed.TotalMilliseconds,
                        FetchMs: fetchSw.Elapsed.TotalMilliseconds);
                }

                var existingCoords = new HashSet<(int LevelNumber, int BinNumber)>(rackInfo.ExistingBins.Count);
                foreach (var b in rackInfo.ExistingBins)
                    existingCoords.Add((b.LevelNumber, b.BinNumber));

                var newBins = new List<StorageBin>(totalNewBins);
                for (int level = dto.StartLevel; level <= dto.EndLevel; level++)
                {
                    for (int binNum = 1; binNum <= dto.BinsPerLevel; binNum++)
                    {
                        if (existingCoords.Contains((level, binNum)))
                        {
                            return new BulkGenerateBinsTxOutcome(
                                Response: null,
                                Error: Error.Conflict(
                                    "StorageBin.DuplicatePosition",
                                    $"Bin at Level {level}, Position {binNum} already exists on rack '{rackInfo.RackCode}'."),
                                AisleId: rackInfo.WarehouseAisleId,
                                WarehouseCode: rackInfo.WarehouseCode,
                                ZoneCode: rackInfo.ZoneCode,
                                AisleCode: rackInfo.AisleCode,
                                RackCode: rackInfo.RackCode,
                                LockMs: lockSw.Elapsed.TotalMilliseconds,
                                FetchMs: fetchSw.Elapsed.TotalMilliseconds);
                        }

                        var bin = dto.ToEntity();
                        bin.WarehouseRackId = rackId;
                        bin.LevelNumber = level;
                        bin.BinNumber = binNum;
                        bin.BinCode = $"L{level}-B{binNum:D2}";
                        bin.LocationBarcode = WarehouseMapper.BuildLocationBarcode(
                            rackInfo.WarehouseCode,
                            rackInfo.ZoneCode,
                            rackInfo.AisleCode,
                            rackInfo.RackCode,
                            level,
                            binNum);
                        bin.Status = BinStatus.Available;

                        newBins.Add(bin);
                    }
                }

                var saveSw = Stopwatch.StartNew();
                using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                    "WarehouseService.BulkGenerateBins.DbSave",
                    ActivityKind.Internal);

                dbContext.StorageBins.AddRange(newBins);
                await dbContext.SaveChangesAsync(token);

                saveSw.Stop();
                dbSpan?.SetTag("db.inserted_rows", newBins.Count);
                dbSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);

                var summaries = new List<StorageBinSummaryDto>(newBins.Count);
                foreach (var bin in newBins)
                    summaries.Add(bin.ToSummaryDto());

                var result = new BulkGenerateBinsResultDto(rackId, summaries.Count, summaries);

                return new BulkGenerateBinsTxOutcome(
                    Response: result,
                    Error: null,
                    AisleId: rackInfo.WarehouseAisleId,
                    WarehouseCode: rackInfo.WarehouseCode,
                    ZoneCode: rackInfo.ZoneCode,
                    AisleCode: rackInfo.AisleCode,
                    RackCode: rackInfo.RackCode,
                    LockMs: lockSw.Elapsed.TotalMilliseconds,
                    FetchMs: fetchSw.Elapsed.TotalMilliseconds,
                    SaveMs: saveSw.Elapsed.TotalMilliseconds);
            }, ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.DuplicateConflict");
            return Error.Conflict(
                "StorageBin.DuplicateConflict",
                "One or more generated bin barcodes or positions already exist.");
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsForeignKeyViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.NotFound");
            return Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found.");
        }

        activity?.SetTag("db.lock_wait_ms", txOutcome.LockMs);
        if (txOutcome.AisleId > 0)
            activity?.SetTag("aisle.id", txOutcome.AisleId);

        if (txOutcome.Error is { } txError)
        {
            activity?.SetStatus(ActivityStatusCode.Error, txError.Code);
            return txError;
        }

        var resultDto = txOutcome.Response!;

        // Persist idempotency BEFORE read-cache invalidation so no concurrent caller misses it.
        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentBulkGenerateBinsEntry(requestFingerprint, resultDto),
                options => options
                    .SetDuration(TimeSpan.FromHours(24))
                    .SetFailSafe(false),
                token: CancellationToken.None);
        }

        await fusionCache.RemoveAsync(BinsByRackCacheKey(rackId), token: CancellationToken.None);
        await fusionCache.RemoveAsync(RacksByAisleCacheKey(txOutcome.AisleId), token: CancellationToken.None);
        await InvalidateWarehouseListCacheAsync(CancellationToken.None);

        totalSw.Stop();
        activity?.SetTag("bins.generated_count", resultDto.GeneratedCount);
        activity?.SetTag("db.fetch_ms", txOutcome.FetchMs);
        activity?.SetTag("db.save_ms", txOutcome.SaveMs);
        activity?.SetTag("elapsed_ms", totalSw.Elapsed.TotalMilliseconds);

        if (totalSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow bulk bin generation ({ElapsedMs:F2} ms, Lock={LockMs:F2} ms, Fetch={FetchMs:F2} ms, Save={SaveMs:F2} ms) for RackId={RackId}, Count={Count}.",
                totalSw.Elapsed.TotalMilliseconds, txOutcome.LockMs, txOutcome.FetchMs, txOutcome.SaveMs, rackId, resultDto.GeneratedCount);
        }

        logger.LogInformation(
            "Generated {Count} storage bins on rack {RackId} ({WarehouseCode}-{ZoneCode}-{AisleCode}-{RackCode}).",
            resultDto.GeneratedCount, rackId, txOutcome.WarehouseCode, txOutcome.ZoneCode, txOutcome.AisleCode, txOutcome.RackCode);

        return resultDto;
    }
    // =========================================================
    // Cache Invalidation Helpers (Multi-Instance Safe via Tags)
    // =========================================================

    private async Task InvalidateWarehouseListCacheAsync(CancellationToken ct)
    {
        await fusionCache.RemoveByTagAsync(WarehousesListTag, token: ct);
    }

    private async Task InvalidateWarehouseCacheAsync(int warehouseId, CancellationToken ct)
    {
        await fusionCache.RemoveByTagAsync(WarehousesListTag, token: ct);
        await fusionCache.RemoveAsync(WarehouseByIdCacheKey(warehouseId), token: ct);
    }

    // =========================================================
    // Validation, Normalization & Cryptographic Helpers
    // =========================================================

    private static Result ValidateAndNormalizeCreateDto(
        CreateWarehouseDto dto,
        out string normalizedCode,
        out string? normalizedPlantCode,
        out string normalizedName,
        out string normalizedGov,
        out string normalizedCity,
        out string normalizedAddress)
    {
        normalizedCode = string.Empty;
        normalizedPlantCode = null;
        normalizedName = string.Empty;
        normalizedGov = string.Empty;
        normalizedCity = string.Empty;
        normalizedAddress = string.Empty;

        if (!Enum.IsDefined(dto.WarehouseType))
            return Error.Validation("Warehouse.InvalidType", "Invalid warehouse type.");

        if (string.IsNullOrWhiteSpace(dto.Code))
            return Error.Validation("Warehouse.CodeRequired", "Warehouse code is required.");

        normalizedCode = dto.Code.Trim().ToUpperInvariant();
        if (normalizedCode.Length > MaxWarehouseCodeLength)
            return Error.Validation("Warehouse.CodeTooLong", $"Warehouse code cannot exceed {MaxWarehouseCodeLength} characters.");

        if (normalizedCode.AsSpan().IndexOfAnyExcept(AllowedHierarchyCodeChars) >= 0)
            return Error.Validation("Warehouse.InvalidCodeFormat", "Warehouse code may contain only letters, digits, hyphens, and underscores.");

        if (dto.WarehouseType == WarehouseType.PlantBuffer)
        {
            if (string.IsNullOrWhiteSpace(dto.PlantCode))
                return Error.Validation("Warehouse.PlantCodeRequired", "PlantCode is required when WarehouseType is PlantBuffer.");

            normalizedPlantCode = dto.PlantCode.Trim().ToUpperInvariant();
            if (normalizedPlantCode.Length > MaxPlantCodeLength)
                return Error.Validation("Warehouse.PlantCodeTooLong", $"PlantCode cannot exceed {MaxPlantCodeLength} characters.");
        }
        else if (!string.IsNullOrWhiteSpace(dto.PlantCode))
        {
            return Error.Validation("Warehouse.PlantCodeNotAllowed", "PlantCode can only be specified for PlantBuffer warehouses.");
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Error.Validation("Warehouse.NameRequired", "Warehouse name is required.");

        normalizedName = dto.Name.Trim();
        if (normalizedName.Length > MaxWarehouseNameLength)
            return Error.Validation("Warehouse.NameTooLong", $"Warehouse name cannot exceed {MaxWarehouseNameLength} characters.");

        if (string.IsNullOrWhiteSpace(dto.Governorate))
            return Error.Validation("Warehouse.GovernorateRequired", "Governorate is required.");

        normalizedGov = dto.Governorate.Trim();
        if (normalizedGov.Length > MaxGovernorateLength)
            return Error.Validation("Warehouse.GovernorateTooLong", $"Governorate cannot exceed {MaxGovernorateLength} characters.");

        if (string.IsNullOrWhiteSpace(dto.City))
            return Error.Validation("Warehouse.CityRequired", "City is required.");

        normalizedCity = dto.City.Trim();
        if (normalizedCity.Length > MaxCityLength)
            return Error.Validation("Warehouse.CityTooLong", $"City cannot exceed {MaxCityLength} characters.");

        if (string.IsNullOrWhiteSpace(dto.Address))
            return Error.Validation("Warehouse.AddressRequired", "Address is required.");

        normalizedAddress = dto.Address.Trim();
        if (normalizedAddress.Length > MaxAddressLength)
            return Error.Validation("Warehouse.AddressTooLong", $"Address cannot exceed {MaxAddressLength} characters.");

        if (dto.Latitude is < -90m or > 90m)
            return Error.Validation("Warehouse.InvalidLatitude", "Latitude must be between -90 and 90.");

        if (dto.Longitude is < -180m or > 180m)
            return Error.Validation("Warehouse.InvalidLongitude", "Longitude must be between -180 and 180.");

        if ((dto.OperatingStartTime, dto.OperatingEndTime) is (TimeOnly start, TimeOnly end) && end == start)
            return Error.Validation("Warehouse.InvalidOperatingHours", "OperatingEndTime must differ from OperatingStartTime.");

        return Result.Success();
    }

    private static Result ValidateAndNormalizeUpdateDto(
        UpdateWarehouseDto dto,
        out string normalizedName,
        out string normalizedGov,
        out string normalizedCity,
        out string normalizedAddress)
    {
        normalizedName = string.Empty;
        normalizedGov = string.Empty;
        normalizedCity = string.Empty;
        normalizedAddress = string.Empty;

        if (!Enum.IsDefined(dto.Status))
            return Error.Validation("Warehouse.InvalidStatus", "Invalid warehouse status.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Error.Validation("Warehouse.NameRequired", "Warehouse name is required.");

        normalizedName = dto.Name.Trim();
        if (normalizedName.Length > MaxWarehouseNameLength)
            return Error.Validation("Warehouse.NameTooLong", $"Warehouse name cannot exceed {MaxWarehouseNameLength} characters.");

        if (string.IsNullOrWhiteSpace(dto.Governorate))
            return Error.Validation("Warehouse.GovernorateRequired", "Governorate is required.");

        normalizedGov = dto.Governorate.Trim();
        if (normalizedGov.Length > MaxGovernorateLength)
            return Error.Validation("Warehouse.GovernorateTooLong", $"Governorate cannot exceed {MaxGovernorateLength} characters.");

        if (string.IsNullOrWhiteSpace(dto.City))
            return Error.Validation("Warehouse.CityRequired", "City is required.");

        normalizedCity = dto.City.Trim();
        if (normalizedCity.Length > MaxCityLength)
            return Error.Validation("Warehouse.CityTooLong", $"City cannot exceed {MaxCityLength} characters.");

        if (string.IsNullOrWhiteSpace(dto.Address))
            return Error.Validation("Warehouse.AddressRequired", "Address is required.");

        normalizedAddress = dto.Address.Trim();
        if (normalizedAddress.Length > MaxAddressLength)
            return Error.Validation("Warehouse.AddressTooLong", $"Address cannot exceed {MaxAddressLength} characters.");

        if (dto.Latitude is < -90m or > 90m)
            return Error.Validation("Warehouse.InvalidLatitude", "Latitude must be between -90 and 90.");

        if (dto.Longitude is < -180m or > 180m)
            return Error.Validation("Warehouse.InvalidLongitude", "Longitude must be between -180 and 180.");

        if ((dto.OperatingStartTime, dto.OperatingEndTime) is (TimeOnly start, TimeOnly end) && end == start)
            return Error.Validation("Warehouse.InvalidOperatingHours", "OperatingEndTime must differ from OperatingStartTime.");

        return Result.Success();
    }

    private static Result ValidateAndNormalizeCreateZoneDto(
        CreateWarehouseZoneDto dto,
        out string normalizedCode,
        out string normalizedName)
    {
        normalizedCode = string.Empty;
        normalizedName = string.Empty;

        if (!Enum.IsDefined(dto.ZoneType))
            return Error.Validation("WarehouseZone.InvalidZoneType", "Invalid storage zone type.");

        if (!Enum.IsDefined(dto.VelocityClass))
            return Error.Validation("WarehouseZone.InvalidVelocityClass", "Invalid storage velocity class.");

        if (string.IsNullOrWhiteSpace(dto.Code))
            return Error.Validation("WarehouseZone.CodeRequired", "Zone code is required.");

        normalizedCode = dto.Code.Trim().ToUpperInvariant();
        if (normalizedCode.Length > MaxZoneCodeLength)
            return Error.Validation("WarehouseZone.CodeTooLong", $"Zone code cannot exceed {MaxZoneCodeLength} characters.");

        if (normalizedCode.AsSpan().IndexOfAnyExcept(AllowedHierarchyCodeChars) >= 0)
            return Error.Validation("WarehouseZone.InvalidCodeFormat", "Zone code may contain only letters, digits, hyphens, and underscores.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Error.Validation("WarehouseZone.NameRequired", "Zone name is required.");

        normalizedName = dto.Name.Trim();
        if (normalizedName.Length > MaxZoneNameLength)
            return Error.Validation("WarehouseZone.NameTooLong", $"Zone name cannot exceed {MaxZoneNameLength} characters.");

        return Result.Success();
    }

    private static Result ValidateAndNormalizeCreateAisleDto(
        CreateWarehouseAisleDto dto,
        out string normalizedCode)
    {
        normalizedCode = string.Empty;

        if (string.IsNullOrWhiteSpace(dto.Code))
            return Error.Validation("WarehouseAisle.CodeRequired", "Aisle code is required.");

        normalizedCode = dto.Code.Trim().ToUpperInvariant();
        if (normalizedCode.Length > MaxAisleCodeLength)
            return Error.Validation("WarehouseAisle.CodeTooLong", $"Aisle code cannot exceed {MaxAisleCodeLength} characters.");

        if (normalizedCode.AsSpan().IndexOfAnyExcept(AllowedHierarchyCodeChars) >= 0)
            return Error.Validation("WarehouseAisle.InvalidCodeFormat", "Aisle code may contain only letters, digits, hyphens, and underscores.");

        if (dto.EntranceDistanceFromDockMeters is < 0m or > MaxDockDistanceMeters)
            return Error.Validation("WarehouseAisle.InvalidDockDistance", $"Entrance distance from dock must be between 0 and {MaxDockDistanceMeters} meters.");

        if (dto.AisleWidthCm is <= 0 or > MaxAisleWidthCm)
            return Error.Validation("WarehouseAisle.InvalidWidth", $"Aisle width must be between 1 and {MaxAisleWidthCm} cm.");

        return Result.Success();
    }

    private static Result ValidateAndNormalizeCreateRackDto(
        CreateWarehouseRackDto dto,
        out string normalizedCode)
    {
        normalizedCode = string.Empty;

        if (!Enum.IsDefined(dto.Side))
            return Error.Validation("WarehouseRack.InvalidSide", "Invalid rack side.");

        if (string.IsNullOrWhiteSpace(dto.Code))
            return Error.Validation("WarehouseRack.CodeRequired", "Rack code is required.");

        normalizedCode = dto.Code.Trim().ToUpperInvariant();
        if (normalizedCode.Length > MaxRackCodeLength)
            return Error.Validation("WarehouseRack.CodeTooLong", $"Rack code cannot exceed {MaxRackCodeLength} characters.");

        if (normalizedCode.AsSpan().IndexOfAnyExcept(AllowedHierarchyCodeChars) >= 0)
            return Error.Validation("WarehouseRack.InvalidCodeFormat", "Rack code may contain only letters, digits, hyphens, and underscores.");

        if (dto.TotalDistanceFromDockMeters is < 0m or > MaxDockDistanceMeters)
            return Error.Validation("WarehouseRack.InvalidDockDistance", $"Total distance from dock must be between 0 and {MaxDockDistanceMeters} meters.");

        if (dto.MaxLoadWeightGrams is <= 0L or > MaxRackLoadWeightGrams)
            return Error.Validation("WarehouseRack.InvalidMaxLoadWeight", $"Rack max load weight must be between 1 and {MaxRackLoadWeightGrams:N0} grams.");

        return Result.Success();
    }

    private static Result ValidateBulkGenerateBinsDto(BulkGenerateBinsDto dto, out int totalNewBins)
    {
        totalNewBins = 0;

        if (!Enum.IsDefined(dto.BinRole))
            return Error.Validation("StorageBin.InvalidBinRole", "Invalid storage bin role.");

        if (dto.StartLevel < 1)
            return Error.Validation("StorageBin.InvalidStartLevel", "Start level must be at least 1.");

        if (dto.EndLevel < dto.StartLevel || dto.EndLevel > MaxRackLevel)
            return Error.Validation("StorageBin.InvalidEndLevel", $"End level must be between {dto.StartLevel} and {MaxRackLevel}.");

        if (dto.BinsPerLevel is < 1 or > MaxBinsPerLevel)
            return Error.Validation("StorageBin.InvalidBinsPerLevel", $"Bins per level must be between 1 and {MaxBinsPerLevel}.");

        totalNewBins = (dto.EndLevel - dto.StartLevel + 1) * dto.BinsPerLevel;
        if (totalNewBins > MaxBinsPerBatch)
            return Error.Validation("StorageBin.BatchLimitExceeded", $"Cannot generate more than {MaxBinsPerBatch} bins in a single batch.");

        if (dto.LengthCm is <= 0 or > MaxBinDimensionCm ||
            dto.WidthCm is <= 0 or > MaxBinDimensionCm ||
            dto.HeightCm is <= 0 or > MaxBinDimensionCm)
        {
            return Error.Validation("StorageBin.InvalidDimensions", $"Bin dimensions must be between 1 and {MaxBinDimensionCm} cm.");
        }

        if (dto.MaxWeightGrams is <= 0L or > MaxBinWeightGrams)
            return Error.Validation("StorageBin.InvalidMaxWeight", $"Bin max weight capacity must be between 1 and {MaxBinWeightGrams:N0} grams.");

        return Result.Success();
    }

    private static Error MapDuplicateConflictError(
        UniqueConstraintTarget target,
        string code,
        string? plantCode)
        => target switch
        {
            UniqueConstraintTarget.WarehouseCode => Error.Conflict(
                "Warehouse.DuplicateCode", $"A warehouse with code '{code}' already exists."),
            UniqueConstraintTarget.WarehousePlantCode => Error.Conflict(
                "Warehouse.DuplicatePlantCode", $"PlantCode '{plantCode}' is already linked to another PlantBuffer warehouse."),
            _ => Error.Conflict(
                "Warehouse.DuplicateConflict", "A warehouse with the same Code or PlantCode already exists.")
        };

    private static bool TryNormalizeLocationBarcode(string? rawBarcode, out string normalizedBarcode)
    {
        normalizedBarcode = string.Empty;
        if (string.IsNullOrWhiteSpace(rawBarcode))
            return false;

        var trimmed = rawBarcode.AsSpan().Trim();
        if (trimmed.IsEmpty || trimmed.Length > MaxLocationBarcodeLength)
            return false;

        if (trimmed.IndexOfAnyExcept(AllowedLocationBarcodeChars) >= 0)
            return false;

        if (trimmed.Length == rawBarcode.Length && !trimmed.ContainsAnyInRange('a', 'z'))
        {
            normalizedBarcode = rawBarcode;
            return true;
        }

        Span<char> upperBuffer = stackalloc char[MaxLocationBarcodeLength];
        trimmed.ToUpperInvariant(upperBuffer);
        normalizedBarcode = new string(upperBuffer[..trimmed.Length]);
        return true;
    }

    private static IReadOnlyList<BinStockItemDto> MapStockItems(List<BinStockItem> items)
    {
        var list = new List<BinStockItemDto>(items.Count);
        foreach (var item in items)
            list.Add(item.ToDto());
        return list;
    }

    private static string ComputeActorScopeHash(string? actorId)
    {
        var normalizedActor = string.IsNullOrWhiteSpace(actorId) ? "anonymous" : actorId.Trim();
        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(normalizedActor), hash);
        return Convert.ToHexString(hash[..16]);
    }

    private static string ComputeCreateWarehouseFingerprint(
        CreateWarehouseDto dto,
        string normalizedCode,
        string? normalizedPlantCode,
        string normalizedName,
        string normalizedGov,
        string normalizedCity,
        string normalizedAddress)
    {
        var canonical = FormattableString.Invariant(
            $"{normalizedCode}|{(int)dto.WarehouseType}|{normalizedPlantCode ?? ""}|{normalizedName}|{normalizedGov}|{normalizedCity}|{normalizedAddress}|{dto.Latitude}|{dto.Longitude}|{dto.OperatingStartTime}|{dto.OperatingEndTime}|{dto.ActivateImmediately}");

        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(canonical), hash);
        return Convert.ToHexString(hash);
    }

    private static string ComputeCreateZoneFingerprint(
        int warehouseId,
        string normalizedCode,
        string normalizedName,
        StorageZoneType zoneType,
        StorageVelocityClass velocityClass,
        bool isActive)
    {
        var canonical = FormattableString.Invariant(
            $"{warehouseId}|{normalizedCode}|{normalizedName}|{(int)zoneType}|{(int)velocityClass}|{isActive}");

        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(canonical), hash);
        return Convert.ToHexString(hash);
    }

    private static string ComputeCreateAisleFingerprint(
        int zoneId,
        string normalizedCode,
        decimal entranceDistanceFromDockMeters,
        int aisleWidthCm,
        bool isActive)
    {
        var canonical = FormattableString.Invariant(
            $"{zoneId}|{normalizedCode}|{entranceDistanceFromDockMeters}|{aisleWidthCm}|{isActive}");

        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(canonical), hash);
        return Convert.ToHexString(hash);
    }

    private static string ComputeCreateRackFingerprint(
        int aisleId,
        string normalizedCode,
        RackSide side,
        decimal totalDistanceFromDockMeters,
        long maxLoadWeightGrams,
        bool isActive)
    {
        var canonical = FormattableString.Invariant(
            $"{aisleId}|{normalizedCode}|{(int)side}|{totalDistanceFromDockMeters}|{maxLoadWeightGrams}|{isActive}");

        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(canonical), hash);
        return Convert.ToHexString(hash);
    }

    private static string ComputeBulkGenerateBinsFingerprint(int rackId, BulkGenerateBinsDto dto)
    {
        var canonical = FormattableString.Invariant(
            $"{rackId}|{dto.StartLevel}|{dto.EndLevel}|{dto.BinsPerLevel}|{(int)dto.BinRole}|{dto.LengthCm}|{dto.WidthCm}|{dto.HeightCm}|{dto.MaxWeightGrams}|{dto.AllowMixedSkus}|{dto.AllowMixedBatches}");

        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(canonical), hash);
        return Convert.ToHexString(hash);
    }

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

    private static string EscapeLikePattern(string input)
        => input
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal)
            .Replace("[", "\\[", StringComparison.Ordinal);
}