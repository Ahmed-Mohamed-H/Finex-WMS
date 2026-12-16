# Finex WMS & Supply Chain Execution Platform

Finex is a `.NET 10` (`net10.0`) Warehouse Management System (WMS) backend paired with a React + Vite frontend scaffold. The backend implements product catalog management with dynamic JSON technical specification schemas, HMAC-SHA256 authenticated plant shift production ingestion with SSCC pallet-to-carton container trees, and multi-warehouse physical topology management (`Warehouse` -> `WarehouseZone` -> `WarehouseAisle` -> `WarehouseRack` -> `StorageBin`) backed by SQL Server and in-process `FusionCache`.

---

## 1. System Overview & Delivery Scope

### Operational Problem & Engineering Philosophy

Manufacturing and distribution operations require strict structural validation before inventory enters physical storage:

- **Dynamic Product Schemas Without DDL Migrations:** Root product categories (`ProductCategory`) store typed `CategoryAttributeSchema` definitions in a SQL Server `json` column, inherited across up to 20 hierarchy levels. `CatalogService` enforces non-breaking schema evolution via SQL Server `OPENJSON`, `JSON_PATH_EXISTS`, and `JSON_VALUE` checks before allowing attribute removal or type changes.
- **Tamper-Evident Plant Shift Ingestion:** Production lines submit shift output (`ShiftProductionReport`) with nested SSCC pallet/carton barcodes (`ProducedLineSsccBarcode`). `ApiSecurityMiddleware` verifies dual-key HMAC-SHA256 signatures, clock skew, bounded payloads, and single-use nonces (`FusionCacheReplayProtectionStore`) before `ProductionShiftService` persists the shift inside a retry-safe database transaction.
- **Sub-Millisecond Read & Scanner Lookups:** `CategoryCatalogCache` materializes category trees and effective schemas into `FrozenDictionary` snapshots, while `ProductService`, `ProductionShiftService`, and `WarehouseService` cache projections in `FusionCache` (`ZiggyCreatures.FusionCache` `2.9.0`) with eager refresh, fail-safe fallbacks, and write-path invalidation.
- **Compile-Time Mapping & Railway Error Handling:** `Riok.Mapperly` (`4.3.1`) generates zero-reflection DTO mappings and `IQueryable` projections, while `Result` / `Result<T>` values map deterministically via `ResultExtensions.ToActionResult` to `ApiResponse<T>` or RFC 7807 `ProblemDetails`.

Architectural decisions and operational trade-offs are recorded in `./docs/adr/`:

- [ADR-0001: Clean Architecture and .NET 10 Runtime](./docs/adr/0001-clean-architecture-and-net10.md)
- [ADR-0002: In-Process Caching and Replay Store with FusionCache](./docs/adr/0002-hybrid-caching-with-fusioncache.md)
- [ADR-0003: Compile-Time Object Mapping with Mapperly](./docs/adr/0003-source-generated-mapping-with-mapperly.md)
- [ADR-0004: Idempotency and API Security Pipeline](./docs/adr/0004-idempotency-and-api-security-pipeline.md)

### Delivery Phase Matrix

| Phase       | Status                          | Implemented Modules & Capabilities                                                                                                                                                                                                                                                                                             | Verification & Benchmark Evidence                                                                                                                                                                                                                                                                                                                                                          |
| :---------- | :------------------------------ | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Phase 1** | Implemented (API + Persistence) | **Catalog Categories** (`CategoriesController`, `CatalogService`, `CategoryCatalogCache`, `ProductCategory`): 20-level tree, root `CategoryAttributeSchema`, SQL JSON breaking-change guards, proactive snapshot cache.                                                                                                        | Unit test specs in `backend/Finex/tests/Finex.UnitTests/Catalog/` (`CatalogServiceTests`, `CategoryCatalogSnapshotTests`, `CategorySchemaDomainTests`).                                                                                                                                                                                                                                    |
| **Phase 1** | Implemented (API + Persistence) | **Product Master Data** (`ProductsController`, `ProductService`, `ProductSpecValidator`, `ProductFingerprintService`, `Product`): physical dimension/weight constraints, `RowVersion` optimistic concurrency, `Idempotency-Key` fingerprinting, version-bumped list cache.                                                     | Verified by all 5 `k6` scripts in `backend/Finex/` (`679,175` HTTP requests total): `loadtest.js` (`544.56 req/s`), `get-by-id-loadtest.js` (`9,286.84 req/s`), `get-list-30s-loadtest.js` (`349.25 req/s` / `174.63 iter/s`), `mixed-3m-loadtest.js` (`1,758.45 req/s`), and `burn-5m-test.js` (`513.49 req/s` / `256.75 iter/s`) — `100.00%` check pass rate and all SLA thresholds met. |
| **Phase 1** | Implemented (API + Persistence) | **Production Shift Ingestion** (`ProductionShiftsController`, `ProductionShiftService`, `ShiftProductionReport`, `ProducedLine`, `ProducedLineSsccBarcode`): `[RequireHmacSignature]` ingestion, pallet-to-carton SSCC hierarchy, approve/reject state machine with revision superseding.                                      | Enforced by `ApiSecurityMiddleware` HMAC/nonce checks, `ShiftProductionReportDtoValidator`, and SQL Server unique/check constraints (`UX_ShiftProductionReports_ActiveShift`, `UX_ProducedLineSsccBarcodes_ActiveSscc`).                                                                                                                                                                   |
| **Phase 1** | Implemented (API + Persistence) | **Warehouse Topology & Bins** (`WarehousesController`, `WarehouseService`, `Warehouse`, `WarehouseZone`, `WarehouseAisle`, `WarehouseRack`, `StorageBin`): auto-seeded `Z0`/`A00`/`R00`/`L1-B01` receiving dock, bulk bin generation, SIMD-validated scanner lookup (`3.0 ms` slow-query threshold), `Idempotency-Key` replay. | Verified by 15m `k6` soak & concurrency audit (`4,405,699` requests, `4,892.8 req/s`, `3.52 ms` p50, `0.0000%` 5xx/deadlocks, `100%` cache & `RowVersion`/`Idempotency-Key` race accuracy) and SQL Server check constraints (`StorageBinConfiguration`, `WarehouseConfiguration`).                                                                                                         |
| **Phase 2** | In Progress / Scaffolded        | **Bin Stock & Transfers** (`BinStockItem`, `StockTransferOrder`, `StockTransferItem`): EF Core entities and table configurations exist; `BinStockItem` is read in `GetBinByBarcodeAsync`; transfer/stock mutation services and controllers are not yet implemented.                                                            | Schema verified in `BinStockItemConfiguration.cs`, `StockTransferOrderConfiguration.cs`, and `StockTransferItemConfiguration.cs`.                                                                                                                                                                                                                                                          |
| **Phase 2** | In Progress / Scaffolded        | **Auth, Background Workers & Frontend** (`ResilientBackgroundService` abstract base with zero registered workers; JWT RBAC `TODO` in `ProductionShiftsController.cs`; `frontend/` React 19 + Vite 8 + shadcn scaffold).                                                                                                        | Verified in `Program.cs`, `ProductionShiftsController.cs`, `ResilientBackgroundService.cs`, and `frontend/src/App.tsx`.                                                                                                                                                                                                                                                                    |

---

## 2. System Architecture & End-to-End Request Lifecycle

### Compile-Time Dependency Topology

```mermaid
flowchart TD
    subgraph CompileTime ["Compile-Time .NET 10 Solution (backend/Finex/Finex.slnx)"]
        API["Finex.API (Controllers, Middlewares, Filters, Observability)"]
        APP["Finex.Application (Services, DTOs, Validators, Mappers)"]
        INFRA["Finex.Infrastructure (FinexDbContext, Security, Background)"]
        DOM["Finex.Domain (Entities, Enums, ValueObjects)"]
        CLI["HmacSignatureHelper (Standalone CLI Signer)"]

        API --> APP
        API --> INFRA
        INFRA --> APP
        APP --> DOM
    end

    subgraph RuntimeInfra ["Runtime Dependencies"]
        SQL["SQL Server (DefaultConnection)"]
        FC["FusionCache L1 (In-Process IMemoryCache)"]
        SEQ["Datalust Seq 2024.3 (HTTP OTLP + Serilog Sink, Port 5341)"]
    end

    INFRA -.->|"EF Core 10.0.15 + SqlClient"| SQL
    API -.->|"AddFusionCache (No L2 Redis)"| FC
    API -.->|"Serilog + OpenTelemetry 1.21.0"| SEQ
```

### Exact HTTP Middleware Pipeline (`Finex.API/Program.cs`)

