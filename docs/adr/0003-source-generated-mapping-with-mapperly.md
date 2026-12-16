# ADR-0003: Compile-Time Object Mapping with Mapperly

- **Status:** Accepted
- **Date:** 2026-12-13
- **Scope:** `Finex.Application`

## Context

`Finex.Application` maps data across three distinct boundaries: incoming write DTOs to EF Core entities (`CreateWarehouseDto` -> `Warehouse`, `UpdateWarehouseDto` -> `Warehouse`, `ShiftProductionReportDto` -> `ShiftProductionReport`), `IQueryable<T>` SQL Server projections (`ShiftProductionReport` -> `ShiftProductionReportSummaryDto`, `ProductCategory` -> `CategoryDetailsDto`), and in-memory projection row DTOs to public API contracts (`StorageBinDetailsRowDTO` -> `StorageBinDetailsDto`, `Product` -> `ProductDetailsDto`).

Reflection-based mappers introduce startup scanning overhead, runtime missing-property failures, and heap allocations on hot `GET` paths (`ProductsController`, `WarehousesController`, `ProductionShiftsController`). The codebase requires compile-time verification of property mappings and `IQueryable` expression tree generation compatible with EF Core `10.0.15` SQL translation.

## Decision

`Finex.Application` pins `Riok.Mapperly` `4.3.1` (`backend/Finex/Finex.Application/Finex.Application.csproj`, line 13) and defines six `static partial` mapper classes with explicit `[Mapper]` strategies:

1. **`CategoryCommandMapper`** (`Finex.Application/Mappings/Catalog/CategoryCommandMapper.cs`): Configured with `RequiredMappingStrategy.Source`. Defines `ToEntity(CreateCategoryDto)` with `[MapValue(nameof(ProductCategory.IsActive), true)]` and private string trimming helpers.
2. **`CategoryQueryMapper`** (`Finex.Application/Mappings/Catalog/CategoryQueryMapper.cs`): Configured with `RequiredMappingStrategy.Target`. Generates `IQueryable<CategoryFlatNodeDto> ProjectToFlatNodes` and `IQueryable<CategoryDetailsDto> ProjectToDetailsDto` (ignoring `OwnAttributes` and `EffectiveSchema` via `[MapperIgnoreTarget]`, which `CatalogService.GetCategoryByIdAsync` hydrates from `CategoryCatalogCache`).
3. **`ProductionShiftCommandMapper`** (`Finex.Application/Mappings/Production/ProductionShiftCommandMapper.cs`): Configured with `RequiredMappingStrategy.Source`. Maps `ShiftProductionReportDto` to `ShiftProductionReport` with `[MapValue(nameof(ShiftProductionReport.Status), ShiftReportStatus.PendingReview)]` and delegates nested `Containers` -> `SsccBarcodes` flattening to a custom `MapContainers` method that links each child carton's `ParentSscc` navigation property to its parent pallet entity.
4. **`ProductionShiftQueryMapper`** (`Finex.Application/Mappings/Production/ProductionShiftQueryMapper.cs`): Configured with `RequiredMappingStrategy.Target`. Source-generates `ProjectToSummaryDto(IQueryable<ShiftProductionReport>)`, while `ProjectToDetailsDto` is a hand-written LINQ `.Select(selector)` projection to filter `l.SsccBarcodes.Where(b => b.ParentSsccId == null)` and project nested `ChildContainers`.
5. **`ProductMapper`** (`Finex.Application/Mappings/Products/ProductMapper.cs`): Configured with `RequiredMappingStrategy.Target`. Generates `ToResponseDto(PhysicalProperties)` and `ToDetailsDto(Product)` using nested `[MapProperty]` paths (`Category.Code`, `Category.Name`), `MapSpecs` (`StringComparer.OrdinalIgnoreCase` shallow dictionary copy), and `MapRowVersion` (`Convert.ToBase64String`). Also provides a manual `ToDetailsDtoWithCategory` method when category metadata comes from `CategoryCatalogCache`.
6. **`WarehouseMapper`** (`Finex.Application/Mappings/Warehouses/WarehouseMapper.cs`): Configured with `[Mapper]` (default `RequiredMappingStrategy.Both`). Contains 16 partial mapping methods (`ToEntity`, in-place `ApplyTo(UpdateWarehouseDto, Warehouse)`, `ToSummaryDto`, `ToDetailsDto`, `ToDto` across entities and `*RowDTO` projections) and 10 `[UserMapping]` helpers (`Default = true` for `MapRowVersion`, `Default = false` for `MapInitialWarehouseStatus`, `ComputeAvailableWeight`, `ComputeTotalVolume`, `ComputeAvailableVolume`, `ComputeAvailableQuantity`, and rack/bin rollups).

