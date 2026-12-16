# ADR-0002: In-Process Caching and Replay Store with FusionCache

- **Status:** Accepted
- **Date:** 2026-12-13
- **Scope:** `Finex.API`, `Finex.Application`, `Finex.Infrastructure`

## Context

Read paths in this WMS execute expensive relational traversals and JSON deserializations: `CategoriesController.GetTree` and `GetEffectiveSchema` require recursive parent-child resolution and JSON schema deserialization across `ProductCategories`; `WarehousesController.GetBinByBarcode` executes handheld scanner lookups under a `3.0 ms` slow-query threshold (`WarehouseService.SlowScannerQueryThresholdMs`); `ProductsController` serves high-frequency `GET` by ID, SKU, barcode, and paginated list traffic; `ProductionShiftsController` serves shift report summaries and nested SSCC container trees; and `ApiSecurityMiddleware` requires sub-millisecond nonce tracking with automatic TTL expiration.

## Decision

The host registers `ZiggyCreatures.FusionCache` (`2.9.0`) via `builder.Services.AddFusionCache();` in `backend/Finex/Finex.API/Program.cs` (line 59). Neither a distributed L2 cache (`IDistributedCache` / StackExchange.Redis) nor a FusionCache backplane is registered in `Program.cs` or `DependencyInjection.cs`; all caching operates strictly in-process over `IMemoryCache` using `IFusionCache`.

Nine cache and TTL entries are wired across five functional areas in `Finex.Application` and `Finex.Infrastructure`:

| Component & File                                                                                         | Key Pattern / Tag                                                                                                                       | Duration                                                      | Eager Refresh | Fail-Safe (Max / Throttle) | Factory Timeout (Soft / Hard) | Write-Path Invalidation                                                                |
| :------------------------------------------------------------------------------------------------------- | :-------------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------ | :------------ | :------------------------- | :---------------------------- | :------------------------------------------------------------------------------------- |
| `CategoryCatalogCache` (`Finex.Application/Services/Catalog/CategoryCatalogCache.cs`)                    | `catalog:categories:snapshot:v1`                                                                                                        | `24h`                                                         | `0.8f`        | `true` (`7d` / `30s`)      | `500ms` / `5s`                | `CatalogService` calls `RefreshProactivelyAsync` (serialized via `SemaphoreSlim(1,1)`) |
| `ProductService` details (`Finex.Application/Services/Products/ProductService.cs`)                       | `catalog:products:id:{id}`, `sku:{sku}`, `bc:{barcode}`                                                                                 | `10m`                                                         | `0.8f`        | `true` (`1h` / `15s`)      | `850ms` / `5s`                | `InvalidateProductKeysAsync` removes ID, old/new SKU, and old/new barcodes             |
| `ProductService` list (`ProductService.cs`)                                                              | `catalog:products:list:v{version}:c{categoryId}:s{status}:z{zone}:t{mode}:q{search}:p{page}:ps{pageSize}`                               | `25s`                                                         | Disabled      | Disabled                   | `850ms` / `5s`                | `Interlocked.Increment(ref _catalogVersion)` + in-flight version check                 |
| `ProductionShiftService` (`Finex.Application/Services/Production/ProductionShiftService.cs`)             | `production:reports:list:{statusKey}:p{page}:s{pageSize}`, `details:{reportId}` (Tag: `production:reports`)                             | `5m`                                                          | `0.8f`        | `true` (`30m` / `10s`)     | `250ms` / `5s`                | `RemoveByTagAsync("production:reports")` on ingest, approve, reject                    |
| `WarehouseService` list & bins (`Finex.Application/Services/Warehouses/WarehouseService.cs`)             | `warehouses:list:v1:t{type}:s{status}:g{gov}:q{search}:p{page}:ps{pageSize}` (Tag: `warehouses:list`), `warehouses:racks:{rackId}:bins` | `3m`                                                          | `0.8f`        | `true` (`15m` / `5s`)      | `150ms` / `3s`                | `RemoveByTagAsync("warehouses:list")` + targeted `RemoveAsync` on parent keys          |
| `WarehouseService` topology (`WarehouseService.cs`)                                                      | `warehouses:id:{id}`, `zones:{zoneId}:aisles`, `aisles:{aisleId}:racks`                                                                 | `5m`                                                          | `0.8f`        | `true` (`30m` / `5s`)      | `150ms` / `3s`                | Targeted `RemoveAsync` + `RemoveByTagAsync("warehouses:list")`                         |
| `WarehouseService` scanner (`WarehouseService.cs`)                                                       | `warehouses:bins:bc:{normalizedBarcode}`                                                                                                | `2m`                                                          | `0.8f`        | `true` (`10m` / `3s`)      | `50ms` / `2s`                 | `GetBinByBarcodeAsync` only (no bin update/delete endpoints exist yet)                 |
| Idempotency entries (`ProductService.cs`, `WarehouseService.cs`)                                         | `catalog:products:idem:{actor}:{key}`, `warehouses:*:idem:{actor}:{key}`                                                                | `24h`                                                         | Disabled      | Disabled                   | N/A (`SetAsync`)              | TTL expiration only                                                                    |
| `FusionCacheReplayProtectionStore` (`Finex.Infrastructure/Security/FusionCacheReplayProtectionStore.cs`) | `hmac_nonce:{nonceKey}`                                                                                                                 | `AllowedClockSkewSeconds * 2` (`120s` per `appsettings.json`) | Disabled      | `false`                    | N/A                           | TTL expiration only                                                                    |