1. **Kestrel Hardening (`builder.HardenFinexServerHost()`):** Sets `KestrelServerOptions.AddServerHeader = false` (`SecurityHeadersExtensions.cs`).
2. **Security & Cache Headers (`app.UseFinexSecurityHeaders(allowCrossSiteFrontend: false)`):** Injects `Cache-Control: no-store, no-cache, must-revalidate` and `Pragma: no-cache` on response start, applies `NetEscapades.AspNetCore.SecurityHeaders` (`1.3.1`) default API headers, removes `X-Powered-By`, `X-AspNet-Version`, and `X-AspNetMvc-Version`, sets `Cross-Origin-Resource-Policy: same-site`, enables 2-year HSTS outside Development, and applies a docs CSP on `/scalar` and `/openapi` in Development.
3. **Exception Handling (`app.UseExceptionHandler()`):** Dispatches unhandled exceptions to `GlobalExceptionHandler` (`IExceptionHandler`), returning `499` for client-aborted requests, `4xx` for `BadHttpRequestException`, `504` for `TimeoutException`, and `500` RFC 7807 `ProblemDetails` with `traceId` (`ProblemDetailsExtensions.cs`).
4. **HTTPS Redirection (`app.UseHttpsRedirection()`):** Redirects HTTP requests to HTTPS.
5. **Status Code Pages (`app.UseStatusCodePages()`):** Formats bare error status codes using the registered `ProblemDetails` service.
6. **Structured Request Logging (`app.UseFinexRequestLogging()`):** Runs `Serilog` request logging (`RequestLoggingExtensions.cs`), enriching `4xx`/`5xx` responses with `/24`-masked `RemoteIpClass` and `IdempotencyKeyPresent`.
7. **OpenAPI & Scalar (`app.MapOpenApi()`, `app.MapScalarApiReference()`):** Active when `app.Environment.IsDevelopment()` is true.
8. **Routing (`app.UseRouting()`):** Resolves endpoint metadata (including `[RequireHmacSignature]`).
9. **Authorization (`app.UseAuthorization()`):** Evaluates authorization metadata (no authentication scheme or `[Authorize]` attributes are currently configured).
10. **Conditional HMAC & Replay Branch (`app.UseWhen(predicate, branch)`):** Runs `ApiSecurityMiddleware` exclusively on endpoints decorated with `[RequireHmacSignature]`.
11. **Endpoint Execution (`app.MapControllers()`):** Executes MVC controllers with global `FluentValidationActionFilter`.

### Write-Path Execution Trace (Signed Production Shift Ingestion)

```mermaid
sequenceDiagram
    participant Client as "Plant Client"
    participant Sec as "ApiSecurityMiddleware"
    participant Store as "FusionCacheReplayProtectionStore"
    participant Filter as "FluentValidationActionFilter"
    participant Svc as "ProductionShiftService"
    participant Db as "FinexDbContext / SQL Server"
    participant Cache as "IFusionCache (L1)"

    Client->>Sec: "POST /api/production-shifts/reports (X-Timestamp, X-Signature, X-Idempotency-Key)"
    Sec->>Sec: "Validate POST, headers, UUID D, skew <= 60s, body <= 1MB, dual-key HMAC-SHA256"
    alt "Invalid Header, Skew, Size, or Signature"
        Sec-->>Client: "401 / 408 / 413 RFC 7807 ProblemDetails"
    else "Signature Valid"
        Sec->>Store: "TryConsumeNonceAsync(hmac_nonce:{key}, TTL = 120s, FailSafe = false)"
        alt "Nonce Already Present"
            Store-->>Sec: "false"
            Sec-->>Client: "401 Unauthorized (ReplayBlocked)"
        else "First Nonce Claim"
            Store-->>Sec: "true"
            Sec->>Filter: "Invoke next() with seekable buffered body"
            Filter->>Filter: "Run ShiftProductionReportDtoValidator (+ line/container validators)"
            alt "Validation Fails"
                Filter-->>Client: "400 Bad Request ValidationProblemDetails"
            else "Valid DTO"
                Filter->>Svc: "IngestShiftReportAsync(dto)"
                Svc->>Svc: "Check duplicate SSCCs across entire report"
                Svc->>Db: "ExecuteInTransactionAsync: check existing shift reports, compute RevisionNumber, insert ShiftProductionReport + ProducedLines + SsccBarcodes"
                Db-->>Svc: "Commit transaction and return report.Id"
                Svc->>Cache: "RemoveByTagAsync(production:reports)"
                Svc-->>Sec: "Result of int -> 200 OK ApiResponse of int"
                Sec->>Sec: "Buffer response <= 5MB and compute X-Response-Signature"
                Sec-->>Client: "200 OK + X-Response-Signature header"
            end
        end
    end
```

---

## 3. Core Domain Modules, State Machines & API Surface

### Functional Module Breakdown

#### 1. Catalog Categories (`CategoriesController` / `CatalogService` / `CategoryCatalogCache`)

- **Domain Entities & Value Objects:** `ProductCategory` (`Finex.Domain/Entities/Catalog/ProductCategory.cs`), `CategoryAttributeSchema`, `CategoryAttributeDefinition` (`Finex.Domain/ValueObjects/Catalog/`), `AttributeDataType` (`String = 1`, `Number = 2`, `Boolean = 3`).
- **Business Rules & Invariants:**
  - Root categories (`ParentCategoryId == null`) must define `1` to `30` `CategoryAttributeDefinition` entries (`CategoryAttributeSchema.MaxAttributesPerCategory = 30`). Subcategories (`Level >= 2`) cannot define own attributes (`Catalog.SubCategorySchemaForbidden`).
  - Attribute keys must match `^[a-zA-Z][a-zA-Z0-9_]{1,49}$` so SQL JSON path expressions (`$.{key}`) never break. `AllowedValues` (max `50` items, max `100` chars each) are valid only when `DataType == AttributeDataType.String`.
  - Hierarchy depth is capped at `20` levels (`CatalogService.MaxTreeDepth`), with recursive SQL CTE guard `100`. Self-parenting and circular moves are blocked by both `CatalogService` and SQL check constraint `CK_ProductCategories_NoSelfParent`.
  - Moving a subcategory under a different root category is blocked (`Catalog.SchemaInheritanceConflict`) when any product exists in the moved subtree.
  - Updating a root schema runs `ValidateSchemaEvolutionAsync`: deleting populated attributes, changing populated attribute types, making an unpopulated attribute required, removing used `AllowedValues`, or adding new required attributes on populated subtrees returns `409 Conflict` (`Catalog.SchemaBreakingChange`) unless `UpdateCategoryDto.ForceBreakingChanges == true`.
  - Inactive categories reject updates and moves (`Catalog.InactiveCategoryLocked`).
- **Lifecycle Transitions (`IsActive`):**
  - `Active (true)` -> `Inactive (false)` (`DeactivateCategoryAsync`): blocked if active subcategories or assigned products exist.
  - `Inactive (false)` -> `Active (true)` (`ActivateCategoryAsync`): blocked if parent category is inactive.
  - Hard delete (`DeleteCategoryAsync`): permitted only when no subcategories and no assigned products exist.
- **Side Effects:** Every mutation calls `CategoryCatalogCache.RefreshProactivelyAsync` under `SemaphoreSlim(1, 1)` to rebuild `"catalog:categories:snapshot:v1"` (`FrozenDictionary` lookup tables + precomputed `EffectiveSchemaById` + `ActiveTree` / `AllTree`).

#### 2. Product Master Data (`ProductsController` / `ProductService` / `ProductSpecValidator`)

- **Domain Entities & Value Objects:** `Product` (`Finex.Domain/Entities/Products/Product.cs`), `PhysicalProperties` (`Finex.Domain/ValueObjects/Products/PhysicalProperties.cs`), `ProductStatus` (`Draft = 1`, `Active = 2`, `Discontinued = 3`, `Archived = 4`), `TrackingMode` (`BatchOnly = 1`, `BatchAndExpiry = 2`, `Serial = 3`), `PackagingType` (`1`–`9`), `StorageZoneType` (`1`–`6`).
- **Business Rules & Invariants:**
  - `PhysicalProperties` constructor and SQL check constraints enforce `NetWeightGrams > 0`, `GrossWeightGrams >= NetWeightGrams`, positive `LengthCm`/`WidthCm`/`HeightCm`, stored computed column `VolumeCm3 = ROUND(LengthCm * WidthCm * HeightCm, 2)`, `PackCapacity >= 1`, and `CartonsPerPallet >= 1`.
  - `UnitBarcode` and `CartonBarcode` must be distinct (`CK_Products_DistinctBarcodes`) and globally unique when non-null (`UX_Products_Sku`, `UX_Products_UnitBarcode`, `UX_Products_CartonBarcode`).
  - `ProductSpecValidator` validates `TechnicalSpecs` against the category's cached `EffectiveCategorySchemaDto`, rejecting unknown keys (`Product.UnknownTechnicalSpec`), coercing `JsonElement` values to `string`/`decimal`/`bool`, enforcing `AllowedValues`, and requiring all `IsRequired` keys when target status is `Active`.
  - `TrackingMode.BatchAndExpiry` requires `ShelfLifeDays > 0` when `Active` (`CK_Products_ValidShelfLife`).
  - `UpdateProductDto` requires an 8-byte non-zero Base64 `RowVersion` concurrency token (`UpdateProductDtoValidator`). `Archived` products are locked against edits (`Product.ArchivedLocked`).
