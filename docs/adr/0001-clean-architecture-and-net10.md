# ADR-0001: Clean Architecture and .NET 10 Runtime

- **Status:** Accepted
- **Date:** 2026-12-13
- **Scope:** `Finex.Domain`, `Finex.Application`, `Finex.Infrastructure`, `Finex.API`, `HmacSignatureHelper`

## Context

The Finex Warehouse Management System (WMS) enforces strict invariants across four bounded areas: hierarchical product catalogs with JSON-stored dynamic attribute schemas (`ProductCategory`, `Product`), signed plant shift production reporting with nested SSCC pallet-to-carton barcodes (`ShiftProductionReport`, `ProducedLine`, `ProducedLineSsccBarcode`), physical warehouse topology and bin capacity tracking (`Warehouse`, `WarehouseZone`, `WarehouseAisle`, `WarehouseRack`, `StorageBin`, `BinStockItem`), and inter-warehouse stock transfers (`StockTransferOrder`, `StockTransferItem`).

Coupling SQL Server persistence (`FinexDbContext`), HTTP security framing (`ApiSecurityMiddleware`), and domain validation inside controllers would prevent unit testing schema evolution rules (`CatalogServiceTests`) and complicate swapping infrastructure implementations (`IReplayProtectionStore`, `IDbExceptionClassifier`). At the same time, the API must sustain high-concurrency catalog reads and writes targeted by the `k6` load test suite (`backend/Finex/burn-5m-test.js`, `mixed-3m-loadtest.js`, `get-by-id-loadtest.js`, `get-list-30s-loadtest.js`, `loadtest.js`) without per-request mediator reflection overhead.

## Decision

The backend solution (`backend/Finex/Finex.slnx`) targets `.NET 10` (`net10.0`) with `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>` across all four core projects and the companion CLI tool (`backend/HmacSignatureHelper/HmacSignatureHelper/HmacSignatureHelper.csproj`). No `global.json`, `Directory.Build.props`, or `Directory.Packages.props` files are used; versions are pinned directly inside each `.csproj`.

Dependencies follow a four-project Clean Architecture graph with direct application service interfaces instead of MediatR:

1. **`Finex.Domain`** (`backend/Finex/Finex.Domain/Finex.Domain.csproj`): Holds zero NuGet packages and zero `<ProjectReference>` entries. Contains entities, enums, and value objects (`PhysicalProperties`, `CategoryAttributeSchema`, `CategoryAttributeDefinition`). `Common/**` and `Exceptions/**` are excluded from compilation in `Finex.Domain.csproj`.
2. **`Finex.Application`** (`backend/Finex/Finex.Application/Finex.Application.csproj`): References `Finex.Domain` and defines `IFinexDbContext`, service interfaces (`ICatalogService`, `IProductService`, `IProductionShiftService`, `IWarehouseService`), railway-oriented `Result` / `Result<T>` and `Error` primitives (`ErrorType` mapped to HTTP `400`, `401`, `403`, `404`, `409`, `422`), FluentValidation validators (`FluentValidation.DependencyInjectionExtensions` `12.2.0`), Mapperly mappers (`Riok.Mapperly` `4.3.1`), and `ICategoryCatalogCache`. `Finex.Application/DependencyInjection.cs` registers `IProductionShiftService`, `ICatalogService`, `IWarehouseService` as scoped, `ICategoryCatalogCache` as singleton, and scans assembly validators.
3. **`Finex.Infrastructure`** (`backend/Finex/Finex.Infrastructure/Finex.Infrastructure.csproj`): References `Finex.Application`. Implements `FinexDbContext` (`Microsoft.EntityFrameworkCore.SqlServer` `10.0.15`) with 13 `IEntityTypeConfiguration` classes, `SqlServerDbExceptionClassifier` (`IDbExceptionClassifier`), `FusionCacheReplayProtectionStore`, `HmacSignatureUtility`, `ApiSecurityOptions`, and `ResilientBackgroundService`. Configures `EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null)` and registers `IProductService` (`ProductService`), `IProductSpecValidator`, `IProductFingerprintService`, `IDbExceptionClassifier`, and `IFinexDbContext` inside `Finex.Infrastructure/DependencyInjection.cs`.
4. **`Finex.API`** (`backend/Finex/Finex.API/Finex.API.csproj`): References `Finex.Application` and `Finex.Infrastructure`. Wires `Program.cs` middleware, OpenTelemetry (`1.21.0`), Serilog (`10.0.0`) with Seq (`9.1.0`), Scalar (`2.21.0`), `NetEscapades.AspNetCore.SecurityHeaders` (`1.3.1`), `FluentValidationActionFilter`, `GlobalExceptionHandler`, `ApiSecurityMiddleware`, and thin controllers inheriting `ApiControllerBase`.

```mermaid
flowchart TD
    API["Finex.API (Controllers, Middlewares, OpenTelemetry, Serilog)"] --> APP["Finex.Application (Services, DTOs, Validators, Mappers)"]
    API --> INFRA["Finex.Infrastructure (FinexDbContext, Security, Background)"]
    INFRA --> APP
    APP --> DOM["Finex.Domain (Entities, Enums, ValueObjects)"]
```