To prevent cache pollution and reject malformed scanner input before hitting `IFusionCache` or SQL Server, `WarehouseService.GetBinByBarcodeAsync` pre-validates barcodes using SIMD `SearchValues<char>` (`AllowedLocationBarcodeChars`), and `ProductService.GetCachedDetailsAsync`, `ProductionShiftService.GetShiftReportByIdAsync`, and `WarehouseService` set `ctx.Options.SetDuration(TimeSpan.Zero)` inside the factory when SQL Server returns `null`. `CategoryCatalogCache` materializes a `CategoryCatalogSnapshot` containing `FrozenDictionary<int, CategorySnapshotNode>` (`ById`), `FrozenDictionary<string, int>` (`IdByCode`), `FrozenDictionary<int, EffectiveCategorySchemaDto?>` (`EffectiveSchemaById`), `ActiveTree`, and `AllTree`, allowing `ProductService` to hydrate category codes/names in memory without SQL joins (`ProductProjections.HydrateSummary`, `HydrateDetails`).

```mermaid
flowchart TD
    REQ["Read Request (Product, Category, Shift Report, Warehouse, Bin)"] --> FC{"IFusionCache L1 Hit?"}
    FC -- "Yes (Fresh)" --> RET["Return Cached DTO / Snapshot"]
    FC -- "Expired + FailSafe + SoftTimeout Exceeded" --> STALE["Serve Fail-Safe Stale Entry + Background Refresh"]
    FC -- "Miss" --> LOCK["FusionCache Stampede Lock (Per Key)"]
    LOCK --> DB["Query SQL Server via FinexDbContext (AsNoTracking)"]
    DB -- "Null" --> ZERO["Set Duration = 0 (Skip Caching) + Return 404"]
    DB -- "Found" --> STORE["Store in L1 IMemoryCache + Return DTO"]
```

## Alternatives Considered

1. **Direct `IMemoryCache` Without Stampede or Fail-Safe Wrappers:** Rejected because concurrent bursts (`150–200` VUs in `get-by-id-loadtest.js` and `mixed-3m-loadtest.js`) against uncached keys would trigger duplicate SQL Server queries (cache stampede) and expose callers directly to transient database latency spikes without soft-timeout fallback.
2. **Microsoft `HybridCache` (`Microsoft.Extensions.Caching.Hybrid`):** Rejected in favor of `ZiggyCreatures.FusionCache` (`2.9.0`) because `RemoveByTagAsync`, eager refresh (`0.8f`), and fail-safe soft/hard factory timeouts (`50ms`–`850ms`) were needed immediately for `WarehouseService` and `ProductionShiftService` without custom wrapper code.
3. **SQL Server Table for HMAC Nonce & Idempotency Storage:** Rejected on the write path to avoid extra transactional roundtrips and index lock contention on every signed shift submission (`ApiSecurityMiddleware`) and product/warehouse creation request.

## Consequences

### Positive Outcomes

- **Built-In Stampede & Timeout Protection:** `IFusionCache` serializes concurrent misses per cache key and caps DB wait times on hot endpoints (`50ms` soft timeout on scanner bin lookups, `150ms`–`850ms` on catalog/warehouse queries) while falling back to stale fail-safe data during transient slowdowns.
- **Zero-Join Product Hydration:** `CategoryCatalogCache` keeps `CategoryCatalogSnapshot` in `FrozenDictionary` structures (`24h` TTL, `7d` fail-safe), eliminating `ProductCategories` joins from `ProductsController` list and detail SQL queries.
- **O(1) List Cache Busting:** `ProductService` increments `_catalogVersion` atomically on every product write, invalidating all dynamic filter/pagination key permutations without scanning keys.

### Negative Trade-offs & Operational Friction

- **Single-Instance Only (No L2 Redis or Backplane Wired Yet):** Although `WarehouseService.cs` comments label tag invalidation as `"Multi-Instance Safe via Tags"`, `Program.cs` currently calls `AddFusionCache()` with in-process `IMemoryCache` L1 only and no Redis L2 or backplane. Adding Redis L2 (`IDistributedCache`) and a FusionCache backplane is required as a future multi-node scaling step; running more than one API instance before that wiring causes cross-node stale caches, desynchronized `_catalogVersion` counters in `ProductService`, and broken HMAC replay protection (`FusionCacheReplayProtectionStore`).
- **Process-Volatile Replay & Idempotency State:** `hmac_nonce:*`, `catalog:products:idem:*`, and `warehouses:*:idem:*` reside solely in process memory. Any API restart or deployment immediately clears all active `24h` idempotency records and `120s` replay nonces.
- **Cross-Module Stale Metadata Coupling:** `CatalogService` refreshes `CategoryCatalogCache` after category updates, but does not increment `ProductService._catalogVersion` or evict `catalog:products:*` entries, leaving cached `ProductSummaryDto` and `ProductDetailsDto` records with old `CategoryCode`/`CategoryName` values until their `25s`/`10m` TTL expires.
- **Unbounded L1 Memory Growth Risk:** `Program.cs` configures no `MemoryCacheOptions.SizeLimit` or `FusionCacheEntryOptions.Size`. High-cardinality `ProductListCacheKey` search permutations, `24h` idempotency payloads, and `CategoryCatalogSnapshot` graphs remain in heap until TTL expiration or GC pressure.