- **Lifecycle Transitions (`ProductStatus`):**
  - `CreateProductAsync`: enters `Draft` (`ActivateImmediately = false`) or `Active` (`ActivateImmediately = true`).
  - `ActivateProductAsync`: `Draft` or `Discontinued` -> `Active` (re-validates required `TechnicalSpecs` and `ShelfLifeDays`; `Archived` -> `409 Conflict`).
  - `DiscontinueProductAsync`: `Active` -> `Discontinued` only (`409 Conflict` from `Draft` or `Archived`).
  - `ArchiveProductAsync`: any non-archived state -> `Archived` (via `ExecuteUpdateAsync` checked against `RowVersion`).
  - Computed capabilities: `CanReceiveFromProduction` (`Status == Active`), `CanDispatchFromWarehouse` (`Status is Active or Discontinued`).
- **Side Effects:** Increments `ProductService._catalogVersion` via `Interlocked.Increment`, evicts `catalog:products:id:{id}`, old/new `sku:{sku}`, and old/new `bc:{barcode}`, and caches `24h` `Idempotency-Key` responses (`catalog:products:idem:{actorScope}:{key}`).

#### 3. Production Shifts & SSCC Barcodes (`ProductionShiftsController` / `ProductionShiftService`)

- **Domain Entities:** `ShiftProductionReport`, `ProducedLine`, `ProducedLineSsccBarcode` (`Finex.Domain/Entities/Production/`, `Finex.Domain/Entities/Production/ProducedLineSsccBarcode.cs`), `ShiftReportStatus` (`PendingReview = 1`, `Approved = 2`, `Rejected = 3`).
- **Business Rules & Invariants:**
  - `ShiftProductionReportDtoValidator` enforces `ShiftEndedAt > ShiftStartedAt` and `1`–`1000` `ProducedLines`.
  - `ProducedLineDtoValidator` enforces `ExpiryDate >= ProductionDate`, `1`–`500` root containers per line, `Containers.Sum(c => c.UnitsQuantity) == line.Quantity` (when containers are present), and line-level SSCC uniqueness.
  - `ProducedContainerDtoValidator` and `ProducedChildContainerDtoValidator` allow only `Pallet` or `Carton` root containers, restrict `ChildContainers` (`<= 200`, type `Carton` only) to `Pallet` roots, and require `ChildContainers.Sum(c => c.UnitsQuantity) == parent.UnitsQuantity` (also enforced by SQL check `CK_ProducedLineSsccBarcodes_PalletIsRoot`).
  - `ProductionShiftService.IngestShiftReportAsync` blocks duplicate SSCCs across the entire report and relies on `UX_ProducedLineSsccBarcodes_ActiveSscc` (`[IsActive] = 1`) and `UX_ShiftProductionReports_ActiveShift` (`[Status] <> 3`) inside `ExecuteInTransactionAsync`.
- **Lifecycle Transitions (`ShiftReportStatus`):**
  - `IngestShiftReportAsync`: inserts `PendingReview` (`RevisionNumber = 1`, or `latestRejected.RevisionNumber + 1` while linking `latestRejected.SupersededByReportId`). Fails with `409 Conflict` if an `Approved` or `PendingReview` report exists for the same `(PlantCode, LineCode, ShiftCode, ProductionDate)`.
  - `ApproveShiftReportAsync`: `PendingReview` -> `Approved` (permanently locks the shift).
  - `RejectShiftReportAsync`: `PendingReview` -> `Rejected` and sets `IsActive = false` on all associated `ProducedLineSsccBarcode` rows, freeing the shift slot and SSCC barcodes for resubmission.
- **Side Effects:** `IngestShiftReportAsync`, `ApproveShiftReportAsync`, and `RejectShiftReportAsync` call `fusionCache.RemoveByTagAsync("production:reports")`. `POST /api/production-shifts/reports` is guarded by `ApiSecurityMiddleware`.

#### 4. Warehouse Topology, Bins & Stock Transfers (`WarehousesController` / `WarehouseService`)

- **Domain Entities:** `Warehouse`, `WarehouseZone`, `WarehouseAisle`, `WarehouseRack`, `StorageBin`, `BinStockItem`, `StockTransferOrder`, `StockTransferItem` (`Finex.Domain/Entities/Warehouses/`).
- **Business Rules & Invariants:**
  - `WarehouseType.PlantBuffer` (`1`) requires a unique `PlantCode` (`UX_Warehouses_PlantCode`); `WarehouseType.DistributionCenter` (`2`) forbids `PlantCode` (`CK_Warehouses_PlantBufferLinkage`). `OperatingEndTime` must differ from `OperatingStartTime`.
  - `CreateWarehouseAsync` inserts a `Warehouse` together with its default receiving topology (`Z0` `Default Receiving Dock` -> `A00` -> `R00` -> `L1-B01`, `BinRole.ReceivingDock`, `1200x800x400 cm`, `50,000,000 g`) in a single `SaveChangesAsync`.
  - `CreateRackAsync` requires `TotalDistanceFromDockMeters >= aisle.EntranceDistanceFromDockMeters`.
  - `BulkGenerateBinsAsync` enforces `EndLevel <= 50`, `BinsPerLevel <= 100` (`BulkGenerateBinsDtoValidator` caps `BinsPerLevel` at `50` and batch size at `500`), total bin `MaxWeightGrams <= rack.MaxLoadWeightGrams`, unique `(WarehouseRackId, LevelNumber, BinNumber)`, and deterministic location barcode `{WarehouseCode}-{ZoneCode}-{AisleCode}-{RackCode}-L{Level}-B{Bin:D2}` (`UX_StorageBins_LocationBarcode`).
  - `StorageBinConfiguration` enforces `OccupiedWeightGrams + ReservedWeightGrams <= MaxWeightGrams` and `OccupiedVolumeCm3 + ReservedVolumeCm3 <= LengthCm * WidthCm * HeightCm`.
  - `BinStockItemConfiguration` enforces `Quantity > 0`, `0 <= AllocatedQuantity <= Quantity`, `ExpiryDate >= ProductionDate`, and unique non-null `SsccBarcodeId`.
  - `StockTransferOrderConfiguration` enforces `SourceWarehouseId <> DestinationWarehouseId`, `ActualArrivalUtc >= DispatchedAtUtc`, and `StockTransferItemConfiguration` enforces `(ReceivedQuantity + DamagedOrMissingQuantity) <= DispatchedQuantity` (Phase 2 persistence model; no endpoints yet).
  - `GetBinByBarcodeAsync` pre-validates scanner input using SIMD `SearchValues<char>` (`AllowedLocationBarcodeChars`) before touching `IFusionCache` or SQL Server, and applies cache penetration protection (`ctx.Options.SetDuration(TimeSpan.Zero)`) so `404` misses are never cached.
- **Lifecycle States:** `WarehouseStatus` (`Active = 1`, `Maintenance = 2`, `Closed = 3`), `BinStatus` (`Available = 1`, `Full = 2`, `Blocked = 3`, `Quarantine = 4`), `StockTransferStatus` (`Draft = 1`, `Allocated = 2`, `InTransit = 3`, `PartiallyReceived = 4`, `Completed = 5`, `Cancelled = 6`).
- **Side Effects:** Mutations invalidate `"warehouses:list"` via `RemoveByTagAsync` and remove affected `WarehouseById`, `AislesByZone`, `RacksByAisle`, and `BinsByRack` keys. `POST` creation endpoints cache `24h` `Idempotency-Key` entries keyed by actor SHA-256 hash and canonical payload fingerprint.

### Complete API Endpoint Inventory