For transactional consistency alongside SQL Server transient fault retries, `FinexDbContext.ExecuteInTransactionAsync` wraps `Database.CreateExecutionStrategy().ExecuteAsync(operation)`, clears `ChangeTracker.Clear()` before each retry attempt, and commits explicit database transactions (`BeginTransactionAsync` / `CommitAsync`). `FinexDbContext` also encapsulates SQL Server recursive CTEs (`GetCategoryAncestorsAsync`, `GetCategorySubtreeAsync`) and SQL JSON queries (`CountProductsWithAttributeKeyAsync`, `CountProductsWithAttributeValueAsync` using `OPENJSON`, `JSON_PATH_EXISTS`, and `JSON_VALUE`).

## Alternatives Considered

1. **MediatR CQRS Pipeline (`IRequest<T>` / `IPipelineBehavior`):** Rejected to avoid per-request handler resolution indirection and pipeline allocations in favor of explicit scoped service interfaces (`ICatalogService`, `IProductService`, `IProductionShiftService`, `IWarehouseService`) paired with `FluentValidationActionFilter` in `Finex.API`.
2. **Pure Repository / Specification Abstraction Over `DbContext`:** Rejected because `ProductService`, `WarehouseService`, and `CatalogService` require SQL Server-specific `AsNoTracking()`, `ExecuteUpdateAsync()` optimistic concurrency updates, `EF.Functions.Like()`, and flattened `Select(projection)` projections into `*RowDTO` records to avoid N+1 queries and Cartesian joins.
3. **Database-First / Anemic Stored-Procedure Architecture:** Rejected because schema inheritance checks (`CatalogService.ValidateSchemaEvolutionAsync`), pallet-to-carton SSCC validation (`ProducedContainerDtoValidator`), and physical dimension checks (`PhysicalProperties`) require compiled domain invariants and unit-testable C# logic (`CategorySchemaDomainTests`).

## Consequences

### Positive Outcomes

- **Zero-Dependency Domain Core:** `Finex.Domain` compiles with no external NuGet packages, enabling fast unit testing of `CategoryAttributeDefinition` and `CategoryAttributeSchema` invariants (`tests/Finex.UnitTests/Catalog/CategorySchemaDomainTests.cs`).
- **Unified Result-to-HTTP Translation:** `ApiControllerBase.FromResult` and `ResultExtensions.ToActionResult` convert `Result` / `Result<T>` failures deterministically into RFC 7807 `ProblemDetails` with `traceId` enrichment (`ProblemDetailsExtensions`) without throwing exceptions for business-rule conflicts.
- **Retry-Safe Transaction Boundaries:** `FinexDbContext.ExecuteInTransactionAsync` ensures `MoveCategoryAsync` and `ProductionShiftService` state transitions reset `ChangeTracker` state on SQL transient retries.
- **Verified `k6` Load & Concurrency Benchmarks:** All Phase 1 benchmarks completed with `100.00%` check pass rates, zero unexpected `5xx` errors or deadlocks, and all configured SLA thresholds met (`5,084,874` total HTTP requests across recorded runs): the 15-minute Warehouse soak & concurrency audit (`4,405,699` requests, `4,892.8 req/s`, `3.52 ms` p50, `100%` cache and `RowVersion`/`Idempotency-Key` race accuracy) and all five `ProductsController` scripts (`679,175` HTTP requests: `loadtest.js` `544.56 req/s`, `get-by-id-loadtest.js` `9,286.84 req/s`, `get-list-30s-loadtest.js` `349.25 req/s` / `174.63 iter/s`, `mixed-3m-loadtest.js` `1,758.45 req/s`, and `burn-5m-test.js` `513.49 req/s` / `256.75 iter/s` where all `7,653` HTTP non-2xx responses were intentional `categoryId=999999` `404` probes).

### Negative Trade-offs & Operational Friction

- **ORM Leakage into `Finex.Application`:** `Finex.Application.csproj` directly references `Microsoft.EntityFrameworkCore` (`10.0.15`) and `Microsoft.Data.SqlClient` (`7.1.2`). `CatalogService` catches `SqlException { Number: 2601 or 2627 }` directly instead of delegating to `IDbExceptionClassifier`, and services invoke EF Core APIs (`AsNoTracking`, `ExecuteUpdateAsync`, `EF.Functions.Like`) directly, which prevents mocking `IFinexDbContext` without an async query provider (`AsyncQueryableTestHelper`).
- **Asymmetric DI Registration:** `ProductService`, `ProductSpecValidator`, and `ProductFingerprintService` live in `Finex.Application/Services/Products/` but are registered in `Finex.Infrastructure/DependencyInjection.cs` instead of `Finex.Application/DependencyInjection.cs`, splitting Application wiring across two files.
- **Unwired Background Worker Infrastructure:** `ResilientBackgroundService` (`Finex.Infrastructure/Background/ResilientBackgroundService.cs`) is implemented with OpenTelemetry `BackgroundWorkersSourceName` tracing, but zero concrete workers are registered in `Program.cs`.