Where EF Core SQL translation cannot hydrate cached reference data or compute conditional hierarchies cleanly, the Application layer pairs Mapperly with manual projection expressions (`ProductProjections.ToSummaryRow` and `ProductProjections.ToDetailsRow` in `Finex.Application/Mappings/Products/ProductProjections.cs`, and `ProductionShiftQueryMapper.ProjectToDetailsDto`).

```mermaid
flowchart LR
    C["Compile Time: Riok.Mapperly 4.3.1"] --> GEN["Generated C# Extensions + IQueryable Expressions"]
    GEN --> Q["EF Core SQL Projections (CategoryQueryMapper, ProductionShiftQueryMapper.ProjectToSummaryDto)"]
    GEN --> M["Zero-Reflection DTO/Entity Mapping (WarehouseMapper, ProductMapper, ProductionShiftCommandMapper)"]
    MAN["Manual Projections (ProductProjections, ProductionShiftQueryMapper.ProjectToDetailsDto)"] --> HYD["In-Memory Cache Hydration (CategoryCatalogCache)"]
```

## Alternatives Considered

1. **AutoMapper (`AutoMapper` + `ProjectTo`):** Rejected because runtime reflection profile scanning, dynamic proxy/delegate compilation, and runtime `AutoMapperConfigurationException` discovery violate the zero-reflection, compile-time safety target for `.NET 10`.
2. **100% Hand-Written Mapping Extensions Across All Modules:** Rejected for `WarehouseMapper` and `ProductMapper` because maintaining manual property-by-property assignments across 18 warehouse DTOs/row types and nested `PhysicalProperties` records increases silent omission risk whenever a domain property is added.

## Consequences

### Positive Outcomes

- **Compile-Time Mapping Verification:** Adding a property to `Warehouse`, `StorageBin`, or `ProductDetailsDto` breaks the build until `WarehouseMapper` or `ProductMapper` maps or explicitly ignores it, preventing silent `null`/default fields in API responses.
- **Direct SQL Projection Generation:** `CategoryQueryMapper.ProjectToDetailsDto` and `ProductionShiftQueryMapper.ProjectToSummaryDto` emit expression trees directly consumed by EF Core `10.0.15` without loading full entity graphs into the `ChangeTracker`.
- **Zero Runtime Mapper Allocations or DI Overhead:** All six mappers are `static partial` classes invoked as extension methods, requiring no DI registration or runtime expression compilation.

### Negative Trade-offs & Operational Friction

- **Ignore-Attribute Boilerplate:** Because `WarehouseMapper` uses default `RequiredMappingStrategy.Both`, it requires 38+ `[MapperIgnoreSource]` and `[MapperIgnoreTarget]` attributes across its partial methods (for example, ignoring `RowVersion`, `CreatedAtUtc`, and EF navigation properties on `ApplyTo`, `ToEntity`, and `ToSummaryDto`).
- **Dual Mapping Styles & Dead Partial Methods:** `CatalogService.CreateCategoryAsync` instantiates `ProductCategory` via an inline object initializer and `CatalogService.GetCategoriesAsync` projects `CategorySnapshotNode` manually, leaving `CategoryCommandMapper.ToEntity` and `CategoryQueryMapper.ProjectToFlatNodes` compiled but uncalled at runtime. Similarly, `ProductionShiftQueryMapper.ProjectToDetailsDto` and `ProductProjections` bypass Mapperly with hand-written LINQ projections.
- **No Deep-Cloning Isolation on Dictionary Specs:** `ProductMapper.MapSpecs` creates a new `Dictionary<string, object?>(specs, StringComparer.OrdinalIgnoreCase)` rather than using `UseDeepCloning = true`; because spec values are coerced to immutable primitives (`string`, `decimal`, `bool`), shallow copy suffices, but adding mutable spec types later would share references.