| Module                 | Method   | Route                                                          | Handler / Command-Query                                                                              | Status Codes                             | Core Behavior & Side Effects                                                                                                                                                               |
| :--------------------- | :------- | :------------------------------------------------------------- | :--------------------------------------------------------------------------------------------------- | :--------------------------------------- | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Catalog Categories** | `GET`    | `/api/catalog/categories`                                      | `CategoriesController.GetAll` -> `ICatalogService.GetCategoriesAsync`                                | `200`                                    | Reads flat category list from `CategoryCatalogCache` snapshot; supports `includeInactive`, `parentCategoryId`, `level`, `search`.                                                          |
| **Catalog Categories** | `GET`    | `/api/catalog/categories/tree`                                 | `CategoriesController.GetTree` -> `ICatalogService.GetCategoryTreeAsync`                             | `200`                                    | Returns `ActiveTree` or `AllTree` directly from `CategoryCatalogSnapshot`.                                                                                                                 |
| **Catalog Categories** | `GET`    | `/api/catalog/categories/{id:int}`                             | `CategoriesController.GetById` -> `ICatalogService.GetCategoryByIdAsync`                             | `200`, `404`                             | Queries `ProductCategories` via `CategoryQueryMapper.ProjectToDetailsDto`; hydrates `OwnAttributes` and `EffectiveSchema` from cache.                                                      |
| **Catalog Categories** | `GET`    | `/api/catalog/categories/by-code/{code}`                       | `CategoriesController.GetByCode` -> `ICatalogService.GetCategoryByCodeAsync`                         | `200`, `400`, `404`                      | Resolves `code` via `CategoryCatalogSnapshot.IdByCode` (`OrdinalIgnoreCase`) and delegates to `GetCategoryByIdAsync`.                                                                      |
| **Catalog Categories** | `GET`    | `/api/catalog/categories/{id:int}/effective-schema`            | `CategoriesController.GetEffectiveSchema` -> `ICatalogService.GetEffectiveSchemaAsync`               | `200`, `400`, `404`                      | Returns inherited `EffectiveCategorySchemaDto` from `CategoryCatalogSnapshot.EffectiveSchemaById`.                                                                                         |
| **Catalog Categories** | `POST`   | `/api/catalog/categories`                                      | `CategoriesController.Create` -> `ICatalogService.CreateCategoryAsync`                               | `201`, `400`, `404`, `409`, `422`        | Validates root schema vs subcategory rules, checks depth `<= 20`, persists `ProductCategory`, refreshes `CategoryCatalogCache`.                                                            |
| **Catalog Categories** | `PUT`    | `/api/catalog/categories/{id:int}`                             | `CategoriesController.Update` -> `ICatalogService.UpdateCategoryAsync`                               | `200`, `400`, `404`, `409`, `422`        | Updates active category; runs SQL JSON breaking-change analysis on root schemas unless `ForceBreakingChanges = true`; refreshes cache.                                                     |
| **Catalog Categories** | `PATCH`  | `/api/catalog/categories/{id:int}/move`                        | `CategoriesController.Move` -> `ICatalogService.MoveCategoryAsync`                                   | `200`, `400`, `404`, `409`, `422`        | Runs CTE ancestor/subtree checks inside `ExecuteInTransactionAsync`, blocks cross-root moves if products exist, updates descendant levels, refreshes cache.                                |
| **Catalog Categories** | `PATCH`  | `/api/catalog/categories/{id:int}/status`                      | `CategoriesController.SetStatus` -> `ActivateCategoryAsync` / `DeactivateCategoryAsync`              | `200`, `404`, `409`                      | Toggles `IsActive` based on `SetCategoryStatusDto.IsActive`; refreshes `CategoryCatalogCache`.                                                                                             |
| **Catalog Categories** | `PATCH`  | `/api/catalog/categories/{id:int}/activate`                    | `CategoriesController.Activate` -> `ICatalogService.ActivateCategoryAsync`                           | `200`, `404`, `409`                      | Activates category if parent is active; refreshes `CategoryCatalogCache`.                                                                                                                  |
| **Catalog Categories** | `PATCH`  | `/api/catalog/categories/{id:int}/deactivate`                  | `CategoriesController.Deactivate` -> `ICatalogService.DeactivateCategoryAsync`                       | `200`, `404`, `409`                      | Deactivates category if no active subcategories or assigned products exist; refreshes `CategoryCatalogCache`.                                                                              |
| **Catalog Categories** | `DELETE` | `/api/catalog/categories/{id:int}`                             | `CategoriesController.Delete` -> `ICatalogService.DeleteCategoryAsync`                               | `200`, `404`, `409`                      | Hard-deletes category if no children or assigned products exist; refreshes `CategoryCatalogCache`.                                                                                         |
| **Products**           | `GET`    | `/api/catalog/products`                                        | `ProductsController.GetAll` -> `IProductService.GetProductsAsync`                                    | `200`, `400`                             | Filtered/paginated product summaries (`25s` versioned `FusionCache`), hydrated in memory from `CategoryCatalogCache`.                                                                      |
| **Products**           | `GET`    | `/api/catalog/products/{id:int:min(1)}`                        | `ProductsController.GetById` -> `IProductService.GetProductByIdAsync`                                | `200`, `400`, `404`                      | Cached lookup (`10m` TTL, `1h` fail-safe, `850ms` soft timeout); skips caching on `null`.                                                                                                  |
| **Products**           | `GET`    | `/api/catalog/products/by-sku/{sku}`                           | `ProductsController.GetBySku` -> `IProductService.GetProductBySkuAsync`                              | `200`, `400`, `404`                      | Normalizes SKU uppercase; cached lookup (`10m` TTL, `1h` fail-safe).                                                                                                                       |
| **Products**           | `GET`    | `/api/catalog/products/by-barcode/{barcode}`                   | `ProductsController.GetByBarcode` -> `IProductService.GetProductByBarcodeAsync`                      | `200`, `400`, `404`                      | Queries `UnitBarcode` or `CartonBarcode`; cached lookup (`10m` TTL, `1h` fail-safe).                                                                                                       |
| **Products**           | `POST`   | `/api/catalog/products`                                        | `ProductsController.Create` -> `IProductService.CreateProductAsync`                                  | `201`, `400`, `404`, `409`               | Supports `Idempotency-Key` (`24h` SHA-256 fingerprint); validates `TechnicalSpecs` against root schema; increments `_catalogVersion` and evicts entity keys.                               |
| **Products**           | `PUT`    | `/api/catalog/products/{id:int:min(1)}`                        | `ProductsController.Update` -> `IProductService.UpdateProductAsync`                                  | `200`, `400`, `404`, `409`               | Enforces Base64 `RowVersion` concurrency and non-archived status; re-validates specs; increments `_catalogVersion` and evicts old/new keys.                                                |
| **Products**           | `PATCH`  | `/api/catalog/products/{id:int:min(1)}/activate`               | `ProductsController.Activate` -> `IProductService.ActivateProductAsync`                              | `200`, `400`, `404`, `409`               | Enforces required `TechnicalSpecs` and `ShelfLifeDays` before transitioning to `Active`; bumps `_catalogVersion` and evicts keys.                                                          |
| **Products**           | `PATCH`  | `/api/catalog/products/{id:int:min(1)}/discontinue`            | `ProductsController.Discontinue` -> `IProductService.DiscontinueProductAsync`                        | `200`, `400`, `404`, `409`               | Atomic `ExecuteUpdateAsync` (`RowVersion` checked) from `Active` to `Discontinued`; bumps `_catalogVersion` and evicts keys.                                                               |
| **Products**           | `PATCH`  | `/api/catalog/products/{id:int:min(1)}/archive`                | `ProductsController.Archive` -> `IProductService.ArchiveProductAsync`                                | `200`, `400`, `404`, `409`               | Atomic `ExecuteUpdateAsync` (`RowVersion` checked) to `Archived`; bumps `_catalogVersion` and evicts keys.                                                                                 |
| **Production Shifts**  | `POST`   | `/api/production-shifts/reports`                               | `ProductionShiftsController.SubmitShiftReport` -> `IProductionShiftService.IngestShiftReportAsync`   | `200`, `400`, `401`, `408`, `409`, `413` | `[RequireHmacSignature]`: HMAC + `120s` nonce check + `X-Response-Signature`; persists report & SSCC tree; invalidates `production:reports` tag.                                           |
| **Production Shifts**  | `POST`   | `/api/production-shifts/reports/{reportId:int}/reject`         | `ProductionShiftsController.RejectShiftReport` -> `IProductionShiftService.RejectShiftReportAsync`   | `200`, `400`, `404`, `409`               | Rejects `PendingReview` report, sets `IsActive = false` on all SSCC barcodes, invalidates `production:reports` tag.                                                                        |
| **Production Shifts**  | `POST`   | `/api/production-shifts/reports/{reportId:int}/approve`        | `ProductionShiftsController.ApproveShiftReport` -> `IProductionShiftService.ApproveShiftReportAsync` | `200`, `400`, `404`, `409`               | Approves and locks `PendingReview` report; invalidates `production:reports` tag.                                                                                                           |
| **Production Shifts**  | `GET`    | `/api/production-shifts/reports`                               | `ProductionShiftsController.GetShiftReports` -> `IProductionShiftService.GetShiftReportsAsync`       | `200`, `400`                             | Paginated summary list (`5m` TTL, `30m` fail-safe, tag `production:reports`); `[ResponseCache(NoStore = true)]`.                                                                           |
| **Production Shifts**  | `GET`    | `/api/production-shifts/reports/{reportId:int:min(1)}`         | `ProductionShiftsController.GetShiftReportById` -> `IProductionShiftService.GetShiftReportByIdAsync` | `200`, `400`, `404`                      | Full report with nested pallet/carton SSCC tree (`5m` TTL, `30m` fail-safe, tag `production:reports`); skips caching on `404`.                                                             |
| **Warehouses**         | `GET`    | `/api/warehouses`                                              | `WarehousesController.GetAll` -> `IWarehouseService.GetWarehousesAsync`                              | `200`, `400`                             | Paginated warehouse summaries with zone/bin/weight rollups (`3m` TTL, `15m` fail-safe, tag `warehouses:list`).                                                                             |
| **Warehouses**         | `GET`    | `/api/warehouses/{id:int:min(1)}`                              | `WarehousesController.GetById` -> `IWarehouseService.GetWarehouseByIdAsync`                          | `200`, `400`, `404`                      | Returns warehouse details and ordered zone summaries (`5m` TTL, `30m` fail-safe).                                                                                                          |
| **Warehouses**         | `POST`   | `/api/warehouses`                                              | `WarehousesController.Create` -> `IWarehouseService.CreateWarehouseAsync`                            | `201`, `400`, `409`                      | Supports `Idempotency-Key` (`24h`); creates warehouse + default `Z0`/`A00`/`R00`/`L1-B01` dock bin; invalidates `warehouses:list`.                                                         |
| **Warehouses**         | `PUT`    | `/api/warehouses/{id:int:min(1)}`                              | `WarehousesController.Update` -> `IWarehouseService.UpdateWarehouseAsync`                            | `200`, `400`, `404`, `409`               | Updates warehouse with `RowVersion` check; invalidates `warehouses:list` and `warehouses:id:{id}`.                                                                                         |
| **Warehouses**         | `POST`   | `/api/warehouses/{warehouseId:int:min(1)}/zones`               | `WarehousesController.CreateZone` -> `IWarehouseService.CreateZoneAsync`                             | `201`, `400`, `404`, `409`               | Supports `Idempotency-Key` (`24h`); inserts zone; invalidates `warehouses:list` and `warehouses:id:{warehouseId}`.                                                                         |
| **Warehouses**         | `GET`    | `/api/warehouses/zones/{zoneId:int:min(1)}/aisles`             | `WarehousesController.GetAislesByZone` -> `IWarehouseService.GetAislesByZoneAsync`                   | `200`, `400`, `404`                      | Returns aisles in zone with rack counts (`5m` TTL, `30m` fail-safe).                                                                                                                       |
| **Warehouses**         | `POST`   | `/api/warehouses/zones/{zoneId:int:min(1)}/aisles`             | `WarehousesController.CreateAisle` -> `IWarehouseService.CreateAisleAsync`                           | `201`, `400`, `404`, `409`               | Supports `Idempotency-Key` (`24h`); inserts aisle; invalidates `aisles` and warehouse caches.                                                                                              |
| **Warehouses**         | `GET`    | `/api/warehouses/aisles/{aisleId:int:min(1)}/racks`            | `WarehousesController.GetRacksByAisle` -> `IWarehouseService.GetRacksByAisleAsync`                   | `200`, `400`, `404`                      | Returns racks in aisle with bin counts (`5m` TTL, `30m` fail-safe).                                                                                                                        |
| **Warehouses**         | `POST`   | `/api/warehouses/aisles/{aisleId:int:min(1)}/racks`            | `WarehousesController.CreateRack` -> `IWarehouseService.CreateRackAsync`                             | `201`, `400`, `404`, `409`               | Supports `Idempotency-Key` (`24h`); validates dock distance >= aisle distance; invalidates `racks` and `aisles` caches.                                                                    |
| **Warehouses**         | `GET`    | `/api/warehouses/racks/{rackId:int:min(1)}/bins`               | `WarehousesController.GetBinsByRack` -> `IWarehouseService.GetBinsByRackAsync`                       | `200`, `400`, `404`                      | Returns storage bins ordered by `LevelNumber`, `BinNumber` (`3m` TTL, `15m` fail-safe).                                                                                                    |
| **Warehouses**         | `POST`   | `/api/warehouses/racks/{rackId:int:min(1)}/bins/bulk-generate` | `WarehousesController.BulkGenerateBins` -> `IWarehouseService.BulkGenerateBinsAsync`                 | `201`, `400`, `404`, `409`               | Supports `Idempotency-Key` (`24h`); validates rack max load and batch `<= 500`; inserts bins; evicts `bins`, `racks`, and `warehouses:list`.                                               |
| **Warehouses**         | `GET`    | `/api/warehouses/bins/by-barcode/{locationBarcode}`            | `WarehousesController.GetBinByBarcode` -> `IWarehouseService.GetBinByBarcodeAsync`                   | `200`, `400`, `404`                      | Scanner lookup: SIMD `SearchValues<char>` pre-validation + two flat SQL seeks (bin + FEFO stock items), cached `2m` (`10m` fail-safe, `50ms` soft timeout); `404` misses are never cached. |

---

## 4. Technology Stack & Architectural Rationale

| Category             | Technology                                            | Exact Version                                  | Technical Role & Architectural Rationale                                                                                                                                                               |
| :------------------- | :---------------------------------------------------- | :--------------------------------------------- | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Runtime**          | .NET / ASP.NET Core                                   | `net10.0` (no `global.json`)                   | Target framework across all 5 `.csproj` files (`Finex.API`, `Finex.Application`, `Finex.Infrastructure`, `Finex.Domain`, `HmacSignatureHelper`).                                                       |
| **Database & ORM**   | EF Core / SQL Server                                  | `10.0.15` (`Microsoft.Data.SqlClient` `7.1.2`) | Code-first persistence (`FinexDbContext`) with SQL Server `json` columns, stored computed `VolumeCm3`, recursive CTEs, `OPENJSON`/`JSON_VALUE`, and `EnableRetryOnFailure(3, 5s)`.                     |
| **Caching & Nonces** | `ZiggyCreatures.FusionCache`                          | `2.9.0`                                        | In-process L1 `IFusionCache` providing stampede locks, fail-safe (`10m`–`7d`), eager refresh (`0.8f`), tag invalidation, `24h` idempotency storage, and `120s` HMAC nonce storage (no Redis L2 wired). |
| **Object Mapping**   | `Riok.Mapperly`                                       | `4.3.1`                                        | Compile-time source-generated `static partial` mappers and `IQueryable` projections across Catalog, Production, Product, and Warehouse layers (ADR-0003).                                              |
| **Validation**       | `FluentValidation.DependencyInjectionExtensions`      | `12.2.0`                                       | Assembly-scanned `AbstractValidator<T>` classes executed globally via `FluentValidationActionFilter` before controller action invocation.                                                              |
| **Security Headers** | `NetEscapades.AspNetCore.SecurityHeaders`             | `1.3.1`                                        | Configures default API security headers, `Cross-Origin-Resource-Policy: same-site`, 2-year HSTS (non-Development), and Development CSP for `/scalar` and `/openapi`.                                   |
| **API Docs**         | `Microsoft.AspNetCore.OpenApi` / `Scalar.AspNetCore`  | `10.0.12` / `2.21.0`                           | Generates OpenAPI schema and serves interactive Scalar UI in Development (`/scalar`).                                                                                                                  |
| **Logging**          | `Serilog.AspNetCore` + `Seq` sink                     | `10.0.0` (`Seq` `9.1.0`, `Console` `6.1.1`)    | Structured request/application logging enriched with Span (`3.1.0`), Thread (`4.0.0`), and Environment (`3.0.1`), streamed to Datalust Seq (`datalust/seq:2024.3`).                                    |
| **Observability**    | `OpenTelemetry.*`                                     | `1.21.0`                                       | `Hosting`, `AspNetCore`, `Http`, `Runtime`, `SqlClient` instrumentation and HTTP Protobuf OTLP trace export to Seq (`/ingest/otlp/v1/traces`); `FinexDiagnostics` custom counters.                     |
| **Frontend Core**    | React / Vite / TypeScript                             | `19.3.1` / `8.3.6` / `~6.0.3`                  | Frontend SPA scaffold in `frontend/` (`@vitejs/plugin-react` `6.1.2`, `axios` `1.21.1`).                                                                                                               |
| **Frontend UI**      | Tailwind CSS / shadcn / Base UI                       | `4.3.5` / `4.23.0` / `1.9.0`                   | Styling and component primitives (`lucide-react` `1.73.0`, `class-variance-authority` `0.7.1`, `tw-animate-css` `1.4.0`).                                                                              |
| **Test Tooling**     | `xunit` / `FluentAssertions` / `Testcontainers.MsSql` | `2.9.3` / `8.11.0` / `4.17.0`                  | Unit and integration test stack under `backend/Finex/tests/` (`Finex.UnitTests`, `Finex.IntegrationTests`).                                                                                            |

---

## 5. Performance & Load Testing (`k6`)

All Phase 1 benchmarks below are backed by recorded `k6` execution results totaling **`5,084,874` HTTP requests**: the 15-minute **Warehouse Topology & Bins** production soak & concurrency audit (`4,405,699` requests) plus all five `ProductsController` scripts under `backend/Finex/` (`679,175` HTTP requests, executed locally against SQL Server and in-process `FusionCache`). Every recorded run achieved **`100.00%` check pass rate**, zero unexpected server errors (`5xx`) or deadlocks, and passed all configured `k6` SLA thresholds.

| Test Scenario (`Script`)                                                       | Workload (VUs / Arrival Rate & Duration)                                                                                                                                                                                                      | Total Requests                             | Throughput (RPS)                       | Latency (p50 / p95 / p99)                                                                                                                                                                                                                   | Error Rate & Checks                                                                              |
| :----------------------------------------------------------------------------- | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :----------------------------------------- | :------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | :----------------------------------------------------------------------------------------------- |
| **Warehouse Topology & Bins Soak & Concurrency Audit**                         | `15m 00s` sustained mixed traffic (topology reads, scanner lookups, `RowVersion` updates, and `Idempotency-Key` race checks)                                                                                                                  | `4,405,699`                                | `4,892.8 req/s`                        | `3.52 ms` / `—` / `—`                                                                                                                                                                                                                       | `0.0000%` (`5xx` & deadlocks); `100%` cache/race accuracy                                        |
| **Product Create Burst** (`backend/Finex/loadtest.js`)                         | `50` constant VUs for `15s` (`POST https://localhost:7046/api/catalog/products`, `5s` timeout)                                                                                                                                                | `8,195`                                    | `544.56 req/s`                         | `54.85 ms` / `118.4 ms` / `—` _(avg `88.88 ms`, p90 `94.82 ms`, max `4.75 s`)_                                                                                                                                                              | `0.00%` (`0 / 8,195`); `100.00%` checks (`8,195 / 8,195`)                                        |
| **Product Get-By-ID Cache Saturation** (`backend/Finex/get-by-id-loadtest.js`) | Setup seeds `50` products; `150` constant VUs for `20s` (`20.4s` total, `GET https://localhost:7046/api/catalog/products/{id}`, `5s` timeout)                                                                                                 | `189,016` _(`188,966` reads + `50` setup)_ | `9,286.84 req/s` _(`9,284.39 iter/s`)_ | `12.63 ms` / `27.5 ms` / `—` _(avg `15.01 ms`, p90 `21 ms`, max `360.2 ms`)_                                                                                                                                                                | `0.00%` (`0 / 189,016`); `100.00%` checks (`188,966 / 188,966`)                                  |
| **Mixed List & Create 30s** (`backend/Finex/get-list-30s-loadtest.js`)         | `20` constant VUs for `30s` against `http://localhost:5169`\* (`CATEGORY_ID=6`, `20%` `POST`, `80%` `GET ?page=1..10&pageSize=20`, `sleep(0.1)`)                                                                                              | `10,480` HTTP reqs _(`5,240` iters)_\*     | `349.25 req/s` _(`174.63 iter/s`)_\*   | `GET`: `2.62 ms` / `12.51 ms` / `18.11 ms`<br>`POST`: `11.58 ms` / `22.9 ms` / `36.55 ms`<br>Overall: `6.14 ms` / `17.12 ms` / `—` _(avg `6.5 ms`, max `169.85 ms`)_                                                                        | `0.00%` (`0 / 10,480`); `100.00%` checks (`5,240 / 5,240`); all SLA thresholds ✓                 |
| **Sustained Mixed Read/Write 3m** (`backend/Finex/mixed-3m-loadtest.js`)       | Setup seeds `50` products; `200` constant VUs for `3m` (`3m00.5s` total, `https://localhost:7046`, `70%` `GET /{id}`, `20%` `GET` list, `10%` `POST`, `10s` timeout)                                                                          | `317,436` _(`317,386` ops + `50` setup)_   | `1,758.45 req/s` _(`1,758.17 iter/s`)_ | `81.55 ms` / `295.57 ms` / `—` _(avg `109.54 ms`, p90 `203.01 ms`, max `1.9 s`)_                                                                                                                                                            | `0.00%` (`0 / 317,436`); `100.00%` checks (`317,386 / 317,386`)                                  |
| **5-Minute Ramping Burn Test** (`backend/Finex/burn-5m-test.js`)               | Ramping VUs `20 -> 100` (`30s`), hold `100` (`4m`), ramp to `0` (`30s`) against `http://localhost:5169`\* (`CATEGORY_ID=6`, `60%` `GET` list, `20%` valid `POST`, `10%` `GET /{id}`, `10%` invalid `POST` `categoryId=999999`, `sleep(0.01)`) | `154,048` HTTP reqs _(`77,024` iters)_\*   | `513.49 req/s` _(`256.75 iter/s`)_\*   | `GET list`: `104.03 ms` / `702.37 ms` / `1.07 s`<br>`GET by ID`: `64.27 ms` / `223.24 ms` / `378.16 ms`<br>`POST create`: `68.9 ms` / `273.76 ms` / `463.16 ms`<br>Overall: `73.75 ms` / `591.7 ms` / `—` _(avg `171.35 ms`, max `3.41 s`)_ | `4.96%` HTTP (`7,653 / 154,048`)\*\*; `100.00%` checks (`77,024 / 77,024`); all SLA thresholds ✓ |

**Benchmark Notes & Workload Analysis:**

- \*`get-list-30s-loadtest.js` and `burn-5m-test.js` default `BASE_URL` to `http://localhost:5169`, so `app.UseHttpsRedirection()` redirects each iteration (`307`) to `https://localhost:7046`, doubling `http_reqs` relative to completed `iterations`. Pass `-e BASE_URL=https://localhost:7046` to measure single-hop HTTPS traffic directly.
- \*\*In `burn-5m-test.js`, all `7,653` HTTP non-2xx responses correspond to the intentional `10%` invalid `categoryId=999999` probe (`bucket === 9`, ~`9.94%` of `77,024` iterations), validating `404` `ProblemDetails` allocation and logging under load while keeping `checks_failed = 0.00%` and `http_req_failed` (`4.96%` of total HTTP requests) under the configured `< 5%` threshold.
- **L1 Cache & Invalidation Behavior:** `get-by-id-loadtest.js` sustained `9,286.84 req/s` (`p50 = 12.63 ms`, `p95 = 27.5 ms`, `191 MB` received) over `50` cached IDs, while `mixed-3m-loadtest.js` (`1,758.45 req/s`, `754 MB` received) and `burn-5m-test.js` (`77,024` iterations, `656 MB` received) sustained concurrent `POST` writes forcing continuous `Interlocked.Increment(ref _catalogVersion)` list-cache invalidation and `ProductSpecValidator` JSON schema validation with zero failed assertions.
- **Configured SLA Threshold Outcomes:**
  - `get-list-30s-loadtest.js`: `GET` `p95 < 500ms` (`12.51ms`) & `p99 < 1000ms` (`18.11ms`) ✓ · `POST` `p95 < 1000ms` (`22.9ms`) & `p99 < 2000ms` (`36.55ms`) ✓ · `http_req_failed < 1%` (`0.00%`) ✓.
  - `burn-5m-test.js`: `GET list` `p95 < 800ms` (`702.37ms`) & `p99 < 1500ms` (`1.07s`) ✓ · `GET by ID` `p95 < 800ms` (`223.24ms`) & `p99 < 1500ms` (`378.16ms`) ✓ · `POST create` `p95 < 1500ms` (`273.76ms`) & `p99 < 3000ms` (`463.16ms`) ✓ · `http_req_failed < 5%` (`4.96%`) ✓.
- **Network Transfer Summary (`ProductsController` runs):** `loadtest.js` (`8.8 MB` rx / `3.5 MB` tx), `get-by-id-loadtest.js` (`191 MB` rx / `10 MB` tx), `get-list-30s-loadtest.js` (`38 MB` rx / `2.2 MB` tx), `mixed-3m-loadtest.js` (`754 MB` rx / `30 MB` tx), and `burn-5m-test.js` (`656 MB` rx / `42 MB` tx). _(Columns marked `—` indicate percentiles not emitted by `k6` when no corresponding threshold is configured.)_

---

## 6. Security, Resilience & Data Integrity

### Input Validation & Error Mapping

- **Request Validation (`Finex.API/Filters/FluentValidationActionFilter.cs`):** Globally registered MVC `IAsyncActionFilter` resolves `IValidator<T>` for every non-null action argument and returns `400 Bad Request` `ValidationProblemDetails` via `ProblemDetailsFactory` before controller execution.
- **Global Exception Handling (`Finex.API/Middlewares/GlobalExceptionHandler.cs`):** Implements `IExceptionHandler`. Aborted requests (`OperationCanceledException` with `RequestAborted.IsCancellationRequested`) return status `499`; `BadHttpRequestException` maps to its `4xx` status; `TimeoutException` maps to `504 Gateway Timeout`; unhandled exceptions increment `FinexDiagnostics.UnhandledExceptionsCounter` and return `500 Internal Server Error` `ProblemDetails`.
- **RFC 7807 Enrichment (`Finex.API/Observability/Extensions/ProblemDetailsExtensions.cs`):** Adds `traceId` (`Activity.TraceId` or `HttpContext.TraceIdentifier`) and `Instance` (`{Method} {Path}`), and strips `exception` and `stackTrace` extensions outside Development.
- **Business Result Mapping (`Finex.API/Extensions/ResultExtensions.cs`):** Maps `Result` / `Result<T>` failures (`ErrorType`: `400`, `401`, `403`, `404`, `409`, `422`) to `ProblemDetails` using `Error.Code` as `title` and `Error.Description` as `detail`.

### Caching & Invalidation Strategy

- **Single-Node L1 `FusionCache` (`Finex.API/Program.cs`):** Registered via `builder.Services.AddFusionCache();` with no Redis `IDistributedCache` or backplane.
- **SIMD Pre-Validation & Cache Penetration Protection:** `WarehouseService.GetBinByBarcodeAsync` pre-validates scanner input with SIMD `SearchValues<char>` (`AllowedLocationBarcodeChars`) before touching `IFusionCache` or SQL Server, and `ProductService`, `ProductionShiftService`, and `WarehouseService` set `ctx.Options.SetDuration(TimeSpan.Zero)` on `null` results so `404` misses are never cached.
- **Snapshot & Key TTLs:** `CategoryCatalogCache` (`24h` duration, `0.8f` eager refresh, `7d` fail-safe, `500ms`/`5s` factory timeouts); `ProductService` details (`10m` / `1h` fail-safe / `850ms`–`5s` timeouts) and lists (`25s` duration, no fail-safe); `ProductionShiftService` (`5m` / `30m` fail-safe / `250ms`–`5s` timeouts); `WarehouseService` (`2m`–`5m` / `10m`–`30m` fail-safe / `50ms`–`150ms` soft timeouts).
- **Write-Path Invalidation:** `CatalogService` proactively reloads `CategoryCatalogCache` under `SemaphoreSlim(1, 1)`; `ProductService` bumps `_catalogVersion` and calls `RemoveAsync` on affected ID/SKU/barcode keys; `ProductionShiftService` calls `RemoveByTagAsync("production:reports")`; `WarehouseService` calls `RemoveByTagAsync("warehouses:list")` and targeted `RemoveAsync` on parent zone/aisle/rack/warehouse keys.

### Data Integrity, Concurrency & Idempotency

- **Optimistic Concurrency:** `Product`, `Warehouse`, `StorageBin`, and `StockTransferOrder` configure SQL Server `rowversion` tokens (`IsRowVersion()`). `ProductService` and `WarehouseService` bind incoming Base64 `RowVersion` strings to `OriginalValue` (or filter `ExecuteUpdateAsync` by `RowVersion`) and return `409 Conflict` on `DbUpdateConcurrencyException`.
- **Database Transactions & Transient Retries (`Finex.Infrastructure/Persistence/FinexDbContext.cs` & `DependencyInjection.cs`):** `UseSqlServer` enables `EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null)`. `ExecuteInTransactionAsync` wraps `Database.CreateExecutionStrategy().ExecuteAsync` with `ChangeTracker.Clear()` before each attempt.
- **SQL Constraint Translation (`Finex.Infrastructure/Persistence/SqlServerDbExceptionClassifier.cs`):** Classifies SQL Server error numbers `2601`/`2627` (`UX_Products_Sku`, `UX_Products_UnitBarcode`, `UX_Products_CartonBarcode`, `UX_Warehouses_Code`, `UX_Warehouses_PlantCode`) and `547` (FK violations).
- **Database Check Constraints & Filtered Unique Indexes:** Enforced across `ProductCategories`, `Products`, `ShiftProductionReports` (`UX_ShiftProductionReports_ActiveShift` where `[Status] <> 3`), `ProducedLineSsccBarcodes` (`UX_ProducedLineSsccBarcodes_ActiveSscc` where `[IsActive] = 1`), `Warehouses`, `WarehouseZones`, `WarehouseAisles`, `WarehouseRacks`, `StorageBins`, `BinStockItems`, `StockTransferOrders`, and `StockTransferItems`.
- **HMAC-SHA256 Signing & Replay Protection (`ApiSecurityMiddleware`, `HmacSignatureUtility`, `FusionCacheReplayProtectionStore`):** Enforces `POST`-only, single headers (`X-Timestamp`, `X-Signature`, `X-Idempotency-Key` in GUID `"D"` format), clock skew (`60s` in `appsettings.json`), bounded request/response buffers, constant-time dual-key verification (`CurrentSecret` / `PreviousSecret` >= 32 chars validated at startup by `ApiSecurityOptionsValidator`), `120s` in-memory nonce consumption (`hmac_nonce:{key}`), and `X-Response-Signature` signing.
- **Application Payload Idempotency:** `ProductsController.Create` and five `WarehousesController` `POST` actions accept `Idempotency-Key` (`<= 128` chars), compute actor-scoped SHA-256 request fingerprints, replay cached responses for `24h`, and reject payload mismatches with `409 Conflict`.

### Authentication, Authorization, Rate Limiting & Observability

- **Authentication & Authorization:** `app.UseAuthorization()` is wired in `Program.cs`, but no authentication scheme (`AddAuthentication`), authorization policy, or `[Authorize]` attribute is currently active (`ProductionShiftsController.cs` line 182 retains a pending JWT RBAC `TODO`).
- **Rate Limiting & CORS:** Neither `AddRateLimiter`/`UseRateLimiter` nor `AddCors`/`UseCors` is registered in `Program.cs`. `SecurityHeadersExtensions` defaults to `allowCrossSiteFrontend: false` (`Cross-Origin-Resource-Policy: same-site`).
- **Observability & Health Checks:** `Serilog` logs to Console and Seq (`Seq:ServerUrl`, default `http://127.0.0.1:5341`). `OpenTelemetry` exports traces (`Finex.WMS.API`, `Finex.WMS.API.BackgroundWorkers`, ASP.NET Core, `HttpClient`, `SqlClient`) to `{Seq:ServerUrl}/ingest/otlp/v1/traces` and exposes `FinexDiagnostics` counters (`finex.security.violations`, `finex.security.verified_requests`, `finex.exceptions.unhandled`). No ASP.NET Core `/health` endpoint is mapped in `Program.cs` (although `ObservabilityExtensions` and `RequestLoggingExtensions` filter `/health` paths).

---

## 7. Solution Structure

```text
Project/
├── docs/
│   └── adr/
│       ├── 0001-clean-architecture-and-net10.md           # Layer boundaries, DI, and EF Core strategy
│       ├── 0002-hybrid-caching-with-fusioncache.md        # L1 FusionCache profiles, keys, and trade-offs
│       ├── 0003-source-generated-mapping-with-mapperly.md # Mapperly configuration and projection fallback
│       └── 0004-idempotency-and-api-security-pipeline.md  # Middleware order, HMAC, and idempotency
├── backend/
│   ├── Finex/
│   │   ├── Finex.slnx                                     # .NET 10 solution manifest
│   │   ├── docker-compose.yml                             # Datalust Seq 2024.3 container definition
│   │   ├── .env                                           # Docker Compose Seq credentials and bind port
│   │   ├── loadtest.js                                    # k6 15s product POST burst test
│   │   ├── get-by-id-loadtest.js                          # k6 20s product GET-by-ID cache test
│   │   ├── get-list-30s-loadtest.js                       # k6 30s mixed product GET/POST test
│   │   ├── mixed-3m-loadtest.js                           # k6 3m 200-VU mixed product workload
│   │   ├── burn-5m-test.js                                # k6 5m ramping mixed + invalid payload burn test
│   │   ├── product-payload.json                           # Sample product payload for ad-hoc benchmarks
│   │   ├── Finex.API/                                     # ASP.NET Core Web API host
│   │   │   ├── Program.cs                                 # Host bootstrap, DI composition, HTTP middleware pipeline
│   │   │   ├── appsettings.json                           # Base configuration (ConnectionStrings, ApiSecurity, Seq, Serilog)
│   │   │   ├── Contracts/                                 # API response envelope and shift/catalog request contracts
│   │   │   ├── Controllers/                               # Categories, Products, ProductionShifts, Warehouses
│   │   │   ├── Extensions/                                # Result-to-ActionResult ProblemDetails mapping
│   │   │   ├── Filters/                                   # Global FluentValidationActionFilter
│   │   │   ├── Middlewares/                               # ApiSecurityMiddleware (HMAC), GlobalExceptionHandler
│   │   │   ├── Observability/                             # OpenTelemetry, Serilog request logging, ProblemDetails, metrics
│   │   │   ├── Properties/launchSettings.json             # Local HTTP (5169) and HTTPS (7046) launch profiles
│   │   │   └── Security/                                  # SecurityHeadersExtensions and RequireHmacSignatureAttribute
│   │   ├── Finex.Application/                             # Application services, DTOs, mappers, validators
│   │   │   ├── DependencyInjection.cs                     # Scoped services, CategoryCatalogCache singleton, validators
│   │   │   ├── Common/                                    # PagedData, FinexTelemetry, Result, Error
│   │   │   ├── DTOs/                                      # Catalog, Production, Products, Warehouses DTOs & row types
│   │   │   ├── Interfaces/                                # IFinexDbContext, service contracts, cache & security ports
│   │   │   ├── Mappings/                                  # Mapperly static partial mappers and ProductProjections
│   │   │   ├── Services/                                  # CatalogService, CategoryCatalogCache, ProductService, ProductionShiftService, WarehouseService
│   │   │   └── Validators/                                # FluentValidation AbstractValidator rules
│   │   ├── Finex.Domain/                                  # Pure .NET 10 domain model (zero NuGet dependencies)
│   │   │   ├── Entities/                                  # Catalog, Production, Products, Warehouses entities
│   │   │   ├── Enums/                                     # Domain status, packaging, storage, and tracking enums
│   │   │   └── ValueObjects/                              # CategoryAttributeSchema, CategoryAttributeDefinition, PhysicalProperties
│   │   ├── Finex.Infrastructure/                          # Persistence, security utilities, background worker base
│   │   │   ├── DependencyInjection.cs                     # SQL Server DbContext, ProductService/helpers, exception classifier
│   │   │   ├── Background/                                # ResilientBackgroundService abstract base
│   │   │   ├── Persistence/                               # FinexDbContext, 13 IEntityTypeConfiguration classes, SqlServerDbExceptionClassifier
│   │   │   └── Security/                                  # ApiSecurityOptions, validator, FusionCacheReplayProtectionStore, HmacSignatureUtility
│   │   └── tests/
│   │       ├── Finex.IntegrationTests/                    # Integration test suite (Testcontainers.MsSql)
│   │       └── Finex.UnitTests/Catalog/                   # CatalogServiceTests, CategoryCatalogSnapshotTests, CategorySchemaDomainTests
│   └── HmacSignatureHelper/
│       ├── HmacSignatureHelper.slnx                       # Helper CLI solution
│       └── HmacSignatureHelper/Program.cs                 # Console tool to compute Scalar HMAC test headers
└── frontend/                                              # React 19 + Vite 8 + Tailwind 4 + shadcn scaffold
    ├── package.json                                       # Node dependencies and scripts (dev, build, lint, preview)
    ├── vite.config.ts                                     # Vite React + Tailwind config with @ alias
    ├── .env / .env.example                                # VITE_API_BASE_URL and VITE_BACKEND_TARGET_URL
    └── src/                                               # App.tsx, main.tsx, index.css, lib/utils.ts, components/ui/button.tsx
```

---

## 8. Local Setup & Execution Runbook

### Prerequisites

- **.NET SDK:** `.NET 10 SDK` (`net10.0` target framework across all `.csproj` files; no `global.json` pinned).
- **Database:** SQL Server instance supporting `json` columns (`ProductCategories.AttributeSchema`, `Products.TechnicalSpecs`), `OPENJSON`, `JSON_PATH_EXISTS`, and `JSON_VALUE` (SQL Server 2022+ / Azure SQL).
- **Container Runtime:** Docker + Docker Compose (`backend/Finex/docker-compose.yml` for Seq).
- **CLI Tools:**
  - `dotnet-ef` (`dotnet tool install --global dotnet-ef`) for applying EF Core migrations.
  - `k6` for executing `backend/Finex/*.js` load tests.
  - Node.js + `npm` for `frontend/`.

### Required Configuration

| Key                                     | Required      | Example / Placeholder                                                                                        | Purpose                                                                                                                                                           |
| :-------------------------------------- | :------------ | :----------------------------------------------------------------------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `ConnectionStrings:DefaultConnection`   | Yes           | `Server=localhost,1433;Database=FinexWms;User Id=sa;Password=<strong-password>;TrustServerCertificate=True;` | SQL Server connection string required at startup by `Finex.Infrastructure/DependencyInjection.cs` (`ArgumentException.ThrowIfNullOrWhiteSpace`).                  |
| `ApiSecurity:CurrentSecret`             | Yes           | `<minimum-32-character-random-secret>`                                                                       | Primary HMAC-SHA256 signing key (`>= 32` chars enforced on startup by `ApiSecurityOptionsValidator`).                                                             |
| `ApiSecurity:PreviousSecret`            | No            | `<optional-32-char-previous-secret>`                                                                         | Secondary HMAC-SHA256 key accepted during zero-downtime key rotation (`>= 32` chars when set).                                                                    |
| `ApiSecurity:AllowedClockSkewSeconds`   | No            | `60`                                                                                                         | Maximum allowed `X-Timestamp` drift in seconds (`appsettings.json` sets `60`; class default `180`; range `10`–`600`). Nonce TTL is `AllowedClockSkewSeconds * 2`. |
| `ApiSecurity:MaxPayloadBytes`           | No            | `1048576`                                                                                                    | Maximum request body size in bytes for `[RequireHmacSignature]` endpoints (`appsettings.json` sets `1048576`; class default `5242880`).                           |
| `ApiSecurity:MaxResponseBytes`          | No            | `5242880`                                                                                                    | Maximum buffered response size in bytes for response HMAC signing (class default `5242880`).                                                                      |
| `Seq:ServerUrl`                         | No            | `http://127.0.0.1:5341`                                                                                      | Target Seq base URL for Serilog sink and OpenTelemetry OTLP trace export (`/ingest/otlp/v1/traces`).                                                              |
| `Seq:ApiKey`                            | No            | `<seq-ingest-api-key>`                                                                                       | Optional Seq API key passed as `X-Seq-ApiKey` on Serilog and OTLP trace/metric exporters.                                                                         |
| `OpenTelemetry:MetricsEndpoint`         | No            | `http://127.0.0.1:4317`                                                                                      | Optional gRPC OTLP endpoint for OpenTelemetry metrics export.                                                                                                     |
| `SEQ_ADMIN_USER` / `SEQ_ADMIN_PASSWORD` | Yes (Compose) | `finex-admin` / `<seq-password>`                                                                             | Required environment variables in `backend/Finex/docker-compose.yml` (provided in `backend/Finex/.env`).                                                          |
| `VITE_API_BASE_URL`                     | No (Frontend) | `https://localhost:7046/api`                                                                                 | Base API URL configured in `frontend/.env` (`frontend/.env.example` leaves it blank).                                                                             |
| `VITE_BACKEND_TARGET_URL`               | No (Frontend) | `https://localhost:7046`                                                                                     | Backend target URL referenced in `frontend/.env` (`vite.config.ts` does not yet wire `server.proxy`).                                                             |

### Execution Commands

1. **Start Infrastructure Dependencies (`Seq`):**

   ```powershell
   cd backend/Finex
   docker compose up -d
   ```

2. **Apply EF Core Database Migrations:**

   ```powershell
   cd backend/Finex
   dotnet ef database update --project Finex.Infrastructure --startup-project Finex.API
   ```

3. **Build and Run the API Host:**

   ```powershell
   cd backend/Finex
   dotnet run --project Finex.API --launch-profile https
   ```

   - HTTPS profile listens on `https://localhost:7046` and `http://localhost:5169` (`Finex.API/Properties/launchSettings.json`).
   - HTTP-only profile (`--launch-profile http`) listens on `http://localhost:5169`.

4. **Generate HMAC Test Headers for `[RequireHmacSignature]` Endpoints (Optional):**

   ```powershell
   cd backend/HmacSignatureHelper
   dotnet run --project HmacSignatureHelper
   ```

5. **Execute `k6` Load Tests:**

   ```powershell
   cd backend/Finex
   k6 run loadtest.js
   k6 run get-by-id-loadtest.js
   k6 run get-list-30s-loadtest.js
   k6 run mixed-3m-loadtest.js
   k6 run burn-5m-test.js
   ```

   _(Ensure `CATEGORY_ID` exists in SQL Server before running `get-list-30s-loadtest.js` or `burn-5m-test.js` [default `6`], and `categoryId=1` exists for `loadtest.js`, `get-by-id-loadtest.js`, and `mixed-3m-loadtest.js`. Optionally pass `-e BASE_URL=https://localhost:7046` to `get-list-30s-loadtest.js` and `burn-5m-test.js` to bypass the HTTP-to-HTTPS `307` redirect.)_

6. **Run the Frontend Dev Server:**

   ```powershell
   cd frontend
   npm install
   npm run dev
   ```

7. **Verify Runtime Endpoints (Development Environment):**
   - OpenAPI JSON schema: `https://localhost:7046/openapi/v1.json`
   - Scalar Interactive API UI: `https://localhost:7046/scalar`
   - Seq UI & Trace Ingestion: `http://127.0.0.1:5341`
     _(Note: `/health` is not mapped in `Finex.API/Program.cs`.)_
