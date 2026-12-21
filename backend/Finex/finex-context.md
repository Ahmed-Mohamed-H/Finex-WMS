This file is a merged representation of a subset of the codebase, containing files not matching ignore patterns, combined into a single document by Repomix.

# File Summary

## Purpose
This file contains a packed representation of a subset of the repository's contents that is considered the most important context.
It is designed to be easily consumable by AI systems for analysis, code review,
or other automated processes.

## File Format
The content is organized as follows:
1. This summary section
2. Repository information
3. Directory structure
4. Repository files (if enabled)
5. Multiple file entries, each consisting of:
  a. A header with the file path (## File: path/to/file)
  b. The full contents of the file in a code block

## Usage Guidelines
- This file should be treated as read-only. Any changes should be made to the
  original repository files, not this packed version.
- When processing this file, use the file path to distinguish
  between different files in the repository.
- Be aware that this file may contain sensitive information. Handle it with
  the same level of security as you would the original repository.

## Notes
- Some files may have been excluded based on .gitignore rules and Repomix's configuration
- Binary files are not included in this packed representation. Please refer to the Repository Structure section for a complete list of file paths, including binary files
- Files matching these patterns are excluded: **/bin/**, **/obj/**, **/TestResults/**, .env, appsettings.*.json, *.exe
- Files matching patterns in .gitignore are excluded
- Files matching default ignore patterns are excluded
- Files are sorted by Git change count (files with more changes are at the bottom)

# Directory Structure
```
Finex.API/
  Contracts/
    Catalog/
      CreateCategoryRequest.cs
      MoveCategoryRequest.cs
      UpdateCategoryRequest.cs
    Common/
      ApiResponse.cs
    Production/
      ApproveShiftReportRequest.cs
      RejectShiftReportRequest.cs
  Controllers/
    ApiControllerBase.cs
    CategoriesController.cs
    DiagnosticsTestController.cs
    ProductionShiftsController.cs
    ProductsController.cs
    ShiftsController.cs
    WarehousesController.cs
  Extensions/
    ResultExtensions.cs
  Filters/
    FluentValidationActionFilter.cs
  Middlewares/
    ApiSecurityMiddleware.cs
    GlobalExceptionHandler.cs
  Observability/
    Extensions/
      ObservabilityExtensions.cs
      ProblemDetailsExtensions.cs
      RequestLoggingExtensions.cs
    FinexDiagnostics.cs
  Properties/
    launchSettings.json
  Security/
    Extensions/
      SecurityHeadersExtensions.cs
    RequireHmacSignatureAttribute.cs
  appsettings.Development.json
  appsettings.json
  Finex.API.csproj
  Finex.API.http
  Program.cs
Finex.Application/
  Common/
    Models/
      PagedData.cs
    Observability/
      FinexTelemetry.cs
    Results/
      Error.cs
      Result.cs
  DTOs/
    Catalog/
      AttributeDefinitionDto.cs
      CategoryDetailsDto.cs
      CategoryFlatNodeDto.cs
      CategoryTreeNodeDto.cs
      CreateCategoryDto.cs
      EffectiveCategorySchemaDto.cs
      MoveCategoryDto.cs
      SetCategoryStatusDto.cs
      UpdateCategoryDto.cs
    Production/
      ProducedChildContainerDetailsDto.cs
      ProducedChildContainerDto.cs
      ProducedContainerDetailsDto.cs
      ProducedContainerDto.cs
      ProducedLineDetailsDto.cs
      ProducedLineDto.cs
      ProducedLineSummaryDto.cs
      ShiftProductionReportDetailsDto.cs
      ShiftProductionReportDto.cs
      ShiftProductionReportSummaryDto.cs
    Products/
      CreateProductDto.cs
      PhysicalPropertiesDto.cs
      PhysicalPropertiesResponseDto.cs
      ProductDetailsDto.cs
      ProductSummaryDto.cs
      UpdateProductDto.cs
    Warehouses/
      BinStockItemDto.cs
      BulkGenerateBinsDto.cs
      BulkGenerateBinsResultDto.cs
      CreateWarehouseAisleDto.cs
      CreateWarehouseDto.cs
      CreateWarehouseRackDto.cs
      CreateWarehouseZoneDto.cs
      StorageBinDetailsDto.cs
      StorageBinDetailsRowDTO.cs
      StorageBinSummaryDto.cs
      StorageBinSummaryRowDTO.cs
      UpdateWarehouseDto.cs
      WarehouseAisleDto.cs
      WarehouseAisleRowDTO.cs
      WarehouseDetailsDto.cs
      WarehouseRackDto.cs
      WarehouseRackRowDTO.cs
      WarehouseSummaryDto.cs
      WarehouseSummaryRow.cs
      WarehouseZoneDto.cs
      WarehouseZoneRowDTO.cs
  Interfaces/
    Catalog/
      ICatalogService.cs
      ICategoryCatalogCache.cs
    Persistence/
      IDbExceptionClassifier.cs
    Production/
      IProductionShiftService.cs
      IReplayProtectionStore.cs
    Products/
      IProductFingerprintService.cs
      IProductService.cs
      IProductSpecValidator.cs
    Warehouses/
      IWarehouseService.cs
    IFinexDbContext.cs
  Mappings/
    Catalog/
      CategoryCommandMapper.cs
      CategoryQueryMapper.cs
    Production/
      ProductionShiftCommandMapper.cs
      ProductionShiftQueryMapper.cs
    Products/
      ProductMapper.cs
      ProductProjections.cs
    Warehouses/
      WarehouseMapper.cs
  Services/
    Catalog/
      CatalogService.cs
      CategoryCatalogCache.cs
      CategoryCatalogSnapshot.cs
      CategorySnapshotNode.cs
    Production/
      ProductionShiftService.cs
    Products/
      CatalogReferenceMetadata.cs
      ProductFingerprintService.cs
      ProductService.cs
      ProductSpecValidator.cs
    Warehouses/
      WarehouseService.cs
  Validators/
    Catalog/
      CreateCategoryDtoValidator.cs
      MoveCategoryDtoValidator.cs
      UpdateCategoryDtoValidator.cs
    Production/
      ProducedChildContainerDtoValidator.cs
      ProducedContainerDtoValidator.cs
      ProducedLineDtoValidator.cs
      ShiftProductionReportDtoValidator.cs
    Products/
      CreateProductDtoValidator.cs
      PhysicalPropertiesDtoValidator.cs
      ProductValidationRules.cs
      UpdateProductDtoValidator.cs
    Warehouses/
      BulkGenerateBinsDtoValidator.cs
      CreateWarehouseAisleDtoValidator.cs
      CreateWarehouseDtoValidator.cs
      CreateWarehouseRackDtoValidator.cs
      CreateWarehouseZoneDtoValidator.cs
      UpdateWarehouseDtoValidator.cs
  DependencyInjection.cs
  Finex.Application.csproj
Finex.Domain/
  Entities/
    Catalog/
      ProductCategory.cs
    Production/
      ProducedLine.cs
      ProducedLineSsccBarcode.cs
      ShiftProductionReport.cs
    Products/
      Product.cs
    Warehouses/
      BinStockItem.cs
      StockTransferItem.cs
      StockTransferOrder.cs
      StorageBin.cs
      Warehouse.cs
      WarehouseAisle.cs
      WarehouseRack.cs
      WarehouseZone.cs
  Enums/
    Catalog/
      AttributeDataType.cs
    Production/
      ShiftReportStatus.cs
    Products/
      PackagingType.cs
      ProductStatus.cs
      StorageZoneType.cs
      TrackingMode.cs
    Warehouses/
      BinRole.cs
      BinStatus.cs
      RackSide.cs
      StockTransferStatus.cs
      StorageVelocityClass.cs
      WarehouseStatus.cs
      WarehouseType.cs
  ValueObjects/
    Catalog/
      CategoryAttributeDefinition.cs
      CategoryAttributeSchema.cs
    Products/
      PhysicalProperties.cs
  Finex.Domain.csproj
Finex.Infrastructure/
  Background/
    ResilientBackgroundService.cs
  Persistence/
    Configurations/
      Catalog/
        ProductCategoryConfiguration.cs
      Production/
        ProducedLineConfiguration.cs
        ProducedLineSsccBarcodeConfiguration.cs
        ShiftProductionConfiguration.cs
      Products/
        ProductConfiguration.cs
      Warehouses/
        BinStockItemConfiguration.cs
        StockTransferItemConfiguration.cs
        StockTransferOrderConfiguration.cs
        StorageBinConfiguration.cs
        WarehouseAisleConfiguration.cs
        WarehouseConfiguration.cs
        WarehouseRackConfiguration.cs
        WarehouseZoneConfiguration.cs
    Migrations/
      20261121152954_InitialProductionSchema.cs
      20261121152954_InitialProductionSchema.Designer.cs
      20261123172348_AddShiftReportReviewLifecycle.cs
      20261123172348_AddShiftReportReviewLifecycle.Designer.cs
      20261124205035_AddProductCategoriesHierarchy.cs
      20261124205035_AddProductCategoriesHierarchy.Designer.cs
      20261126190331_AddProductsAndCategorySchema.cs
      20261126190331_AddProductsAndCategorySchema.Designer.cs
      20261130135225_AddHierarchicalSsccContainers.cs
      20261130135225_AddHierarchicalSsccContainers.Designer.cs
      20261201160432_OptimizeProductIndexesAndConstraints.cs
      20261201160432_OptimizeProductIndexesAndConstraints.Designer.cs
      20261208125710_AddWarehouseAndStockTransferSchema.cs
      20261208125710_AddWarehouseAndStockTransferSchema.Designer.cs
      20261210181353_RenameWarehouseUniqueIndexes.cs
      20261210181353_RenameWarehouseUniqueIndexes.Designer.cs
      FinexDbContextModelSnapshot.cs
    FinexDbContext.cs
    SqlServerDbExceptionClassifier.cs
  Security/
    ApiSecurityOptions.cs
    ApiSecurityOptionsValidator.cs
    FusionCacheReplayProtectionStore.cs
    HmacSignatureUtility.cs
  DependencyInjection.cs
  Finex.Infrastructure.csproj
tests/
  Finex.UnitTests/
    Catalog/
      AsyncQueryableTestHelper.cs
      CatalogServiceTests.cs
      CategoryCatalogSnapshotTests.cs
      CategorySchemaDomainTests.cs
burn-5m-test.js
docker-compose.yml
Finex.slnx
get-by-id-loadtest.js
get-list-30s-loadtest.js
loadtest.js
mixed-3m-loadtest.js
product-payload.json
```

# Files

## File: Finex.API/Contracts/Catalog/CreateCategoryRequest.cs
```csharp
namespace Finex.API.Contracts.Catalog
{
    public sealed record CreateCategoryRequest(
      string Code,
      string Name,
      string? Description,
      int? ParentCategoryId);
}
```

## File: Finex.API/Contracts/Catalog/MoveCategoryRequest.cs
```csharp
namespace Finex.API.Contracts.Catalog
{
    public sealed record MoveCategoryRequest(
    int? NewParentCategoryId);
}
```

## File: Finex.API/Contracts/Catalog/UpdateCategoryRequest.cs
```csharp
namespace Finex.API.Contracts.Catalog
{
    public sealed record UpdateCategoryRequest(
    string Name,
    string? Description);
}
```

## File: Finex.API/Contracts/Common/ApiResponse.cs
```csharp
using System.Diagnostics;

namespace Finex.API.Contracts.Common;

public class ApiResponse
{
    public bool Success { get; init; } = true;
    public string Message { get; init; } = "Operation completed successfully.";
    public string? TraceId { get; init; } = Activity.Current?.TraceId.ToString();
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static ApiResponse Ok(string message = "Operation completed successfully.")
        => new() { Success = true, Message = message };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Operation completed successfully.")
        => new() { Success = true, Data = data, Message = message };
}

public sealed class PagedResponse<T> : ApiResponse<IReadOnlyList<T>>
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;

    public static PagedResponse<T> Ok(
        IReadOnlyList<T> items,
        int page,
        int pageSize,
        int totalCount,
        string message = "Data retrieved successfully.")
        => new()
        {
            Success = true,
            Data = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Message = message
        };
}
```

## File: Finex.API/Contracts/Production/ApproveShiftReportRequest.cs
```csharp
namespace Finex.API.Contracts.Production
{
    public sealed record ApproveShiftReportRequest(string ReviewedBy);
}
```

## File: Finex.API/Contracts/Production/RejectShiftReportRequest.cs
```csharp
namespace Finex.API.Contracts.Production
{
    public sealed record RejectShiftReportRequest(
     string RejectionReason,
     string ReviewedBy);
}
```

## File: Finex.API/Controllers/ApiControllerBase.cs
```csharp
using Finex.API.Contracts.Common;
using Finex.API.Extensions;
using Finex.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace Finex.API.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse> OkResponse(string message = "Operation completed successfully.")
        => Ok(ApiResponse.Ok(message));

    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data, string message = "Operation completed successfully.")
        => Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse> FromResult(Result result, string successMessage = "Operation completed successfully.")
        => result.ToActionResult(this, successMessage);

    protected ActionResult<ApiResponse<T>> FromResult<T>(Result<T> result, string successMessage = "Operation completed successfully.")
        => result.ToActionResult(this, successMessage);
}
```

## File: Finex.API/Controllers/CategoriesController.cs
```csharp
using Finex.API.Contracts.Common;
using Finex.API.Observability;
using Finex.Application.DTOs.Catalog;
using Finex.Application.Interfaces.Catalog;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Finex.API.Controllers
{
    [Route("api/catalog/categories")]
    public sealed class CategoriesController(ICatalogService catalogService) : ApiControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CategoryFlatNodeDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryFlatNodeDto>>>> GetAll(
            [FromQuery] bool includeInactive = false,
            [FromQuery] int? parentCategoryId = null,
            [FromQuery] int? level = null,
            [FromQuery] string? search = null,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.GetAll",
                ActivityKind.Internal);

            activity?.SetTag("catalog.include_inactive", includeInactive);
            activity?.SetTag("catalog.parent_id", parentCategoryId);
            activity?.SetTag("catalog.level", level);

            var result = await catalogService.GetCategoriesAsync(
                includeInactive,
                parentCategoryId,
                level,
                search,
                ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Categories retrieved successfully.");
        }

        [HttpGet("tree")]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CategoryTreeNodeDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryTreeNodeDto>>>> GetTree(
            [FromQuery] bool includeInactive = false,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.GetTree",
                ActivityKind.Internal);

            activity?.SetTag("catalog.include_inactive", includeInactive);

            var result = await catalogService.GetCategoryTreeAsync(includeInactive, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category tree retrieved successfully.");
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CategoryDetailsDto>>> GetById(
            int id,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.GetById",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);

            var result = await catalogService.GetCategoryByIdAsync(id, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category details retrieved successfully.");
        }

        [HttpGet("by-code/{code}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CategoryDetailsDto>>> GetByCode(
            string code,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.GetByCode",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_code", code);

            var result = await catalogService.GetCategoryByCodeAsync(code, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category details retrieved successfully.");
        }

        [HttpGet("{id:int}/effective-schema")]
        [ProducesResponseType(typeof(ApiResponse<EffectiveCategorySchemaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EffectiveCategorySchemaDto>>> GetEffectiveSchema(
            int id,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.GetEffectiveSchema",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);

            var result = await catalogService.GetEffectiveSchemaAsync(id, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Effective category schema retrieved successfully.");
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryDetailsDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<CategoryDetailsDto>>> Create(
            [FromBody] CreateCategoryDto request,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.Create",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_code", request.Code);

            var result = await catalogService.CreateCategoryAsync(request, ct);
            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            activity?.SetTag("catalog.category_id", result.Value.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value.Id },
                ApiResponse<CategoryDetailsDto>.Ok(result.Value, "Category created successfully."));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<CategoryDetailsDto>>> Update(
            int id,
            [FromBody] UpdateCategoryDto request,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.Update",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);
            activity?.SetTag("catalog.force_breaking_changes", request.ForceBreakingChanges);

            var result = await catalogService.UpdateCategoryAsync(id, request, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category updated successfully.");
        }

        [HttpPatch("{id:int}/move")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<CategoryDetailsDto>>> Move(
            int id,
            [FromBody] MoveCategoryDto request,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.Move",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);
            activity?.SetTag("catalog.new_parent_id", request.NewParentCategoryId);

            var result = await catalogService.MoveCategoryAsync(id, request, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category moved successfully.");
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse>> SetStatus(
            int id,
            [FromBody] SetCategoryStatusDto request,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.SetStatus",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);
            activity?.SetTag("catalog.target_is_active", request.IsActive);

            var result = request.IsActive
                ? await catalogService.ActivateCategoryAsync(id, ct)
                : await catalogService.DeactivateCategoryAsync(id, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            var message = request.IsActive
                ? "Category activated successfully."
                : "Category deactivated successfully.";

            return FromResult(result, message);
        }

        [HttpPatch("{id:int}/activate")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse>> Activate(
            int id,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.Activate",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);

            var result = await catalogService.ActivateCategoryAsync(id, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category activated successfully.");
        }

        [HttpPatch("{id:int}/deactivate")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse>> Deactivate(
            int id,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.Deactivate",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);

            var result = await catalogService.DeactivateCategoryAsync(id, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category deactivated successfully.");
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse>> Delete(
            int id,
            CancellationToken ct = default)
        {
            using var activity = FinexDiagnostics.ActivitySource.StartActivity(
                "CategoriesController.Delete",
                ActivityKind.Internal);

            activity?.SetTag("catalog.category_id", id);

            var result = await catalogService.DeleteCategoryAsync(id, ct);

            if (result.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
                activity?.SetTag("error.code", result.Error.Code);
                return FromResult(result);
            }

            return FromResult(result, "Category deleted successfully.");
        }
    }
}
```

## File: Finex.API/Controllers/DiagnosticsTestController.cs
```csharp
using Finex.API.Contracts.Common;
using Microsoft.AspNetCore.Mvc;

namespace Finex.API.Controllers;

[Route("api/test-diagnostics")]
public sealed class DiagnosticsTestController : ApiControllerBase
{
    public sealed record TestPayload(string WarehouseCode, int Quantity);

    [HttpGet("crash")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public IActionResult TriggerCrash()
    {
        throw new InvalidOperationException("Simulated critical failure inside business layer!");
    }

    [HttpGet("slow-cancel")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> TriggerSlowOperation(CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(10), ct);
        return OkResponse<object>(new { Status = "Completed" });
    }

    [HttpPost("bad-json")]
    [ProducesResponseType(typeof(ApiResponse<TestPayload>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<TestPayload>> TriggerBadJson([FromBody] TestPayload payload)
    {
        return OkResponse(payload);
    }

    [HttpGet("stream-crash")]
    public async Task TriggerStreamCrash(CancellationToken ct)
    {
        Response.ContentType = "text/plain";
        await Response.WriteAsync("Chunk 1 sent over the wire...\n", ct);
        await Response.Body.FlushAsync(ct);

        throw new InvalidOperationException("Crash mid-stream after response had already started!");
    }
}
```

## File: Finex.API/Controllers/ProductionShiftsController.cs
```csharp
using Finex.API.Contracts.Common;
using Finex.API.Contracts.Production;
using Finex.API.Observability;
using Finex.API.Security;
using Finex.Application.DTOs.Production;
using Finex.Application.Interfaces.Production;
using Finex.Domain.Enums.Production;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Finex.API.Controllers;

[Route("api/production-shifts")]
public sealed class ProductionShiftsController(
    IProductionShiftService shiftService,
    ILogger<ProductionShiftsController> logger) : ApiControllerBase
{
    [HttpPost("reports")]
    [RequireHmacSignature]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> SubmitShiftReport(
        [FromBody] ShiftProductionReportDto dto,
        CancellationToken cancellationToken)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductionShiftsController.SubmitShiftReport",
            ActivityKind.Internal);

        activity?.SetTag("production.plant_code", dto.PlantCode);
        activity?.SetTag("production.line_code", dto.LineCode);
        activity?.SetTag("production.shift_code", dto.ShiftCode);
        activity?.SetTag("production.lines_count", dto.ProducedLines?.Count ?? 0);
        activity?.AddEvent(new ActivityEvent("Starting shift production report ingestion"));

        logger.LogInformation(
            "Received shift production report for Plant {PlantCode}, Line {LineCode}, Shift {ShiftCode} on {ProductionDate}.",
            dto.PlantCode,
            dto.LineCode,
            dto.ShiftCode,
            dto.ProductionDate);

        var result = await shiftService.IngestShiftReportAsync(dto, cancellationToken);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            activity?.AddEvent(new ActivityEvent($"Shift report ingestion failed: {result.Error.Code}"));

            logger.LogWarning(
                "Rejected shift production report for Plant {PlantCode}, Shift {ShiftCode}. Reason: {ErrorCode} - {ErrorDescription}",
                dto.PlantCode,
                dto.ShiftCode,
                result.Error.Code,
                result.Error.Description);

            return FromResult(result);
        }

        activity?.SetTag("production.report_id", result.Value);
        activity?.AddEvent(new ActivityEvent("Shift production report persisted successfully"));

        logger.LogInformation(
            "Successfully persisted shift production report {ReportId} for Plant {PlantCode}, Shift {ShiftCode}.",
            result.Value,
            dto.PlantCode,
            dto.ShiftCode);

        return FromResult(result, "The shift report has been successfully received and saved.");
    }

    [HttpPost("reports/{reportId:int}/reject")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> RejectShiftReport(
        [FromRoute] int reportId,
        [FromBody] RejectShiftReportRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductionShiftsController.RejectShiftReport",
            ActivityKind.Internal);

        activity?.SetTag("production.report_id", reportId);
        activity?.SetTag("production.reviewer_code", request.ReviewedBy);
        activity?.AddEvent(new ActivityEvent("Starting shift production report rejection"));

        logger.LogInformation(
            "Attempting to reject shift production report {ReportId} by Reviewer {ReviewerCode}.",
            reportId,
            request.ReviewedBy);

        var result = await shiftService.RejectShiftReportAsync(
            reportId,
            request.RejectionReason,
            request.ReviewedBy,
            cancellationToken);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            activity?.AddEvent(new ActivityEvent($"Shift report rejection failed: {result.Error.Code}"));

            logger.LogWarning(
                "Failed to reject shift report {ReportId}. Reason: {ErrorCode} - {ErrorDescription}",
                reportId,
                result.Error.Code,
                result.Error.Description);

            return FromResult(result);
        }

        activity?.AddEvent(new ActivityEvent("Shift production report rejected and unlocked successfully"));

        logger.LogInformation(
            "Shift report {ReportId} was rejected by Reviewer {ReviewerCode}.",
            reportId,
            request.ReviewedBy);

        return FromResult(result, "The shift report has been rejected and unlocked for resubmission.");
    }

    [HttpPost("reports/{reportId:int}/approve")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> ApproveShiftReport(
        [FromRoute] int reportId,
        [FromBody] ApproveShiftReportRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductionShiftsController.ApproveShiftReport",
            ActivityKind.Internal);

        activity?.SetTag("production.report_id", reportId);
        activity?.SetTag("production.reviewer_code", request.ReviewedBy);
        activity?.AddEvent(new ActivityEvent("Starting shift production report approval"));

        logger.LogInformation(
            "Attempting to approve shift production report {ReportId} by Reviewer {ReviewerCode}.",
            reportId,
            request.ReviewedBy);

        var result = await shiftService.ApproveShiftReportAsync(
            reportId,
            request.ReviewedBy,
            cancellationToken);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            activity?.AddEvent(new ActivityEvent($"Shift report approval failed: {result.Error.Code}"));

            logger.LogWarning(
                "Failed to approve shift report {ReportId}. Reason: {ErrorCode} - {ErrorDescription}",
                reportId,
                result.Error.Code,
                result.Error.Description);

            return FromResult(result);
        }

        activity?.AddEvent(new ActivityEvent("Shift production report approved and locked successfully"));

        logger.LogInformation(
            "Shift report {ReportId} was approved by Reviewer {ReviewerCode}.",
            reportId,
            request.ReviewedBy);

        return FromResult(result, "The shift report has been approved and locked for inventory.");
    }

    // TODO: Enable [Authorize(Roles = "ProductionManager,Admin")] once JWT RBAC is configured
    [HttpGet("reports")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(PagedResponse<ShiftProductionReportSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<ShiftProductionReportSummaryDto>>> GetShiftReports(
        [FromQuery] ShiftReportStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductionShiftsController.GetShiftReports",
            ActivityKind.Internal);

        activity?.SetTag("production.filter_status", status?.ToString() ?? "All");
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);
        activity?.AddEvent(new ActivityEvent("Starting shift production reports query"));

        var result = await shiftService.GetShiftReportsAsync(status, page, pageSize, cancellationToken);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            activity?.AddEvent(new ActivityEvent($"Shift reports query failed: {result.Error.Code}"));

            logger.LogWarning(
                "Invalid shift reports query (Status: {Status}, Page: {Page}, PageSize: {PageSize}). Reason: {ErrorCode}",
                status,
                page,
                pageSize,
                result.Error.Code);

            return FromResult(result).Result!;
        }

        var pagedData = result.Value;
        activity?.SetTag("production.total_count", pagedData.TotalCount);
        activity?.AddEvent(new ActivityEvent("Shift production reports retrieved successfully"));

        return Ok(PagedResponse<ShiftProductionReportSummaryDto>.Ok(
            pagedData.Items,
            pagedData.Page,
            pagedData.PageSize,
            pagedData.TotalCount,
            "Shift production reports retrieved successfully."));
    }

    [HttpGet("reports/{reportId:int:min(1)}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ShiftProductionReportDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ShiftProductionReportDetailsDto>>> GetShiftReportById(
        [FromRoute] int reportId,
        CancellationToken cancellationToken = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductionShiftsController.GetShiftReportById",
            ActivityKind.Internal);

        activity?.SetTag("production.report_id", reportId);
        activity?.AddEvent(new ActivityEvent("Starting shift production report details lookup"));

        var result = await shiftService.GetShiftReportByIdAsync(reportId, cancellationToken);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            activity?.AddEvent(new ActivityEvent($"Shift report lookup failed: {result.Error.Code}"));

            return FromResult(result);
        }

        activity?.AddEvent(new ActivityEvent("Shift production report details retrieved successfully"));
        return FromResult(result, "Shift production report retrieved successfully.");
    }
}
```

## File: Finex.API/Controllers/ProductsController.cs
```csharp
using Finex.API.Contracts.Common;
using Finex.API.Observability;
using Finex.Application.DTOs.Products;
using Finex.Application.Interfaces.Products;
using Finex.Domain.Enums.Products;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Finex.API.Controllers;

[Route("api/catalog/products")]
public sealed class ProductsController(
    IProductService productService,
    ILogger<ProductsController> logger) : ApiControllerBase
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(PagedResponse<ProductSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<ProductSummaryDto>>> GetAll(
        [FromQuery] int? categoryId = null,
        [FromQuery] ProductStatus? status = null,
        [FromQuery] StorageZoneType? storageZone = null,
        [FromQuery] TrackingMode? trackingMode = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetAll",
            ActivityKind.Internal);

        activity?.SetTag("product.category_id", categoryId);
        activity?.SetTag("product.status", status?.ToString());
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        var result = await productService.GetProductsAsync(
            categoryId, status, storageZone, trackingMode, search, page, pageSize, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result).Result!;
        }

        var paged = result.Value;
        activity?.SetTag("product.total_count", paged.TotalCount);

        return Ok(PagedResponse<ProductSummaryDto>.Ok(
            paged.Items,
            paged.Page,
            paged.PageSize,
            paged.TotalCount,
            "Products retrieved successfully."));
    }

    [HttpGet("{id:int:min(1)}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> GetById(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetById",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.GetProductByIdAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product details retrieved successfully.");
    }

    [HttpGet("by-sku/{sku}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> GetBySku(
        string sku,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetBySku",
            ActivityKind.Internal);

        activity?.SetTag("product.sku", sku);

        var result = await productService.GetProductBySkuAsync(sku, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product details retrieved successfully.");
    }

    [HttpGet("by-barcode/{barcode}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> GetByBarcode(
        string barcode,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetByBarcode",
            ActivityKind.Internal);

        activity?.SetTag("product.barcode", barcode);

        var result = await productService.GetProductByBarcodeAsync(barcode, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product details retrieved successfully.");
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> Create(
        [FromBody] CreateProductDto request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Create",
            ActivityKind.Internal);

        activity?.SetTag("product.sku", request.Sku);
        activity?.SetTag("product.category_id", request.CategoryId);

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name;

        var result = await productService.CreateProductAsync(request, idempotencyKey, actorId, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Product creation failed for SKU {Sku}. Reason: {ErrorCode}",
                request.Sku,
                result.Error.Code);

            return FromResult(result);
        }

        activity?.SetTag("product.id", result.Value.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.Id },
            ApiResponse<ProductDetailsDto>.Ok(result.Value, "Product created successfully."));
    }

    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> Update(
        int id,
        [FromBody] UpdateProductDto request,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Update",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.UpdateProductAsync(id, request, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product updated successfully.");
    }

    [HttpPatch("{id:int:min(1)}/activate")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Activate(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Activate",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.ActivateProductAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product activated successfully.");
    }

    [HttpPatch("{id:int:min(1)}/discontinue")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Discontinue(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Discontinue",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.DiscontinueProductAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product discontinued successfully.");
    }

    [HttpPatch("{id:int:min(1)}/archive")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Archive(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Archive",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.ArchiveProductAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product archived successfully.");
    }
}
```

## File: Finex.API/Controllers/ShiftsController.cs
```csharp
using Finex.API.Contracts.Common;
using Finex.API.Observability;
using Finex.API.Security;
using Finex.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Finex.API.Controllers;

[Route("api/shifts")]
public sealed class ShiftsController(ILogger<ShiftsController> logger) : ApiControllerBase
{
    public sealed record ShiftSummaryDto(Guid ShiftId, DateTime EndedAtUtc, decimal TotalAmount);

    [HttpPost("end")]
    [RequireHmacSignature]
    [ProducesResponseType(typeof(ApiResponse<ShiftSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<ApiResponse<ShiftSummaryDto>> EndShift([FromBody] object dto)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity("ShiftsController.EndShift", ActivityKind.Internal);
        activity?.SetTag("shift", "end");
        activity?.AddEvent(new ActivityEvent("Processing shift end request"));
        logger.LogInformation("Processing shift end request.");

        var summary = new ShiftSummaryDto(Guid.NewGuid(), DateTime.UtcNow, 15400.00m);
        Result<ShiftSummaryDto> result = Result.Success(summary);

        return FromResult(result, "Shift ended successfully.");
    }

    [HttpPost("record")]
    [RequireHmacSignature]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public ActionResult<ApiResponse> RecordShift([FromBody] object dto)
    {
        Result result = Result.Success();
        return FromResult(result, "Shift recorded successfully.");
    }

    [HttpGet("report")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ShiftSummaryDto>>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<IReadOnlyList<ShiftSummaryDto>>> GetShiftReport()
    {
        IReadOnlyList<ShiftSummaryDto> reports = [];
        return OkResponse(reports, "Shift report retrieved successfully.");
    }
}
```

## File: Finex.API/Controllers/WarehousesController.cs
```csharp
using System.Diagnostics;
using System.Security.Claims;
using Finex.API.Contracts.Common;
using Finex.Application.Common.Observability;
using Finex.Application.DTOs.Warehouses;
using Finex.Application.Interfaces.Warehouses;
using Finex.Domain.Enums.Warehouses;
using Microsoft.AspNetCore.Mvc;

namespace Finex.API.Controllers;

[Route("api/warehouses")]
public sealed class WarehousesController(
    IWarehouseService warehouseService,
    ILogger<WarehousesController> logger) : ApiControllerBase
{
    // =========================================================
    // Warehouses
    // =========================================================

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(PagedResponse<WarehouseSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<WarehouseSummaryDto>>> GetAll(
        [FromQuery] WarehouseType? warehouseType = null,
        [FromQuery] WarehouseStatus? status = null,
        [FromQuery] string? governorate = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.GetAll",
            ActivityKind.Internal);

        activity?.SetTag("warehouse.type", warehouseType?.ToString());
        activity?.SetTag("warehouse.status", status?.ToString());
        activity?.SetTag("warehouse.governorate", governorate);
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        var result = await warehouseService.GetWarehousesAsync(
            warehouseType, status, governorate, search, page, pageSize, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result).Result!;
        }

        var paged = result.Value;
        activity?.SetTag("warehouse.total_count", paged.TotalCount);

        return Ok(PagedResponse<WarehouseSummaryDto>.Ok(
            paged.Items,
            paged.Page,
            paged.PageSize,
            paged.TotalCount,
            "Warehouses retrieved successfully."));
    }

    [HttpGet("{id:int:min(1)}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> GetById(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.GetById",
            ActivityKind.Internal);

        activity?.SetTag("warehouse.id", id);

        var result = await warehouseService.GetWarehouseByIdAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Warehouse details retrieved successfully.");
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDetailsDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> Create(
        [FromBody] CreateWarehouseDto dto,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.Create",
            ActivityKind.Internal);

        activity?.SetTag("warehouse.code", dto.Code);
        activity?.SetTag("warehouse.type", dto.WarehouseType.ToString());

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await warehouseService.CreateWarehouseAsync(dto, idempotencyKey, actorId, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        activity?.SetTag("warehouse.id", result.Value.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.Id },
            ApiResponse<WarehouseDetailsDto>.Ok(result.Value, "Warehouse created successfully."));
    }

    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> Update(
        int id,
        [FromBody] UpdateWarehouseDto request,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.Update",
            ActivityKind.Internal);

        activity?.SetTag("warehouse.id", id);

        var result = await warehouseService.UpdateWarehouseAsync(id, request, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Warehouse update failed for ID {WarehouseId}. Reason: {ErrorCode}",
                id,
                result.Error.Code);

            return FromResult(result);
        }

        return FromResult(result, "Warehouse updated successfully.");
    }

    // =========================================================
    // Topology: Zones -> Aisles -> Racks
    // =========================================================

    [HttpPost("{warehouseId:int:min(1)}/zones")]
    [ProducesResponseType(typeof(ApiResponse<WarehouseZoneDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<WarehouseZoneDto>>> CreateZone(
        int warehouseId,
        [FromBody] CreateWarehouseZoneDto request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.CreateZone",
            ActivityKind.Internal);

        activity?.SetTag("warehouse.id", warehouseId);
        activity?.SetTag("zone.code", request.Code);

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await warehouseService.CreateZoneAsync(warehouseId, request, idempotencyKey, actorId, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Warehouse zone creation failed for warehouse {WarehouseId}, code {Code}. Reason: {ErrorCode}",
                warehouseId,
                request.Code,
                result.Error.Code);

            return FromResult(result);
        }

        activity?.SetTag("zone.id", result.Value.Id);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<WarehouseZoneDto>.Ok(result.Value, "Warehouse zone created successfully."));
    }

    [HttpGet("zones/{zoneId:int:min(1)}/aisles")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<WarehouseAisleDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseAisleDto>>>> GetAislesByZone(
        int zoneId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.GetAislesByZone",
            ActivityKind.Internal);

        activity?.SetTag("zone.id", zoneId);

        var result = await warehouseService.GetAislesByZoneAsync(zoneId, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Zone aisles retrieved successfully.");
    }

    [HttpPost("zones/{zoneId:int:min(1)}/aisles")]
    [ProducesResponseType(typeof(ApiResponse<WarehouseAisleDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<WarehouseAisleDto>>> CreateAisle(
        int zoneId,
        [FromBody] CreateWarehouseAisleDto request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.CreateAisle",
            ActivityKind.Internal);

        activity?.SetTag("zone.id", zoneId);
        activity?.SetTag("aisle.code", request.Code);

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await warehouseService.CreateAisleAsync(zoneId, request, idempotencyKey, actorId, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Warehouse aisle creation failed for zone {ZoneId}, code {Code}. Reason: {ErrorCode}",
                zoneId,
                request.Code,
                result.Error.Code);

            return FromResult(result);
        }

        activity?.SetTag("aisle.id", result.Value.Id);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<WarehouseAisleDto>.Ok(result.Value, "Warehouse aisle created successfully."));
    }

    [HttpGet("aisles/{aisleId:int:min(1)}/racks")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<WarehouseRackDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseRackDto>>>> GetRacksByAisle(
        int aisleId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.GetRacksByAisle",
            ActivityKind.Internal);

        activity?.SetTag("aisle.id", aisleId);

        var result = await warehouseService.GetRacksByAisleAsync(aisleId, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Aisle racks retrieved successfully.");
    }

    [HttpPost("aisles/{aisleId:int:min(1)}/racks")]
    [ProducesResponseType(typeof(ApiResponse<WarehouseRackDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<WarehouseRackDto>>> CreateRack(
        int aisleId,
        [FromBody] CreateWarehouseRackDto request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.CreateRack",
            ActivityKind.Internal);

        activity?.SetTag("aisle.id", aisleId);
        activity?.SetTag("rack.code", request.Code);

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
     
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
        var sw    var result = await warehouseService.CreateRackAsync(aisleId, request, idempotencyKey, actorId, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Warehouse rack creation failed for aisle {AisleId}, code {Code}. Reason: {ErrorCode}",
                aisleId,
                request.Code,
                result.Error.Code);

            return FromResult(result);
        }

        activity?.SetTag("rack.id", result.Value.Id);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<WarehouseRackDto>.Ok(result.Value, "Warehouse rack created successfully."));
    }

    // =========================================================
    // Storage Bins & Scanner Lookup
    // =========================================================

    [HttpGet("racks/{rackId:int:min(1)}/bins")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<StorageBinSummaryDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<StorageBinSummaryDto>>>> GetBinsByRack(
        int rackId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.GetBinsByRack",
            ActivityKind.Internal);

        activity?.SetTag("rack.id", rackId);

        var result = await warehouseService.GetBinsByRackAsync(rackId, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Rack storage bins retrieved successfully.");
    }

    [HttpPost("racks/{rackId:int:min(1)}/bins/bulk-generate")]
    [ProducesResponseType(typeof(ApiResponse<BulkGenerateBinsResultDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<BulkGenerateBinsResultDto>>> BulkGenerateBins(
        int rackId,
        [FromBody] BulkGenerateBinsDto request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.BulkGenerateBins",
            ActivityKind.Internal);

        activity?.SetTag("rack.id", rackId);
        activity?.SetTag("bins.start_level", request.StartLevel);
        activity?.SetTag("bins.end_level", request.EndLevel);
        activity?.SetTag("bins.per_level", request.BinsPerLevel);

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await warehouseService.BulkGenerateBinsAsync(rackId, request, idempotencyKey, actorId, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Bulk bin generation failed for rack {RackId}. Reason: {ErrorCode}",
                rackId,
                result.Error.Code);

            return FromResult(result);
        }

        activity?.SetTag("bins.generated_count", result.Value.GeneratedCount);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<BulkGenerateBinsResultDto>.Ok(
                result.Value,
                $"{result.Value.GeneratedCount} storage bins generated successfully."));
    }

    [HttpGet("bins/by-barcode/{locationBarcode}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<StorageBinDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StorageBinDetailsDto>>> GetBinByBarcode(
        string locationBarcode,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity(
            "WarehousesController.GetBinByBarcode",
            ActivityKind.Internal);

        activity?.SetTag("bin.barcode", locationBarcode);

        var result = await warehouseService.GetBinByBarcodeAsync(locationBarcode, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Storage bin details retrieved successfully.");
    }
}
```

## File: Finex.API/Extensions/ResultExtensions.cs
```csharp
using Finex.API.Contracts.Common;
using Finex.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace Finex.API.Extensions;

public static class ResultExtensions
{
    public static ActionResult<ApiResponse> ToActionResult(
        this Result result,
        ControllerBase controller,
        string successMessage = "Operation completed successfully.")
    {
        if (result.IsSuccess)
            return controller.Ok(ApiResponse.Ok(successMessage));

        return result.ToProblemResult(controller);
    }

    public static ActionResult<ApiResponse<T>> ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        string successMessage = "Operation completed successfully.")
    {
        if (result.IsSuccess)
            return controller.Ok(ApiResponse<T>.Ok(result.Value, successMessage));

        return result.ToProblemResult(controller);
    }

    private static ObjectResult ToProblemResult(this Result result, ControllerBase controller)
    {
        int statusCode = (int)result.Error.Type;

        return controller.Problem(
            statusCode: statusCode,
            title: result.Error.Code,
            detail: result.Error.Description);
    }
}
```

## File: Finex.API/Filters/FluentValidationActionFilter.cs
```csharp
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Finex.API.Filters;

public sealed class FluentValidationActionFilter(
    ProblemDetailsFactory problemDetailsFactory) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
                continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                continue;

            var validationContext = new ValidationContext<object>(argument);
            ValidationResult validationResult = await validator.ValidateAsync(
                validationContext,
                context.HttpContext.RequestAborted);

            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }
        }

        if (!context.ModelState.IsValid)
        {
            var problemDetails = problemDetailsFactory.CreateValidationProblemDetails(
                context.HttpContext,
                context.ModelState,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Validation Failed",
                detail: "One or more validation errors occurred.");

            context.Result = new BadRequestObjectResult(problemDetails);
            return;
        }

        await next();
    }
}
```

## File: Finex.API/Middlewares/ApiSecurityMiddleware.cs
```csharp
using Finex.API.Observability;
using Finex.Application.Interfaces.Production;
using Finex.Infrastructure.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Serilog.Context;
using System.Buffers;
using System.Diagnostics;

namespace Finex.API.Middlewares
{
    public sealed class ApiSecurityMiddleware
    {
        private const string HeaderTimestamp = "X-Timestamp";
        private const string HeaderSignature = "X-Signature";
        private const string HeaderIdempotencyKey = "X-Idempotency-Key";
        private const string HeaderResponseSignature = "X-Response-Signature";

        private static readonly long MinValidUnixSeconds = DateTimeOffset.MinValue.ToUnixTimeSeconds();
        private static readonly long MaxValidUnixSeconds = DateTimeOffset.MaxValue.ToUnixTimeSeconds();

        private readonly RequestDelegate _next;
        private readonly IOptionsMonitor<ApiSecurityOptions> _optionsMonitor;
        private readonly IReplayProtectionStore _replayStore;
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly ILogger<ApiSecurityMiddleware> _logger;

        public ApiSecurityMiddleware(
            RequestDelegate next,
            IOptionsMonitor<ApiSecurityOptions> optionsMonitor,
            IReplayProtectionStore replayStore,
            IProblemDetailsService problemDetailsService,
            ILogger<ApiSecurityMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _optionsMonitor = optionsMonitor ?? throw new ArgumentNullException(nameof(optionsMonitor));
            _replayStore = replayStore ?? throw new ArgumentNullException(nameof(replayStore));
            _problemDetailsService = problemDetailsService ?? throw new ArgumentNullException(nameof(problemDetailsService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var options = _optionsMonitor.CurrentValue;
            var remoteIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var requestPath = context.Request.Path.Value ?? "/";
            var requestTarget = $"{requestPath}{context.Request.QueryString.Value}";

            byte[] bodyBytes;
            Guid idempotencyGuid;
            string timestampRaw;
            string signatureRaw;

            using (var preCheckSpan = FinexDiagnostics.ActivitySource.StartActivity("Security.PreCheckAndReadBody"))
            {
                if (!HttpMethods.IsPost(context.Request.Method))
                {
                    RecordViolation("DisallowedMethod");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "DisallowedMethod");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Disallowed HTTP method {Method} on {Path} from {RemoteIp}.",
                        "DisallowedMethod", context.Request.Method, requestPath, remoteIp);

                    context.Response.Headers.Allow = HttpMethods.Post;
                    await RejectAsync(context, StatusCodes.Status405MethodNotAllowed, "Method not allowed.");
                    return;
                }

                if (!TryGetSingleHeader(context.Request.Headers, HeaderTimestamp, out timestampRaw) ||
                    !TryGetSingleHeader(context.Request.Headers, HeaderSignature, out signatureRaw) ||
                    !TryGetSingleHeader(context.Request.Headers, HeaderIdempotencyKey, out string idempotencyKeyRaw))
                {
                    RecordViolation("MissingHeaders");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "MissingHeaders");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Missing or duplicate required headers on {Path} from {RemoteIp}.",
                        "MissingHeaders", requestPath, remoteIp);

                    await RejectAsync(context, StatusCodes.Status401Unauthorized, "Unauthorized.");
                    return;
                }

                if (!Guid.TryParseExact(idempotencyKeyRaw, "D", out idempotencyGuid))
                {
                    RecordViolation("MalformedIdempotencyKey");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "MalformedIdempotencyKey");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Malformed {Header} format on {Path} from {RemoteIp}.",
                        "MalformedIdempotencyKey", HeaderIdempotencyKey, requestPath, remoteIp);

                    await RejectAsync(context, StatusCodes.Status401Unauthorized, "Unauthorized.");
                    return;
                }

                if (!long.TryParse(timestampRaw, out long unixTimestamp) ||
                    unixTimestamp < MinValidUnixSeconds ||
                    unixTimestamp > MaxValidUnixSeconds)
                {
                    RecordViolation("InvalidTimestamp");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "InvalidTimestamp");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Invalid {Header} value on {Path} from {RemoteIp}.",
                        "InvalidTimestamp", HeaderTimestamp, requestPath, remoteIp);

                    await RejectAsync(context, StatusCodes.Status401Unauthorized, "Unauthorized.");
                    return;
                }

                var requestTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
                double driftSeconds = Math.Abs((DateTimeOffset.UtcNow - requestTime).TotalSeconds);
                preCheckSpan?.SetTag("security.clock_drift_sec", Math.Round(driftSeconds, 3));

                if (driftSeconds > options.AllowedClockSkewSeconds)
                {
                    RecordViolation("ClockSkewExceeded");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "ClockSkewExceeded");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Timestamp outside allowed window (Drift: {DriftSeconds:F1}s) on {Path} from {RemoteIp}.",
                        "ClockSkewExceeded", driftSeconds, requestPath, remoteIp);

                    await RejectAsync(context, StatusCodes.Status408RequestTimeout, "Request expired.");
                    return;
                }

                if (context.Request.ContentLength.HasValue && context.Request.ContentLength.Value > options.MaxPayloadBytes)
                {
                    RecordViolation("PayloadTooLarge");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "PayloadTooLarge");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Payload size {ContentLength} exceeds limit {MaxBytes} on {Path} from {RemoteIp}.",
                        "PayloadTooLarge", context.Request.ContentLength.Value, options.MaxPayloadBytes, requestPath, remoteIp);

                    await RejectAsync(context, StatusCodes.Status413PayloadTooLarge, "Payload too large.");
                    return;
                }

                preCheckSpan?.AddEvent(new ActivityEvent("HeadersAndTimestampValidated"));

                context.Request.EnableBuffering(
                    bufferThreshold: 32 * 1024,
                    bufferLimit: options.MaxPayloadBytes);

                try
                {
                    int initialCapacity = context.Request.ContentLength is > 0 and <= int.MaxValue
                        ? (int)context.Request.ContentLength.Value
                        : 4096;

                    bodyBytes = await ReadBoundedStreamAsync(
                        context.Request.Body,
                        options.MaxPayloadBytes,
                        initialCapacity,
                        context.RequestAborted);

                    preCheckSpan?.SetTag("http.request.body.size", bodyBytes.Length);
                    preCheckSpan?.AddEvent(new ActivityEvent("RequestBodyBuffered"));
                }
                catch (InvalidOperationException)
                {
                    RecordViolation("StreamPayloadTooLarge");
                    preCheckSpan?.SetStatus(ActivityStatusCode.Error, "StreamPayloadTooLarge");
                    _logger.LogWarning(
                        "Security violation [{SecurityEvent}]: Streamed payload exceeded max limit {MaxBytes} on {Path} from {RemoteIp}.",
                        "StreamPayloadTooLarge", options.MaxPayloadBytes, requestPath, remoteIp);

                    await RejectAsync(context, StatusCodes.Status413PayloadTooLarge, "Payload too large.");
                    return;
                }
                finally
                {
                    if (context.Request.Body.CanSeek)
                    {
                        context.Request.Body.Position = 0;
                    }
                }
            }

            string normalizedIdempotencyKey = idempotencyGuid.ToString("D");
            var currentActivity = Activity.Current;
            currentActivity?.SetTag("finex.idempotency_key", normalizedIdempotencyKey);
            currentActivity?.SetTag("finex.client_ip", remoteIp);

            using (LogContext.PushProperty("IdempotencyKey", normalizedIdempotencyKey))
            using (LogContext.PushProperty("RemoteIp", remoteIp))
            {
                bool isUsingPreviousSecret;
                string matchedSecret;

                using (var securitySpan = FinexDiagnostics.ActivitySource.StartActivity("Security.VerifyHmacAndReplay"))
                {
                    bool isSignatureValid;
                    string? validSecret;

                    using (var hmacSpan = FinexDiagnostics.ActivitySource.StartActivity("Security.VerifyHmacSignature"))
                    {
                        isSignatureValid = HmacSignatureUtility.TryVerifyDualKey(
                            providedHexSignature: signatureRaw,
                            expectedHashFactory: secret => HmacSignatureUtility.ComputeCanonicalHmacBytes(
                                method: HttpMethods.Post,
                                pathAndQuery: requestTarget,
                                timestamp: timestampRaw,
                                idempotencyKey: normalizedIdempotencyKey,
                                bodyBytes: bodyBytes,
                                secret: secret),
                            currentSecret: options.CurrentSecret,
                            previousSecret: options.PreviousSecret,
                            out validSecret);

                        if (!isSignatureValid || validSecret is null)
                        {
                            hmacSpan?.SetStatus(ActivityStatusCode.Error, "Invalid HMAC signature");
                            securitySpan?.SetStatus(ActivityStatusCode.Error, "Invalid HMAC signature");
                            RecordViolation("InvalidSignature");

                            _logger.LogWarning(
                                "Security violation [{SecurityEvent}]: Invalid HMAC signature for {IdempotencyKey} on {Path} from {RemoteIp}.",
                                "InvalidSignature", normalizedIdempotencyKey, requestPath, remoteIp);

                            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Unauthorized.");
                            return;
                        }

                        matchedSecret = validSecret;
                        isUsingPreviousSecret = matchedSecret == options.PreviousSecret;
                        hmacSpan?.SetTag("finex.key_generation", isUsingPreviousSecret ? "Previous" : "Current");
                    }

                    securitySpan?.SetTag("finex.key_generation", isUsingPreviousSecret ? "Previous" : "Current");

                    if (isUsingPreviousSecret)
                    {
                        _logger.LogWarning(
                            "Security notice [{SecurityEvent}]: Request {IdempotencyKey} authenticated using rotated PreviousSecret on {Path} from {RemoteIp}.",
                            "RotatedKeyUsed", normalizedIdempotencyKey, requestPath, remoteIp);
                    }

                    bool isNonceClaimed;
                    using (var replaySpan = FinexDiagnostics.ActivitySource.StartActivity("Security.CheckReplayNonce"))
                    {
                        replaySpan?.SetTag("cache.key_prefix", "hmac_nonce");

                        isNonceClaimed = await _replayStore.TryConsumeNonceAsync(
                            nonceKey: normalizedIdempotencyKey,
                            ttl: TimeSpan.FromSeconds(options.AllowedClockSkewSeconds * 2),
                            cancellationToken: context.RequestAborted);

                        replaySpan?.SetTag("security.nonce_claimed", isNonceClaimed);

                        if (!isNonceClaimed)
                        {
                            replaySpan?.SetStatus(ActivityStatusCode.Error, "Replay blocked");
                            securitySpan?.SetStatus(ActivityStatusCode.Error, "Replay blocked");
                            RecordViolation("ReplayBlocked");

                            _logger.LogWarning(
                                "Security violation [{SecurityEvent}]: Replay or concurrent duplicate blocked for {IdempotencyKey} on {Path} from {RemoteIp}.",
                                "ReplayBlocked", normalizedIdempotencyKey, requestPath, remoteIp);

                            await RejectAsync(context, StatusCodes.Status401Unauthorized, "Unauthorized.");
                            return;
                        }
                    }

                    FinexDiagnostics.VerifiedRequestsCounter.Add(1, new KeyValuePair<string, object?>("key_generation", isUsingPreviousSecret ? "Previous" : "Current"));
                }

                Stream originalBodyStream = context.Response.Body;
                using var responseBuffer = new BoundedMemoryStream(options.MaxResponseBytes);
                context.Response.Body = responseBuffer;

                try
                {
                    await _next(context);

                    using (var signResponseSpan = FinexDiagnostics.ActivitySource.StartActivity("Security.SignAndFlushResponse"))
                    {
                        responseBuffer.Position = 0;
                        responseBuffer.TryGetBuffer(out ArraySegment<byte> responseSegment);
                        signResponseSpan?.SetTag("http.response.body.size", responseSegment.Count);

                        byte[] responseHmac = HmacSignatureUtility.ComputeResponseHmacBytes(
                            timestamp: timestampRaw,
                            idempotencyKey: normalizedIdempotencyKey,
                            statusCode: context.Response.StatusCode,
                            responseBodyBytes: responseSegment.AsSpan(),
                            secret: matchedSecret);

                        context.Response.Headers[HeaderResponseSignature] = Convert.ToHexStringLower(responseHmac);
                        signResponseSpan?.AddEvent(new ActivityEvent("ResponseSignatureAttached"));

                        if (responseSegment.Count > 0)
                        {
                            await originalBodyStream.WriteAsync(responseSegment.AsMemory(), context.RequestAborted);
                        }
                    }
                }
                catch (ResponseSizeLimitExceededException)
                {
                    context.Response.Body = originalBodyStream;
                    context.Response.Headers.Remove("Content-Type");
                    context.Response.Headers.Remove("Content-Length");

                    _logger.LogError(
                        "Signed response on {Path} exceeded MaxResponseBytes ({MaxBytes}).",
                        requestPath,
                        options.MaxResponseBytes);

                    await RejectAsync(context, StatusCodes.Status500InternalServerError, "Response size limit exceeded.");
                }
                finally
                {
                    context.Response.Body = originalBodyStream;
                }
            }
        }

        private static bool TryGetSingleHeader(IHeaderDictionary headers, string key, out string value)
        {
            value = string.Empty;
            if (!headers.TryGetValue(key, out var values) || values.Count != 1)
            {
                return false;
            }

            string? single = values[0];
            if (string.IsNullOrWhiteSpace(single))
            {
                return false;
            }

            value = single.Trim();
            return true;
        }

        private static async Task<byte[]> ReadBoundedStreamAsync(
            Stream stream,
            int maxBytes,
            int initialCapacity,
            CancellationToken cancellationToken)
        {
            using var buffer = new MemoryStream(Math.Min(initialCapacity, maxBytes));
            byte[] chunk = ArrayPool<byte>.Shared.Rent(16 * 1024);
            try
            {
                int totalRead = 0;
                int bytesRead;

                while ((bytesRead = await stream.ReadAsync(chunk, cancellationToken)) > 0)
                {
                    totalRead += bytesRead;
                    if (totalRead > maxBytes)
                    {
                        throw new InvalidOperationException("Request body exceeded maximum allowed byte limit.");
                    }

                    buffer.Write(chunk, 0, bytesRead);
                }

                return buffer.ToArray();
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(chunk);
            }
        }

        private static void RecordViolation(string reason)
        {
            Activity.Current?.SetTag("security.violation", reason);
            FinexDiagnostics.SecurityViolationsCounter.Add(
                1,
                new KeyValuePair<string, object?>("reason", reason));
        }

        private async Task RejectAsync(HttpContext context, int statusCode, string safePublicMessage)
        {
            context.Response.StatusCode = statusCode;

            await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = safePublicMessage
                }
            });
        }

        private sealed class ResponseSizeLimitExceededException : Exception;

        private sealed class BoundedMemoryStream(int maxBytes) : MemoryStream
        {
            public override void Write(byte[] buffer, int offset, int count)
            {
                if (Length + count > maxBytes)
                {
                    throw new ResponseSizeLimitExceededException();
                }

                base.Write(buffer, offset, count);
            }

            public override void Write(ReadOnlySpan<byte> buffer)
            {
                if (Length + buffer.Length > maxBytes)
                {
                    throw new ResponseSizeLimitExceededException();
                }

                base.Write(buffer);
            }

            public override void WriteByte(byte value)
            {
                if (Length + 1 > maxBytes)
                {
                    throw new ResponseSizeLimitExceededException();
                }

                base.WriteByte(value);
            }

            public override void SetLength(long value)
            {
                if (value > maxBytes)
                {
                    throw new ResponseSizeLimitExceededException();
                }

                base.SetLength(value);
            }
        }
    }
}
```

## File: Finex.API/Middlewares/GlobalExceptionHandler.cs
```csharp
using Finex.API.Observability;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Finex.API.Middlewares
{
    public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            Activity? activity = httpContext.Features.Get<IHttpActivityFeature>()?.Activity
                                 ?? Activity.Current;

            if (httpContext.Response.HasStarted)
            {
                logger.LogWarning(
                    exception,
                    "Exception occurred after response had already started for {Method} {Path}. Aborting connection gracefully.",
                    httpContext.Request.Method,
                    httpContext.Request.Path);

                return false;
            }

            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                activity?.SetTag("http.client_closed", true);

                logger.LogInformation(
                    "Request was aborted by the client: {Method} {Path}",
                    httpContext.Request.Method,
                    httpContext.Request.Path);

                httpContext.Response.StatusCode = 499;
                return true;
            }

            var (statusCode, title, detail, isServerFault) = exception switch
            {
                BadHttpRequestException badRequest => (
                    badRequest.StatusCode,
                    "Bad Request",
                    "The request payload or protocol framing is malformed.",
                    false),

                TimeoutException => (
                    StatusCodes.Status504GatewayTimeout,
                    "Gateway Timeout",
                    "The upstream operation timed out before completing.",
                    true),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred. Please reference the traceId when contacting support.",
                    true)
            };

            if (isServerFault)
            {
                FinexDiagnostics.UnhandledExceptionsCounter.Add(1);
                activity?.SetStatus(ActivityStatusCode.Error, title);
                activity?.SetTag("exception.type", exception.GetType().FullName);
                activity?.SetTag("exception.message", exception.Message);

                logger.LogError(
                    exception,
                    "Unhandled server exception ({StatusCode}) on {Method} {Path}",
                    statusCode,
                    httpContext.Request.Method,
                    httpContext.Request.Path);
            }
            else
            {
                logger.LogWarning(
                    exception,
                    "Client protocol error ({StatusCode}) on {Method} {Path}",
                    statusCode,
                    httpContext.Request.Method,
                    httpContext.Request.Path);
            }

            httpContext.Response.StatusCode = statusCode;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Detail = detail
                }
            });
        }
    }
}
```

## File: Finex.API/Observability/Extensions/ObservabilityExtensions.cs
```csharp
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Finex.API.Observability.Extensions
{
    public static class ObservabilityExtensions
    {
        public static WebApplicationBuilder AddFinexOpenTelemetry(this WebApplicationBuilder builder)
        {
            var seqIngestUrl = builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341";
            var seqApiKey = builder.Configuration["Seq:ApiKey"];

            builder.Services.AddOpenTelemetry()
                .ConfigureResource(resource => resource
                    .AddService(
                        serviceName: FinexDiagnostics.ServiceName,
                        serviceVersion: FinexDiagnostics.ServiceVersion,
                        serviceInstanceId: Environment.MachineName)
                    .AddAttributes(new Dictionary<string, object>
                    {
                        ["deployment.environment"] = builder.Environment.EnvironmentName
                    }))

                .WithTracing(tracing =>
                {
                    tracing
                        .AddSource(FinexDiagnostics.ServiceName)
                        .AddSource(FinexDiagnostics.BackgroundWorkersSourceName)
                        .AddAspNetCoreInstrumentation(options =>
                        {
                            options.RecordException = true;
                            options.Filter = httpContext =>
                            {
                                var path = httpContext.Request.Path.Value ?? string.Empty;
                                return !path.StartsWith("/scalar", StringComparison.OrdinalIgnoreCase) &&
                                       !path.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase) &&
                                       !path.StartsWith("/health", StringComparison.OrdinalIgnoreCase);
                            };
                        })
                        .AddHttpClientInstrumentation(options =>
                        {
                            options.RecordException = true;

                            options.EnrichWithHttpRequestMessage = (activity, httpRequestMessage) =>
                            {
                                if (httpRequestMessage.RequestUri != null)
                                {
                                    activity.SetTag("http.request.uri", httpRequestMessage.RequestUri.ToString());
                                    activity.SetTag("http.target.host", httpRequestMessage.RequestUri.Host);
                                }
                            };
                        })
                        .AddSqlClientInstrumentation(options =>
                        {
                            options.RecordException = true;
                        })
                        .AddOtlpExporter(otlp =>
                        {
                            otlp.Endpoint = new Uri($"{seqIngestUrl.TrimEnd('/')}/ingest/otlp/v1/traces");
                            otlp.Protocol = OtlpExportProtocol.HttpProtobuf;
                            otlp.TimeoutMilliseconds = 1000;
                            if (!string.IsNullOrWhiteSpace(seqApiKey))
                            {
                                otlp.Headers = $"X-Seq-ApiKey={seqApiKey}";
                            }
                        });
                })

             .WithMetrics(metrics =>
             {
                 metrics
                     .AddMeter(FinexDiagnostics.ServiceName)
                     .AddAspNetCoreInstrumentation()
                     .AddHttpClientInstrumentation()
                     .AddRuntimeInstrumentation();

                 var metricsEndpoint = builder.Configuration["OpenTelemetry:MetricsEndpoint"];
                 if (!string.IsNullOrWhiteSpace(metricsEndpoint))
                 {
                     metrics.AddOtlpExporter(otlp =>
                     {
                         otlp.Endpoint = new Uri(metricsEndpoint);
                         otlp.Protocol = OtlpExportProtocol.Grpc;
                         otlp.TimeoutMilliseconds = 5000;
                         if (!string.IsNullOrWhiteSpace(seqApiKey))
                         {
                             otlp.Headers = $"X-Seq-ApiKey={seqApiKey}";
                         }
                     });
                 }
             });
            return builder;
        }
    }
}
```

## File: Finex.API/Observability/Extensions/ProblemDetailsExtensions.cs
```csharp
using Microsoft.AspNetCore.Http.Features;
using System.Diagnostics;

namespace Finex.API.Infrastructure.Observability;

public static class ProblemDetailsExtensions
{
    public static IServiceCollection AddUnifiedProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                HttpContext httpContext = context.HttpContext;
                Activity? activity = httpContext.Features.Get<IHttpActivityFeature>()?.Activity
                                     ?? Activity.Current;

                context.ProblemDetails.Extensions["traceId"] =
                    activity?.TraceId.ToString() ?? httpContext.TraceIdentifier;

                context.ProblemDetails.Instance ??=
                    $"{httpContext.Request.Method} {httpContext.Request.Path}";

                IHostEnvironment env = httpContext.RequestServices.GetRequiredService<IHostEnvironment>();
                if (!env.IsDevelopment())
                {
                    context.ProblemDetails.Extensions.Remove("exception");
                    context.ProblemDetails.Extensions.Remove("stackTrace");
                }
            };
        });

        return services;
    }
}
```

## File: Finex.API/Observability/Extensions/RequestLoggingExtensions.cs
```csharp
using Microsoft.Extensions.Primitives;
using Serilog;
using Serilog.Events;
using System.Net;
using System.Net.Sockets;

namespace Finex.API.Observability.Extensions;

public static class RequestLoggingExtensions
{
    public static WebApplication UseFinexRequestLogging(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate =
                "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

            options.GetLevel = (httpContext, _, ex) =>
            {
                if (ex is not null || httpContext.Response.StatusCode >= StatusCodes.Status500InternalServerError)
                    return LogEventLevel.Error;

                if (httpContext.Response.StatusCode >= StatusCodes.Status400BadRequest)
                    return LogEventLevel.Warning;

                var path = httpContext.Request.Path.Value ?? string.Empty;
                if (path.StartsWith("/health", StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith("/scalar", StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase))
                {
                    return LogEventLevel.Verbose;
                }

                return LogEventLevel.Information;
            };

            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                if (httpContext.Response.StatusCode >= StatusCodes.Status400BadRequest)
                {
                    diagnosticContext.Set("RemoteIpClass", GetIpClass(httpContext.Connection.RemoteIpAddress));

                    bool hasIdempotencyKey = httpContext.Request.Headers.TryGetValue("X-Idempotency-Key", out var key) &&
                                             !StringValues.IsNullOrEmpty(key);

                    diagnosticContext.Set("IdempotencyKeyPresent", hasIdempotencyKey);
                }
            };
        });

        return app;
    }

    public static string GetIpClass(IPAddress? address)
    {
        if (address is null)
            return "unknown";

        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            Span<byte> bytes = stackalloc byte[4];
            if (address.TryWriteBytes(bytes, out _))
                return $"{bytes[0]}.{bytes[1]}.{bytes[2]}.0/24";
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
            return "IPv6";

        return "other";
    }
}
```

## File: Finex.API/Observability/FinexDiagnostics.cs
```csharp
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Finex.Application.Common.Observability;

namespace Finex.API.Observability;

public static class FinexDiagnostics
{
    public const string ServiceName = FinexTelemetry.ServiceName;
    public const string BackgroundWorkersSourceName = FinexTelemetry.BackgroundWorkersSourceName;

    public static readonly string ServiceVersion = FinexTelemetry.ServiceVersion;

    public static readonly ActivitySource ActivitySource = FinexTelemetry.ActivitySource;

    public static readonly ActivitySource BackgroundActivitySource = FinexTelemetry.BackgroundActivitySource;

    public static readonly Meter Meter = FinexTelemetry.Meter;

    public static readonly Counter<long> SecurityViolationsCounter = Meter.CreateCounter<long>(
        name: "finex.security.violations",
        unit: "{violation}",
        description: "Counts HMAC signature failures, replay attacks, and timestamp drifts.");

    public static readonly Counter<long> VerifiedRequestsCounter = Meter.CreateCounter<long>(
        name: "finex.security.verified_requests",
        unit: "{request}",
        description: "Counts successfully authenticated HMAC requests.");

    public static readonly Counter<long> UnhandledExceptionsCounter = Meter.CreateCounter<long>(
        name: "finex.exceptions.unhandled",
        unit: "{exception}",
        description: "Counts unhandled server exceptions caught by GlobalExceptionHandler.");
}
```

## File: Finex.API/Properties/launchSettings.json
```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "scalar",
      "applicationUrl": "http://localhost:5169",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "scalar",
      "applicationUrl": "https://localhost:7046;http://localhost:5169",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## File: Finex.API/Security/Extensions/SecurityHeadersExtensions.cs
```csharp
using Microsoft.Net.Http.Headers;

namespace Finex.API.Security.Extensions;

public static class SecurityHeadersExtensions
{
    private static readonly PathString ScalarPath = new("/scalar");
    private static readonly PathString OpenApiPath = new("/openapi");

    private const int TwoYearsInSeconds = 63_072_000;

    public static WebApplicationBuilder HardenFinexServerHost(this WebApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.WebHost.ConfigureKestrel(static options =>
        {
            options.AddServerHeader = false;
        });

        return builder;
    }

    public static IApplicationBuilder UseFinexSecurityHeaders(
        this WebApplication app,
        bool allowCrossSiteFrontend = false)
    {
        ArgumentNullException.ThrowIfNull(app);

        bool isDevelopment = app.Environment.IsDevelopment();

        HeaderPolicyCollection strictApiPolicy = BuildApiSecurityPolicy(
            isDevelopment: isDevelopment,
            allowCrossSiteFrontend: allowCrossSiteFrontend,
            isDocsEndpoint: false);

        app.Use(static (context, next) =>
        {
            context.Response.OnStarting(static state =>
            {
                var response = (HttpResponse)state;
                IHeaderDictionary headers = response.Headers;

                if (!headers.ContainsKey(HeaderNames.CacheControl))
                {
                    headers[HeaderNames.CacheControl] = "no-store, no-cache, must-revalidate";
                    headers[HeaderNames.Pragma] = "no-cache";
                }

                return Task.CompletedTask;
            }, context.Response);

            return next(context);
        });

        if (isDevelopment)
        {
            HeaderPolicyCollection docsDevPolicy = BuildApiSecurityPolicy(
                isDevelopment: true,
                allowCrossSiteFrontend: allowCrossSiteFrontend,
                isDocsEndpoint: true);

            app.UseWhen(
                static context => IsDocsRequest(context.Request.Path),
                branch => branch.UseSecurityHeaders(docsDevPolicy));

            app.UseWhen(
                static context => !IsDocsRequest(context.Request.Path),
                branch => branch.UseSecurityHeaders(strictApiPolicy));
        }
        else
        {
            app.UseSecurityHeaders(strictApiPolicy);
        }

        return app;
    }

    private static bool IsDocsRequest(PathString path) =>
        path.StartsWithSegments(ScalarPath, StringComparison.OrdinalIgnoreCase) ||
        path.StartsWithSegments(OpenApiPath, StringComparison.OrdinalIgnoreCase);

    private static HeaderPolicyCollection BuildApiSecurityPolicy(
        bool isDevelopment,
        bool allowCrossSiteFrontend,
        bool isDocsEndpoint)
    {
        HeaderPolicyCollection policy = new HeaderPolicyCollection()
            .AddDefaultApiSecurityHeaders()
            .RemoveCustomHeader("X-Powered-By")
            .RemoveCustomHeader("X-AspNet-Version")
            .RemoveCustomHeader("X-AspNetMvc-Version");

        if (!isDevelopment)
        {
            policy.AddStrictTransportSecurityMaxAgeIncludeSubDomainsAndPreload(
                maxAgeInSeconds: TwoYearsInSeconds);
        }

        if (allowCrossSiteFrontend)
        {
            policy.AddCrossOriginResourcePolicy(static builder => builder.CrossOrigin());
            policy.AddCrossOriginEmbedderPolicy(static builder => builder.UnsafeNone());
        }
        else
        {
            policy.AddCrossOriginResourcePolicy(static builder => builder.SameSite());
        }

        if (isDevelopment && isDocsEndpoint)
        {
            policy.AddContentSecurityPolicy(static csp =>
            {
                csp.AddDefaultSrc().Self();
                csp.AddScriptSrc().Self().UnsafeInline();
                csp.AddStyleSrc().Self().UnsafeInline();
                csp.AddImgSrc().Self().From("data:").OverHttps();
                csp.AddFontSrc().Self().From("data:").OverHttps();
                csp.AddConnectSrc().Self();
                csp.AddWorkerSrc().Self().From("blob:");
                csp.AddObjectSrc().None();
                csp.AddFrameAncestors().None();
                csp.AddBaseUri().Self();
            });
        }

        return policy;
    }
}
```

## File: Finex.API/Security/RequireHmacSignatureAttribute.cs
```csharp
namespace Finex.API.Security
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public sealed class RequireHmacSignatureAttribute : Attribute
    {
    }
}
```

## File: Finex.API/appsettings.Development.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## File: Finex.API/appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""
  },
  "ApiSecurity": {
    "CurrentSecret": "",
    "PreviousSecret": "",
    "AllowedClockSkewSeconds": 60,
    "MaxPayloadBytes": 1048576
  },
  "Seq": {
    "ServerUrl": "http://127.0.0.1:5341",
    "ApiKey": ""
  },
  "Serilog": {
    "Using": [ "Serilog.Enrichers.Span" ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning",
        "System.Net.Http.HttpClient": "Warning",
        "ZiggyCreatures.Caching.Fusion": "Warning"
      }
    },
    "Enrich": [ "FromLogContext", "WithSpan", "WithMachineName", "WithThreadId", "WithEnvironment" ],
    "Properties": {
      "Application": "Finex.WMS.API"
    }
  },
  "AllowedHosts": "*"
}
```

## File: Finex.API/Finex.API.csproj
```
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UserSecretsId>4acde47f-b376-4aec-a75c-7c5f89112cc9</UserSecretsId>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.12" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.15">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="NetEscapades.AspNetCore.SecurityHeaders" Version="1.3.1" />
    <PackageReference Include="OpenTelemetry.Exporter.Console" Version="1.21.0" />
    <PackageReference Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.21.0" />
    <PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.21.0" />
    <PackageReference Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.21.0" />
    <PackageReference Include="OpenTelemetry.Instrumentation.Http" Version="1.21.0" />
    <PackageReference Include="OpenTelemetry.Instrumentation.Runtime" Version="1.21.0" />
    <PackageReference Include="OpenTelemetry.Instrumentation.SqlClient" Version="1.21.0" />
    <PackageReference Include="Scalar.AspNetCore" Version="2.21.0" />
    <PackageReference Include="Serilog.AspNetCore" Version="10.0.0" />
    <PackageReference Include="Serilog.Enrichers.Environment" Version="3.0.1" />
    <PackageReference Include="Serilog.Enrichers.Span" Version="3.1.0" />
    <PackageReference Include="Serilog.Enrichers.Thread" Version="4.0.0" />
    <PackageReference Include="Serilog.Sinks.Console" Version="6.1.1" />
    <PackageReference Include="Serilog.Sinks.Seq" Version="9.1.0" />
    <PackageReference Include="ZiggyCreatures.FusionCache" Version="2.9.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Finex.Application\Finex.Application.csproj" />
    <ProjectReference Include="..\Finex.Infrastructure\Finex.Infrastructure.csproj" />
  </ItemGroup>

</Project>
```

## File: Finex.API/Finex.API.http
```
@Finex.API_HostAddress = http://localhost:5169

GET {{Finex.API_HostAddress}}/weatherforecast/
Accept: application/json

###
```

## File: Finex.API/Program.cs
```csharp
using Finex.API.Filters;
using Finex.API.Infrastructure.Observability;
using Finex.API.Middlewares;
using Finex.API.Observability.Extensions;
using Finex.API.Security;
using Finex.API.Security.Extensions;
using Finex.Application;
using Finex.Application.Interfaces.Production;
using Finex.Infrastructure;
using Finex.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Enrichers.Span;
using Serilog.Events;
using System.Text.Json.Serialization;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithSpan()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting Finex WMS API host...");

    var builder = WebApplication.CreateBuilder(args);

    builder.HardenFinexServerHost();

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        var seqUrl = context.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341";
        var seqApiKey = context.Configuration["Seq:ApiKey"];

        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithSpan()
            .WriteTo.Seq(seqUrl, apiKey: seqApiKey);
    });

    builder.AddFinexOpenTelemetry();

    builder.Services.AddUnifiedProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services
        .AddOptions<ApiSecurityOptions>()
        .Bind(builder.Configuration.GetSection(ApiSecurityOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    builder.Services.AddSingleton<IValidateOptions<ApiSecurityOptions>, ApiSecurityOptionsValidator>();

    builder.Services.AddFusionCache();
    builder.Services.AddSingleton<IReplayProtectionStore, FusionCacheReplayProtectionStore>();

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<FluentValidationActionFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

    builder.Services.AddOpenApi();

    builder.Services.AddHttpClient(Options.DefaultName, client =>
    {
        client.Timeout = TimeSpan.FromSeconds(3);
    });

    builder.Services.AddFinexInfrastructure(builder.Configuration);
    builder.Services.AddFinexApplication();
    var app = builder.Build();

    app.UseFinexSecurityHeaders(allowCrossSiteFrontend: false);
    app.UseExceptionHandler();
    app.UseHttpsRedirection();
    app.UseStatusCodePages();

    app.UseFinexRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.UseRouting();
    app.UseAuthorization();

    app.UseWhen(
        context => context.GetEndpoint()?.Metadata.GetMetadata<RequireHmacSignatureAttribute>() is not null,
        branch => branch.UseMiddleware<ApiSecurityMiddleware>());

    app.MapControllers();
    app.MapGet("/loaderio-61d944d32cc3ec219362aade2d6c13fc", () => "loaderio-61d944d32cc3ec219362aade2d6c13fc");
    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Finex WMS API terminated unexpectedly during startup.");
}
finally
{
    await Log.CloseAndFlushAsync();
}
```

## File: Finex.Application/Common/Models/PagedData.cs
```csharp
namespace Finex.Application.Common.Models
{
    public sealed record PagedData<T>(
     IReadOnlyList<T> Items,
     int Page,
     int PageSize,
     int TotalCount);
}
```

## File: Finex.Application/Common/Observability/FinexTelemetry.cs
```csharp
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Finex.Application.Common.Observability;

public static class FinexTelemetry
{
    public const string ServiceName = "Finex.WMS.API";
    public const string BackgroundWorkersSourceName = "Finex.WMS.API.BackgroundWorkers";

    public static readonly string ServiceVersion =
        typeof(FinexTelemetry).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";

    public static readonly ActivitySource ActivitySource = new(ServiceName, ServiceVersion);

    public static readonly ActivitySource BackgroundActivitySource = new(BackgroundWorkersSourceName, ServiceVersion);

    public static readonly Meter Meter = new(ServiceName, ServiceVersion);
}
```

## File: Finex.Application/Common/Results/Error.cs
```csharp
namespace Finex.Application.Common.Results;

public enum ErrorType
{
    Validation = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404,
    Conflict = 409,
    Failure = 422
}

public sealed record Error(string Code, string Description, ErrorType Type = ErrorType.Failure)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);
    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);
    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
    public static Error Unauthorized(string code, string description) => new(code, description, ErrorType.Unauthorized);
    public static Error Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);
    public static Error Failure(string code, string description) => new(code, description, ErrorType.Failure);
}
```

## File: Finex.Application/Common/Results/Result.cs
```csharp
namespace Finex.Application.Common.Results;

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            throw new ArgumentException("Invalid error state for Result.", nameof(error));

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);

    public static Result Failure(Error error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value, true, Error.None);

    public static Result<T> Failure<T>(Error error) => new(default!, false, error);

    public static implicit operator Result(Error error) => Failure(error);
}

public sealed class Result<T> : Result
{
    private readonly T _value;

    internal Result(T value, bool isSuccess, Error error) : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value
        : throw new InvalidOperationException("Cannot access Value of a failed Result.");

    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Failure<T>(error);
}
```

## File: Finex.Application/DTOs/Catalog/AttributeDefinitionDto.cs
```csharp
using Finex.Domain.Enums.Catalog;

namespace Finex.Application.DTOs.Catalog;

public sealed record AttributeDefinitionDto(
    string Key,
    string Label,
    AttributeDataType DataType,
    bool IsRequired,
    string? Unit = null,
    IReadOnlyList<string>? AllowedValues = null);
```

## File: Finex.Application/DTOs/Catalog/CategoryDetailsDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record CategoryDetailsDto(
    int Id,
    string Code,
    string Name,
    string? Description,
    int Level,
    bool IsActive,
    int? ParentCategoryId,
    string? ParentCategoryCode,
    string? ParentCategoryName,
    int SubCategoriesCount,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc)
{
    public IReadOnlyList<AttributeDefinitionDto>? OwnAttributes { get; init; }
    public EffectiveCategorySchemaDto? EffectiveSchema { get; init; }
}
```

## File: Finex.Application/DTOs/Catalog/CategoryFlatNodeDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record CategoryFlatNodeDto(
    int Id,
    string Code,
    string Name,
    string? Description,
    int Level,
    bool IsActive,
    int? ParentCategoryId);
```

## File: Finex.Application/DTOs/Catalog/CategoryTreeNodeDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record CategoryTreeNodeDto(
    int Id,
    string Code,
    string Name,
    string? Description,
    int Level,
    bool IsActive,
    int? ParentCategoryId,
    IReadOnlyList<CategoryTreeNodeDto> SubCategories)
{
    public bool HasOwnSchema { get; init; }
}
```

## File: Finex.Application/DTOs/Catalog/CreateCategoryDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record CreateCategoryDto(
    string Code,
    string Name,
    string? Description = null,
    int? ParentCategoryId = null,
    IReadOnlyList<AttributeDefinitionDto>? Attributes = null);
```

## File: Finex.Application/DTOs/Catalog/EffectiveCategorySchemaDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record EffectiveCategorySchemaDto(
    int CategoryId,
    string CategoryCode,
    string CategoryName,
    int SourceRootCategoryId,
    string SourceRootCategoryCode,
    string SourceRootCategoryName,
    IReadOnlyList<AttributeDefinitionDto> Attributes);
```

## File: Finex.Application/DTOs/Catalog/MoveCategoryDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record MoveCategoryDto(
    int? NewParentCategoryId);
```

## File: Finex.Application/DTOs/Catalog/SetCategoryStatusDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record SetCategoryStatusDto(
    bool IsActive);
```

## File: Finex.Application/DTOs/Catalog/UpdateCategoryDto.cs
```csharp
namespace Finex.Application.DTOs.Catalog;

public sealed record UpdateCategoryDto(
    string Name,
    string? Description = null,
    IReadOnlyList<AttributeDefinitionDto>? Attributes = null)
{
    public bool ForceBreakingChanges { get; init; }
}
```

## File: Finex.Application/DTOs/Production/ProducedChildContainerDetailsDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Production
{
    public sealed record ProducedChildContainerDetailsDto(
      int Id,
      string SsccBarcode,
      PackagingType UnitType,
      int UnitsQuantity,
      bool IsActive);
}
```

## File: Finex.Application/DTOs/Production/ProducedChildContainerDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Production
{
    public sealed class ProducedChildContainerDto
    {
        public string SsccBarcode { get; set; } = string.Empty;
        public PackagingType UnitType { get; set; } = PackagingType.Carton;
        public int UnitsQuantity { get; set; }
    }
}
```

## File: Finex.Application/DTOs/Production/ProducedContainerDetailsDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Production
{
    public sealed record ProducedContainerDetailsDto(
      int Id,
      string SsccBarcode,
      PackagingType UnitType,
      int UnitsQuantity,
      bool IsActive,
      IReadOnlyList<ProducedChildContainerDetailsDto> ChildContainers);
}
```

## File: Finex.Application/DTOs/Production/ProducedContainerDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Production
{
    public sealed class ProducedContainerDto
    {
        public string SsccBarcode { get; set; } = string.Empty;
        public PackagingType UnitType { get; set; } = PackagingType.Pallet;
        public int UnitsQuantity { get; set; }
        public IReadOnlyList<ProducedChildContainerDto> ChildContainers { get; set; } = [];
    }
}
```

## File: Finex.Application/DTOs/Production/ProducedLineDetailsDto.cs
```csharp
namespace Finex.Application.DTOs.Production;

public sealed record ProducedLineDetailsDto(
    int Id,
    string Sku,
    string UnitName,
    string UnitBarcode,
    int Quantity,
    DateOnly ProductionDate,
    DateOnly ExpiryDate,
    IReadOnlyList<ProducedContainerDetailsDto> Containers);
```

## File: Finex.Application/DTOs/Production/ProducedLineDto.cs
```csharp
namespace Finex.Application.DTOs.Production;

public sealed class ProducedLineDto
{
    public string Sku { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string UnitBarcode { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly ExpiryDate { get; set; }

    public IReadOnlyList<ProducedContainerDto> Containers { get; set; } = [];
}
```

## File: Finex.Application/DTOs/Production/ProducedLineSummaryDto.cs
```csharp
namespace Finex.Application.DTOs.Production
{
    public sealed record ProducedLineSummaryDto(
     int Id,
     string Sku,
     string UnitName,
     string UnitBarcode,
     int Quantity,
     DateOnly ProductionDate,
     DateOnly ExpiryDate);
}
```

## File: Finex.Application/DTOs/Production/ShiftProductionReportDetailsDto.cs
```csharp
using Finex.Domain.Enums.Production;

namespace Finex.Application.DTOs.Production
{
    public sealed record ShiftProductionReportDetailsDto(
     int Id,
     string PlantCode,
     string LineCode,
     string ShiftCode,
     DateOnly ProductionDate,
     DateTimeOffset ShiftStartedAt,
     DateTimeOffset ShiftEndedAt,
     string ShiftSupervisorCode,
     ShiftReportStatus Status,
     int RevisionNumber,
     int? SupersededByReportId,
     string? ReviewedBy,
     DateTimeOffset? ReviewedAtUtc,
     string? RejectionReason,
     IReadOnlyList<ProducedLineDetailsDto> ProducedLines);
}
```

## File: Finex.Application/DTOs/Production/ShiftProductionReportDto.cs
```csharp
namespace Finex.Application.DTOs.Production
{
    public sealed class ShiftProductionReportDto
    {
        public string PlantCode { get; set; } = string.Empty;
        public string LineCode { get; set; } = string.Empty;
        public string ShiftCode { get; set; } = string.Empty;
        public DateOnly ProductionDate { get; set; }
        public DateTimeOffset ShiftStartedAt { get; set; }
        public DateTimeOffset ShiftEndedAt { get; set; }
        public string ShiftSupervisorCode { get; set; } = string.Empty;

        public IReadOnlyList<ProducedLineDto> ProducedLines { get; set; } = [];
    }
}
```

## File: Finex.Application/DTOs/Production/ShiftProductionReportSummaryDto.cs
```csharp
using Finex.Domain.Enums.Production;

namespace Finex.Application.DTOs.Production
{
    public sealed record ShiftProductionReportSummaryDto(
    int Id,
    string PlantCode,
    string LineCode,
    string ShiftCode,
    DateOnly ProductionDate,
    DateTimeOffset ShiftStartedAt,
    DateTimeOffset ShiftEndedAt,
    string ShiftSupervisorCode,
    ShiftReportStatus Status,
    int RevisionNumber,
    int? SupersededByReportId,
    string? ReviewedBy,
    DateTimeOffset? ReviewedAtUtc,
    string? RejectionReason,
    IReadOnlyList<ProducedLineSummaryDto> ProducedLines);
}
```

## File: Finex.Application/DTOs/Products/CreateProductDto.cs
```csharp
using Finex.Domain.Enums.Products;

namespace Finex.Application.DTOs.Products;

public sealed record CreateProductDto(
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    string? Description,
    int CategoryId,
    PhysicalPropertiesDto PhysicalProperties,
    Dictionary<string, object?>? TechnicalSpecs,
    TrackingMode TrackingMode = TrackingMode.BatchOnly,
    int? ShelfLifeDays = null,
    int? MaxStackLayers = null,
    int? MinStockLevel = null,
    bool ActivateImmediately = false);
```

## File: Finex.Application/DTOs/Products/PhysicalPropertiesDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record PhysicalPropertiesDto(
     decimal GrossWeightGrams,
     decimal NetWeightGrams,
     decimal LengthCm,
     decimal WidthCm,
     decimal HeightCm,
     PackagingType PackagingType,
     int PackCapacity,
     StorageZoneType StorageZone,
     int? CartonsPerPallet = null);
}
```

## File: Finex.Application/DTOs/Products/PhysicalPropertiesResponseDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record PhysicalPropertiesResponseDto(
      decimal GrossWeightGrams,
      decimal NetWeightGrams,
      decimal LengthCm,
      decimal WidthCm,
      decimal HeightCm,
      decimal VolumeCm3,
      PackagingType PackagingType,
      int PackCapacity,
      StorageZoneType StorageZone,
      int? CartonsPerPallet);
}
```

## File: Finex.Application/DTOs/Products/ProductDetailsDto.cs
```csharp
using Finex.Domain.Enums.Products;

namespace Finex.Application.DTOs.Products;

public sealed record ProductDetailsDto(
    int Id,
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    string? Description,
    int CategoryId,
    string CategoryCode,
    string CategoryName,
    PhysicalPropertiesResponseDto PhysicalProperties,
    IReadOnlyDictionary<string, object?> TechnicalSpecs,
    TrackingMode TrackingMode,
    int? ShelfLifeDays,
    int? MaxStackLayers,
    int? MinStockLevel,
    ProductStatus Status,
    bool CanReceiveFromProduction,
    bool CanDispatchFromWarehouse,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    string RowVersion);
```

## File: Finex.Application/DTOs/Products/ProductSummaryDto.cs
```csharp
using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record ProductSummaryDto(
     int Id,
     string Sku,
     string? UnitBarcode,
     string? CartonBarcode,
     string Name,
     int CategoryId,
     string CategoryCode,
     string CategoryName,
     PackagingType PackagingType,
     int PackCapacity,
     StorageZoneType StorageZone,
     TrackingMode TrackingMode,
     ProductStatus Status);
}
```

## File: Finex.Application/DTOs/Products/UpdateProductDto.cs
```csharp
using Finex.Domain.Enums.Products;

namespace Finex.Application.DTOs.Products;

public sealed record UpdateProductDto(
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    string? Description,
    int CategoryId,
    PhysicalPropertiesDto PhysicalProperties,
    Dictionary<string, object?>? TechnicalSpecs,
    TrackingMode TrackingMode,
    int? ShelfLifeDays,
    int? MaxStackLayers,
    int? MinStockLevel,
    string RowVersion);
```

## File: Finex.Application/DTOs/Warehouses/BinStockItemDto.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record BinStockItemDto(
     int Id,
     int ProductId,
     string ProductSku,
     string ProductName,
     int? SsccBarcodeId,
     string BatchNumber,
     DateOnly ProductionDate,
     DateOnly? ExpiryDate,
     int Quantity,
     int AllocatedQuantity,
     int AvailableQuantity,
     string? SsccCode = null);
}
```

## File: Finex.Application/DTOs/Warehouses/BulkGenerateBinsDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record BulkGenerateBinsDto(
     int StartLevel,
     int EndLevel,
     int BinsPerLevel,
     BinRole BinRole,
     int LengthCm,
     int WidthCm,
     int HeightCm,
     long MaxWeightGrams,
     bool AllowMixedSkus,
     bool AllowMixedBatches);
}
```

## File: Finex.Application/DTOs/Warehouses/BulkGenerateBinsResultDto.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record BulkGenerateBinsResultDto(
     int RackId,
     int GeneratedCount,
     IReadOnlyList<StorageBinSummaryDto> Bins);
}
```

## File: Finex.Application/DTOs/Warehouses/CreateWarehouseAisleDto.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record CreateWarehouseAisleDto(
     string Code,
     decimal EntranceDistanceFromDockMeters,
     int AisleWidthCm,
     bool IsActive = true);
}
```

## File: Finex.Application/DTOs/Warehouses/CreateWarehouseDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record CreateWarehouseDto(
     string Code,
     string Name,
     WarehouseType WarehouseType,
     string? PlantCode,
     string Governorate,
     string City,
     string Address,
     decimal Latitude,
     decimal Longitude,
     TimeOnly OperatingStartTime,
     TimeOnly OperatingEndTime,
     bool ActivateImmediately = true);
}
```

## File: Finex.Application/DTOs/Warehouses/CreateWarehouseRackDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record CreateWarehouseRackDto(
     string Code,
     RackSide Side,
     decimal TotalDistanceFromDockMeters,
     long MaxLoadWeightGrams,
     bool IsActive = true);
}
```

## File: Finex.Application/DTOs/Warehouses/CreateWarehouseZoneDto.cs
```csharp
using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record CreateWarehouseZoneDto(
     string Code,
     string Name,
     StorageZoneType ZoneType,
     StorageVelocityClass VelocityClass,
     bool IsActive = true);
}
```

## File: Finex.Application/DTOs/Warehouses/StorageBinDetailsDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record StorageBinDetailsDto(
     int Id,
     int WarehouseId,
     string WarehouseCode,
     string ZoneCode,
     string AisleCode,
     string RackCode,
     int LevelNumber,
     int BinNumber,
     string BinCode,
     string LocationBarcode,
     BinRole BinRole,
     int LengthCm,
     int WidthCm,
     int HeightCm,
     long MaxWeightGrams,
     long OccupiedWeightGrams,
     long ReservedWeightGrams,
     long AvailableWeightGrams,
     long TotalVolumeCm3,
     long OccupiedVolumeCm3,
     long ReservedVolumeCm3,
     long AvailableVolumeCm3,
     bool AllowMixedSkus,
     bool AllowMixedBatches,
     BinStatus Status,
     string RowVersion,
     IReadOnlyList<BinStockItemDto> StockItems);
}
```

## File: Finex.Application/DTOs/Warehouses/StorageBinDetailsRowDTO.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record StorageBinDetailsRowDTO(
     int Id,
     int WarehouseId,
     string WarehouseCode,
     string ZoneCode,
     string AisleCode,
     string RackCode,
     int LevelNumber,
     int BinNumber,
     string BinCode,
     string LocationBarcode,
     BinRole BinRole,
     int LengthCm,
     int WidthCm,
     int HeightCm,
     long MaxWeightGrams,
     long OccupiedWeightGrams,
     long ReservedWeightGrams,
     long AvailableWeightGrams,
     long TotalVolumeCm3,
     long OccupiedVolumeCm3,
     long ReservedVolumeCm3,
     long AvailableVolumeCm3,
     bool AllowMixedSkus,
     bool AllowMixedBatches,
     BinStatus Status,
     byte[] RowVersion)
    {
        public IReadOnlyList<BinStockItemDto> StockItems { get; init; } = [];
    }
}
```

## File: Finex.Application/DTOs/Warehouses/StorageBinSummaryDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record StorageBinSummaryDto(
     int Id,
     int WarehouseRackId,
     int LevelNumber,
     int BinNumber,
     string BinCode,
     string LocationBarcode,
     BinRole BinRole,
     int LengthCm,
     int WidthCm,
     int HeightCm,
     long MaxWeightGrams,
     long AvailableWeightGrams,
     long TotalVolumeCm3,
     long AvailableVolumeCm3,
     bool AllowMixedSkus,
     bool AllowMixedBatches,
     BinStatus Status);
}
```

## File: Finex.Application/DTOs/Warehouses/StorageBinSummaryRowDTO.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record StorageBinSummaryRowDTO(
     int Id,
     int WarehouseRackId,
     int LevelNumber,
     int BinNumber,
     string BinCode,
     string LocationBarcode,
     BinRole BinRole,
     int LengthCm,
     int WidthCm,
     int HeightCm,
     long MaxWeightGrams,
     long AvailableWeightGrams,
     long TotalVolumeCm3,
     long AvailableVolumeCm3,
     bool AllowMixedSkus,
     bool AllowMixedBatches,
     BinStatus Status);
}
```

## File: Finex.Application/DTOs/Warehouses/UpdateWarehouseDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record UpdateWarehouseDto(
     string Name,
     string Governorate,
     string City,
     string Address,
     decimal Latitude,
     decimal Longitude,
     TimeOnly OperatingStartTime,
     TimeOnly OperatingEndTime,
     WarehouseStatus Status,
     string RowVersion);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseAisleDto.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseAisleDto(
     int Id,
     int WarehouseZoneId,
     string Code,
     decimal EntranceDistanceFromDockMeters,
     int AisleWidthCm,
     bool IsActive,
     int RacksCount);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseAisleRowDTO.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseAisleRowDTO(
     int Id,
     int WarehouseZoneId,
     string Code,
     decimal EntranceDistanceFromDockMeters,
     int AisleWidthCm,
     bool IsActive,
     int RacksCount);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseDetailsDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseDetailsDto(
     int Id,
     string Code,
     string Name,
     WarehouseType WarehouseType,
     string? PlantCode,
     string Governorate,
     string City,
     string Address,
     decimal Latitude,
     decimal Longitude,
     TimeOnly OperatingStartTime,
     TimeOnly OperatingEndTime,
     WarehouseStatus Status,
     DateTimeOffset CreatedAtUtc,
     DateTimeOffset? UpdatedAtUtc,
     string RowVersion,
     IReadOnlyList<WarehouseZoneDto> Zones);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseRackDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseRackDto(
      int Id,
      int WarehouseAisleId,
      string Code,
      RackSide Side,
      decimal TotalDistanceFromDockMeters,
      long MaxLoadWeightGrams,
      bool IsActive,
      int BinsCount);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseRackRowDTO.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseRackRowDTO(
     int Id,
     int WarehouseAisleId,
     string Code,
     RackSide Side,
     decimal TotalDistanceFromDockMeters,
     long MaxLoadWeightGrams,
     bool IsActive,
     int BinsCount);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseSummaryDto.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseSummaryDto(
     int Id,
     string Code,
     string Name,
     WarehouseType WarehouseType,
     string? PlantCode,
     string Governorate,
     string City,
     WarehouseStatus Status,
     int ZonesCount,
     int TotalBinsCount,
     long TotalCapacityWeightGrams,
     long OccupiedWeightGrams,
     long ReservedWeightGrams); 
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseSummaryRow.cs
```csharp
using Finex.Domain.Enums.Warehouses;

public sealed record WarehouseSummaryRow(
    int Id,
    string Code,
    string Name,
    WarehouseType WarehouseType,
    string? PlantCode,
    string Governorate,
    string City,
    WarehouseStatus Status,
    int ZonesCount,
    int TotalBinsCount,
    long TotalCapacityWeightGrams,
    long OccupiedWeightGrams,
    long ReservedWeightGrams);
```

## File: Finex.Application/DTOs/Warehouses/WarehouseZoneDto.cs
```csharp
using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseZoneDto(
    int Id,
    int WarehouseId,
    string Code,
    string Name,
    StorageZoneType ZoneType,
    StorageVelocityClass VelocityClass,
    bool IsActive,
    int AislesCount);
}
```

## File: Finex.Application/DTOs/Warehouses/WarehouseZoneRowDTO.cs
```csharp
using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseZoneRowDTO(
      int Id,
      int WarehouseId,
      string Code,
      string Name,
      StorageZoneType ZoneType,
      StorageVelocityClass VelocityClass,
      bool IsActive,
      int AislesCount);
}
```

## File: Finex.Application/Interfaces/Catalog/ICatalogService.cs
```csharp
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;

namespace Finex.Application.Interfaces.Catalog;

public interface ICatalogService
{
    Task<Result<IReadOnlyList<CategoryFlatNodeDto>>> GetCategoriesAsync(
        bool includeInactive = false,
        int? parentCategoryId = null,
        int? level = null,
        string? search = null,
        CancellationToken ct = default);

    Task<Result<CategoryDetailsDto>> GetCategoryByCodeAsync(
        string code,
        CancellationToken ct = default);

    Task<Result> DeleteCategoryAsync(
        int id,
        CancellationToken ct = default);

    Task<Result<CategoryDetailsDto>> CreateCategoryAsync(
        CreateCategoryDto dto,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<CategoryTreeNodeDto>>> GetCategoryTreeAsync(
        bool includeInactive = false,
        CancellationToken ct = default);

    Task<Result<CategoryDetailsDto>> GetCategoryByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<Result<EffectiveCategorySchemaDto>> GetEffectiveSchemaAsync(
        int categoryId,
        CancellationToken ct = default);

    Task<Result<CategoryDetailsDto>> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        CancellationToken ct = default);

    Task<Result<CategoryDetailsDto>> MoveCategoryAsync(
        int id,
        MoveCategoryDto dto,
        CancellationToken ct = default);

    Task<Result> DeactivateCategoryAsync(
        int id,
        CancellationToken ct = default);

    Task<Result> ActivateCategoryAsync(
        int id,
        CancellationToken ct = default);
}
```

## File: Finex.Application/Interfaces/Catalog/ICategoryCatalogCache.cs
```csharp
using Finex.Application.Services.Catalog;

namespace Finex.Application.Interfaces.Catalog
{
    public interface ICategoryCatalogCache
    {
        ValueTask<CategoryCatalogSnapshot> GetSnapshotAsync(CancellationToken ct = default);

        Task RefreshProactivelyAsync(CancellationToken ct = default);
    }
}
```

## File: Finex.Application/Interfaces/Persistence/IDbExceptionClassifier.cs
```csharp
namespace Finex.Application.Interfaces.Persistence;


public enum UniqueConstraintTarget
{
    Unknown = 0,
    Sku = 1,
    UnitBarcode = 2,
    CartonBarcode = 3,
    WarehouseCode = 4,
    WarehousePlantCode = 5
}
public interface IDbExceptionClassifier
{
    bool IsUniqueConstraintViolation(Exception exception, out UniqueConstraintTarget target);
    bool IsForeignKeyViolation(Exception exception, out string? constraintName);
}
```

## File: Finex.Application/Interfaces/Production/IProductionShiftService.cs
```csharp
using Finex.Application.Common.Models;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Production;
using Finex.Domain.Enums.Production;

namespace Finex.Application.Interfaces.Production;

public interface IProductionShiftService
{
    Task<Result<int>> IngestShiftReportAsync(
        ShiftProductionReportDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> RejectShiftReportAsync(
        int reportId,
        string rejectionReason,
        string reviewedBy,
        CancellationToken cancellationToken = default);

    Task<Result<PagedData<ShiftProductionReportSummaryDto>>> GetShiftReportsAsync(
        ShiftReportStatus? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<Result<ShiftProductionReportDetailsDto>> GetShiftReportByIdAsync(
        int reportId,
        CancellationToken cancellationToken = default);

    Task<Result> ApproveShiftReportAsync(
        int reportId,
        string reviewedBy,
        CancellationToken cancellationToken = default);
}
```

## File: Finex.Application/Interfaces/Production/IReplayProtectionStore.cs
```csharp
namespace Finex.Application.Interfaces.Production
{
    public interface IReplayProtectionStore
    {
        Task<bool> TryConsumeNonceAsync(string nonceKey, TimeSpan ttl, CancellationToken cancellationToken = default);
    }
}
```

## File: Finex.Application/Interfaces/Products/IProductFingerprintService.cs
```csharp
using Finex.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Interfaces.Products
{
    public interface IProductFingerprintService
    {
        string ComputeActorScopeHash(string? actorId);

        string ComputeCanonicalCreateFingerprint(
            CreateProductDto dto,
            string normalizedSku,
            string? normalizedUnitBarcode,
            string? normalizedCartonBarcode,
            IReadOnlyDictionary<string, object?> normalizedSpecs);
    }
}
```

## File: Finex.Application/Interfaces/Products/IProductService.cs
```csharp
using Finex.Application.Common.Models;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Products;
using Finex.Domain.Enums.Products;

namespace Finex.Application.Interfaces.Products;

public interface IProductService
{
    Task<Result<PagedData<ProductSummaryDto>>> GetProductsAsync(
        int? categoryId = null,
        ProductStatus? status = null,
        StorageZoneType? storageZone = null,
        TrackingMode? trackingMode = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> GetProductByIdAsync(int id, CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> GetProductBySkuAsync(string sku, CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> CreateProductAsync(
        CreateProductDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> UpdateProductAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken ct = default);

    Task<Result> ActivateProductAsync(int id, CancellationToken ct = default);

    Task<Result> DiscontinueProductAsync(int id, CancellationToken ct = default);

    Task<Result> ArchiveProductAsync(int id, CancellationToken ct = default);
}
```

## File: Finex.Application/Interfaces/Products/IProductSpecValidator.cs
```csharp
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.DTOs.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Interfaces.Products
{
    public interface IProductSpecValidator
    {
        Result<Dictionary<string, object?>> ValidateAndNormalizeSpecs(
            IDictionary<string, object?>? rawSpecs,
            EffectiveCategorySchemaDto schema,
            bool enforceRequired);
    }
}
```

## File: Finex.Application/Interfaces/Warehouses/IWarehouseService.cs
```csharp
using Finex.Application.Common.Models;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Warehouses;
using Finex.Domain.Enums.Warehouses;

namespace Finex.Application.Interfaces.Warehouses;

public interface IWarehouseService
{
    Task<Result<PagedData<WarehouseSummaryDto>>> GetWarehousesAsync(
        WarehouseType? warehouseType = null,
        WarehouseStatus? status = null,
        string? governorate = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<WarehouseDetailsDto>> GetWarehouseByIdAsync(int id, CancellationToken ct = default);

    Task<Result<WarehouseDetailsDto>> CreateWarehouseAsync(
        CreateWarehouseDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<WarehouseDetailsDto>> UpdateWarehouseAsync(
        int id,
        UpdateWarehouseDto dto,
        CancellationToken ct = default);

    Task<Result<WarehouseZoneDto>> CreateZoneAsync(
        int warehouseId,
        CreateWarehouseZoneDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseAisleDto>>> GetAislesByZoneAsync(int zoneId, CancellationToken ct = default);

    Task<Result<WarehouseAisleDto>> CreateAisleAsync(
        int zoneId,
        CreateWarehouseAisleDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseRackDto>>> GetRacksByAisleAsync(int aisleId, CancellationToken ct = default);

    Task<Result<WarehouseRackDto>> CreateRackAsync(
        int aisleId,
        CreateWarehouseRackDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<StorageBinSummaryDto>>> GetBinsByRackAsync(int rackId, CancellationToken ct = default);

    Task<Result<BulkGenerateBinsResultDto>> BulkGenerateBinsAsync(
        int rackId,
        BulkGenerateBinsDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<StorageBinDetailsDto>> GetBinByBarcodeAsync(string locationBarcode, CancellationToken ct = default);
}
```

## File: Finex.Application/Interfaces/IFinexDbContext.cs
```csharp
using Finex.Domain.Entities;
using Finex.Domain.Entities.Catalog;
using Finex.Domain.Entities.Production;
using Finex.Domain.Entities.Products;
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;

namespace Finex.Application.Interfaces;

public interface IFinexDbContext
{
    DbSet<ShiftProductionReport> ShiftProductionReports { get; }
    DbSet<ProducedLine> ProducedLines { get; }
    DbSet<ProducedLineSsccBarcode> ProducedLineSsccBarcodes { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<Product> Products { get; }
    DbSet<Warehouse> Warehouses { get; }
    DbSet<WarehouseZone> WarehouseZones { get; }
    DbSet<WarehouseAisle> WarehouseAisles { get; }
    DbSet<WarehouseRack> WarehouseRacks { get; }
    DbSet<StorageBin> StorageBins { get; }
    DbSet<BinStockItem> BinStockItems { get; }
    DbSet<StockTransferOrder> StockTransferOrders { get; }
    DbSet<StockTransferItem> StockTransferItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default);

    Task<List<ProductCategory>> GetCategoryAncestorsAsync(
    int categoryId,
    int maxDepth,
    CancellationToken ct = default);

    Task<List<ProductCategory>> GetCategorySubtreeAsync(
        int rootCategoryId,
        int maxDepth,
        CancellationToken ct = default);

    Task<int> CountProductsWithAttributeKeyAsync(
    IReadOnlyCollection<int> categoryIds,
    string attributeKey,
    CancellationToken ct = default);

    Task<int> CountProductsWithAttributeValueAsync(
        IReadOnlyCollection<int> categoryIds,
        string attributeKey,
        string attributeValue,
        CancellationToken ct = default);
}
```

## File: Finex.Application/Mappings/Catalog/CategoryCommandMapper.cs
```csharp
using Finex.Application.DTOs.Catalog;
using Finex.Domain.Entities.Catalog;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings.Catalog
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source)]
    public static partial class CategoryCommandMapper
    {
        [MapValue(nameof(ProductCategory.IsActive), true)]
        public static partial ProductCategory ToEntity(this CreateCategoryDto dto);

        private static string TrimString(string value) => value.Trim();

        private static string? TrimNullableString(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
```

## File: Finex.Application/Mappings/Catalog/CategoryQueryMapper.cs
```csharp
using Finex.Application.DTOs.Catalog;
using Finex.Domain.Entities.Catalog;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings.Catalog;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class CategoryQueryMapper
{
    public static partial IQueryable<CategoryFlatNodeDto> ProjectToFlatNodes(
        this IQueryable<ProductCategory> query);

    [MapperIgnoreTarget(nameof(CategoryDetailsDto.OwnAttributes))]
    [MapperIgnoreTarget(nameof(CategoryDetailsDto.EffectiveSchema))]
    public static partial IQueryable<CategoryDetailsDto> ProjectToDetailsDto(
        this IQueryable<ProductCategory> query);
}
```

## File: Finex.Application/Mappings/Production/ProductionShiftCommandMapper.cs
```csharp
using Finex.Application.DTOs.Production;
using Finex.Domain.Entities;
using Finex.Domain.Entities.Production;
using Finex.Domain.Enums.Production;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source)]
public static partial class ProductionShiftCommandMapper
{
    [MapValue(nameof(ShiftProductionReport.Status), ShiftReportStatus.PendingReview)]
    public static partial ShiftProductionReport ToEntity(this ShiftProductionReportDto dto);

    [MapProperty(nameof(ProducedLineDto.Containers), nameof(ProducedLine.SsccBarcodes))]
    private static partial ProducedLine MapProducedLine(ProducedLineDto dto);

    private static ICollection<ProducedLineSsccBarcode> MapContainers(IReadOnlyList<ProducedContainerDto> containers)
    {
        var result = new List<ProducedLineSsccBarcode>();

        foreach (var container in containers)
        {
            var parentEntity = new ProducedLineSsccBarcode
            {
                SsccBarcode = container.SsccBarcode.Trim(),
                UnitType = container.UnitType,
                UnitsQuantity = container.UnitsQuantity,
                IsActive = true
            };

            result.Add(parentEntity);

            foreach (var child in container.ChildContainers)
            {
                result.Add(new ProducedLineSsccBarcode
                {
                    SsccBarcode = child.SsccBarcode.Trim(),
                    UnitType = child.UnitType,
                    UnitsQuantity = child.UnitsQuantity,
                    IsActive = true,
                    ParentSscc = parentEntity
                });
            }
        }

        return result;
    }

    private static string TrimString(string value) => value.Trim();
}
```

## File: Finex.Application/Mappings/Production/ProductionShiftQueryMapper.cs
```csharp
using Finex.Application.DTOs.Production;
using Finex.Domain.Entities.Production;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class ProductionShiftQueryMapper
{
    public static partial IQueryable<ShiftProductionReportSummaryDto> ProjectToSummaryDto(
        this IQueryable<ShiftProductionReport> query);

    public static IQueryable<ShiftProductionReportDetailsDto> ProjectToDetailsDto(
        this IQueryable<ShiftProductionReport> query)
    {
        return query.Select(r => new ShiftProductionReportDetailsDto(
            r.Id,
            r.PlantCode,
            r.LineCode,
            r.ShiftCode,
            r.ProductionDate,
            r.ShiftStartedAt,
            r.ShiftEndedAt,
            r.ShiftSupervisorCode,
            r.Status,
            r.RevisionNumber,
            r.SupersededByReportId,
            r.ReviewedBy,
            r.ReviewedAtUtc,
            r.RejectionReason,
            r.ProducedLines.Select(l => new ProducedLineDetailsDto(
                l.Id,
                l.Sku,
                l.UnitName,
                l.UnitBarcode,
                l.Quantity,
                l.ProductionDate,
                l.ExpiryDate,
                l.SsccBarcodes
                    .Where(b => b.ParentSsccId == null)
                    .Select(b => new ProducedContainerDetailsDto(
                        b.Id,
                        b.SsccBarcode,
                        b.UnitType,
                        b.UnitsQuantity,
                        b.IsActive,
                        b.ChildContainers
                            .Select(c => new ProducedChildContainerDetailsDto(
                                c.Id,
                                c.SsccBarcode,
                                c.UnitType,
                                c.UnitsQuantity,
                                c.IsActive))
                            .ToList()))
                    .ToList()))
                .ToList()));
    }
}
```

## File: Finex.Application/Mappings/Products/ProductMapper.cs
```csharp
using Finex.Application.DTOs.Products;
using Finex.Domain.Entities.Products;
using Finex.Domain.ValueObjects.Products;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings.Products;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class ProductMapper
{
    public static partial PhysicalPropertiesResponseDto ToResponseDto(this PhysicalProperties vo);

    [MapProperty([nameof(Product.Category), nameof(Product.Category.Code)], nameof(ProductDetailsDto.CategoryCode))]
    [MapProperty([nameof(Product.Category), nameof(Product.Category.Name)], nameof(ProductDetailsDto.CategoryName))]
    [MapProperty(nameof(Product.TechnicalSpecs), nameof(ProductDetailsDto.TechnicalSpecs), Use = nameof(MapSpecs))]
    [MapProperty(nameof(Product.RowVersion), nameof(ProductDetailsDto.RowVersion), Use = nameof(MapRowVersion))]
    public static partial ProductDetailsDto ToDetailsDto(this Product entity);

    public static ProductDetailsDto ToDetailsDtoWithCategory(
        this Product entity,
        string categoryCode,
        string categoryName)
    {
        return new ProductDetailsDto(
            entity.Id,
            entity.Sku,
            entity.UnitBarcode,
            entity.CartonBarcode,
            entity.Name,
            entity.Description,
            entity.CategoryId,
            categoryCode,
            categoryName,
            entity.PhysicalProperties.ToResponseDto(),
            MapSpecs(entity.TechnicalSpecs),
            entity.TrackingMode,
            entity.ShelfLifeDays,
            entity.MaxStackLayers,
            entity.MinStockLevel,
            entity.Status,
            entity.CanReceiveFromProduction,
            entity.CanDispatchFromWarehouse,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc,
            MapRowVersion(entity.RowVersion));
    }

    private static IReadOnlyDictionary<string, object?> MapSpecs(Dictionary<string, object?>? specs)
    {
        if (specs is null || specs.Count == 0)
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        return new Dictionary<string, object?>(specs, StringComparer.OrdinalIgnoreCase);
    }

    private static string MapRowVersion(byte[]? rowVersion)
        => rowVersion is { Length: > 0 } ? Convert.ToBase64String(rowVersion) : string.Empty;
}
```

## File: Finex.Application/Mappings/Products/ProductProjections.cs
```csharp
using System.Linq.Expressions;
using Finex.Application.DTOs.Products;
using Finex.Application.Services.Catalog;
using Finex.Domain.Entities.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Products;

namespace Finex.Application.Mappings.Products;

public sealed record ProductSummaryRow(
    int Id,
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    int CategoryId,
    PackagingType PackagingType,
    int PackCapacity,
    StorageZoneType StorageZone,
    TrackingMode TrackingMode,
    ProductStatus Status);

public sealed record ProductDetailsRow(
    int Id,
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    string? Description,
    int CategoryId,
    PhysicalProperties PhysicalProperties,
    Dictionary<string, object?> TechnicalSpecs,
    TrackingMode TrackingMode,
    int? ShelfLifeDays,
    int? MaxStackLayers,
    int? MinStockLevel,
    ProductStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    byte[] RowVersion);

public static class ProductProjections
{
    public static readonly Expression<Func<Product, ProductSummaryRow>> ToSummaryRow =
        p => new ProductSummaryRow(
            p.Id,
            p.Sku,
            p.UnitBarcode,
            p.CartonBarcode,
            p.Name,
            p.CategoryId,
            p.PhysicalProperties.PackagingType,
            p.PhysicalProperties.PackCapacity,
            p.PhysicalProperties.StorageZone,
            p.TrackingMode,
            p.Status);

    public static readonly Expression<Func<Product, ProductDetailsRow>> ToDetailsRow =
        p => new ProductDetailsRow(
            p.Id,
            p.Sku,
            p.UnitBarcode,
            p.CartonBarcode,
            p.Name,
            p.Description,
            p.CategoryId,
            p.PhysicalProperties,
            p.TechnicalSpecs,
            p.TrackingMode,
            p.ShelfLifeDays,
            p.MaxStackLayers,
            p.MinStockLevel,
            p.Status,
            p.CreatedAtUtc,
            p.UpdatedAtUtc,
            p.RowVersion);

    public static ProductSummaryDto HydrateSummary(
        this ProductSummaryRow row,
        IReadOnlyDictionary<int, CategorySnapshotNode> categoriesById)
    {
        categoriesById.TryGetValue(row.CategoryId, out var cat);
        return new ProductSummaryDto(
            row.Id,
            row.Sku,
            row.UnitBarcode,
            row.CartonBarcode,
            row.Name,
            row.CategoryId,
            cat?.Code ?? string.Empty,
            cat?.Name ?? string.Empty,
            row.PackagingType,
            row.PackCapacity,
            row.StorageZone,
            row.TrackingMode,
            row.Status);
    }

    public static ProductDetailsDto HydrateDetails(
        this ProductDetailsRow row,
        IReadOnlyDictionary<int, CategorySnapshotNode> categoriesById)
    {
        categoriesById.TryGetValue(row.CategoryId, out var cat);

        var tempProduct = new Product
        {
            Id = row.Id,
            Sku = row.Sku,
            UnitBarcode = row.UnitBarcode,
            CartonBarcode = row.CartonBarcode,
            Name = row.Name,
            Description = row.Description,
            CategoryId = row.CategoryId,
            PhysicalProperties = row.PhysicalProperties,
            TechnicalSpecs = row.TechnicalSpecs,
            TrackingMode = row.TrackingMode,
            ShelfLifeDays = row.ShelfLifeDays,
            MaxStackLayers = row.MaxStackLayers,
            MinStockLevel = row.MinStockLevel,
            Status = row.Status,
            CreatedAtUtc = row.CreatedAtUtc,
            UpdatedAtUtc = row.UpdatedAtUtc,
            RowVersion = row.RowVersion
        };

        return tempProduct.ToDetailsDtoWithCategory(cat?.Code ?? string.Empty, cat?.Name ?? string.Empty);
    }
}
```

## File: Finex.Application/Mappings/Warehouses/WarehouseMapper.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using Finex.Domain.Entities.Warehouses;
using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings.Warehouses;

[Mapper]
public static partial class WarehouseMapper
{
    // =========================================================
    // DTO -> Entity Mappings
    // =========================================================

    [MapperIgnoreSource(nameof(CreateWarehouseDto.ActivateImmediately))]
    [MapperIgnoreTarget(nameof(Warehouse.Id))]
    [MapperIgnoreTarget(nameof(Warehouse.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Warehouse.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Warehouse.RowVersion))]
    [MapperIgnoreTarget(nameof(Warehouse.Zones))]
    [MapPropertyFromSource(nameof(Warehouse.Status), Use = nameof(MapInitialWarehouseStatus))]
    public static partial Warehouse ToEntity(this CreateWarehouseDto dto);

    [MapperIgnoreSource(nameof(UpdateWarehouseDto.RowVersion))]
    [MapperIgnoreTarget(nameof(Warehouse.Id))]
    [MapperIgnoreTarget(nameof(Warehouse.Code))]
    [MapperIgnoreTarget(nameof(Warehouse.WarehouseType))]
    [MapperIgnoreTarget(nameof(Warehouse.PlantCode))]
    [MapperIgnoreTarget(nameof(Warehouse.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Warehouse.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Warehouse.RowVersion))]
    [MapperIgnoreTarget(nameof(Warehouse.Zones))]
    public static partial void ApplyTo(this UpdateWarehouseDto dto, Warehouse warehouse);

    [MapperIgnoreTarget(nameof(WarehouseZone.Id))]
    [MapperIgnoreTarget(nameof(WarehouseZone.WarehouseId))]
    [MapperIgnoreTarget(nameof(WarehouseZone.Warehouse))]
    [MapperIgnoreTarget(nameof(WarehouseZone.Aisles))]
    public static partial WarehouseZone ToEntity(this CreateWarehouseZoneDto dto);

    [MapperIgnoreTarget(nameof(WarehouseAisle.Id))]
    [MapperIgnoreTarget(nameof(WarehouseAisle.WarehouseZoneId))]
    [MapperIgnoreTarget(nameof(WarehouseAisle.WarehouseZone))]
    [MapperIgnoreTarget(nameof(WarehouseAisle.Racks))]
    public static partial WarehouseAisle ToEntity(this CreateWarehouseAisleDto dto);

    [MapperIgnoreTarget(nameof(WarehouseRack.Id))]
    [MapperIgnoreTarget(nameof(WarehouseRack.WarehouseAisleId))]
    [MapperIgnoreTarget(nameof(WarehouseRack.WarehouseAisle))]
    [MapperIgnoreTarget(nameof(WarehouseRack.Bins))]
    public static partial WarehouseRack ToEntity(this CreateWarehouseRackDto dto);

    [MapperIgnoreSource(nameof(BulkGenerateBinsDto.StartLevel))]
    [MapperIgnoreSource(nameof(BulkGenerateBinsDto.EndLevel))]
    [MapperIgnoreSource(nameof(BulkGenerateBinsDto.BinsPerLevel))]
    [MapperIgnoreTarget(nameof(StorageBin.Id))]
    [MapperIgnoreTarget(nameof(StorageBin.WarehouseRackId))]
    [MapperIgnoreTarget(nameof(StorageBin.WarehouseRack))]
    [MapperIgnoreTarget(nameof(StorageBin.LevelNumber))]
    [MapperIgnoreTarget(nameof(StorageBin.BinNumber))]
    [MapperIgnoreTarget(nameof(StorageBin.BinCode))]
    [MapperIgnoreTarget(nameof(StorageBin.LocationBarcode))]
    [MapperIgnoreTarget(nameof(StorageBin.OccupiedWeightGrams))]
    [MapperIgnoreTarget(nameof(StorageBin.ReservedWeightGrams))]
    [MapperIgnoreTarget(nameof(StorageBin.OccupiedVolumeCm3))]
    [MapperIgnoreTarget(nameof(StorageBin.ReservedVolumeCm3))]
    [MapperIgnoreTarget(nameof(StorageBin.Status))]
    [MapperIgnoreTarget(nameof(StorageBin.RowVersion))]
    [MapperIgnoreTarget(nameof(StorageBin.StockItems))]
    public static partial StorageBin ToEntity(this BulkGenerateBinsDto dto);

    // =========================================================
    // Entity & Projection Row -> DTO Mappings
    // =========================================================

    [MapperIgnoreSource(nameof(Warehouse.Address))]
    [MapperIgnoreSource(nameof(Warehouse.Latitude))]
    [MapperIgnoreSource(nameof(Warehouse.Longitude))]
    [MapperIgnoreSource(nameof(Warehouse.OperatingStartTime))]
    [MapperIgnoreSource(nameof(Warehouse.OperatingEndTime))]
    [MapperIgnoreSource(nameof(Warehouse.CreatedAtUtc))]
    [MapperIgnoreSource(nameof(Warehouse.UpdatedAtUtc))]
    [MapperIgnoreSource(nameof(Warehouse.RowVersion))]
    [MapProperty("Zones.Count", nameof(WarehouseSummaryDto.ZonesCount))]
    [MapPropertyFromSource(nameof(WarehouseSummaryDto.TotalBinsCount), Use = nameof(ComputeTotalBinsCount))]
    [MapPropertyFromSource(nameof(WarehouseSummaryDto.TotalCapacityWeightGrams), Use = nameof(ComputeTotalCapacityWeightGrams))]
    [MapPropertyFromSource(nameof(WarehouseSummaryDto.OccupiedWeightGrams), Use = nameof(ComputeOccupiedWeightGrams))]
    [MapPropertyFromSource(nameof(WarehouseSummaryDto.ReservedWeightGrams), Use = nameof(ComputeReservedWeightGrams))]
    public static partial WarehouseSummaryDto ToSummaryDto(this Warehouse warehouse);

    public static partial WarehouseSummaryDto ToSummaryDto(this WarehouseSummaryRow row);
    public static partial WarehouseDetailsDto ToDetailsDto(this Warehouse warehouse);

    public static partial StorageBinDetailsDto ToDetailsDto(this StorageBinDetailsRowDTO row);

    public static partial WarehouseZoneDto ToDto(this WarehouseZoneRowDTO row);
    public static partial WarehouseAisleDto ToDto(this WarehouseAisleRowDTO row);
    public static partial WarehouseRackDto ToDto(this WarehouseRackRowDTO row);
    public static partial StorageBinSummaryDto ToSummaryDto(this StorageBinSummaryRowDTO row);

    [MapperIgnoreSource(nameof(WarehouseZone.Warehouse))]
    [MapProperty("Aisles.Count", nameof(WarehouseZoneDto.AislesCount))]
    public static partial WarehouseZoneDto ToDto(this WarehouseZone zone);

    [MapperIgnoreSource(nameof(WarehouseAisle.WarehouseZone))]
    [MapProperty("Racks.Count", nameof(WarehouseAisleDto.RacksCount))]
    public static partial WarehouseAisleDto ToDto(this WarehouseAisle aisle);

    [MapperIgnoreSource(nameof(WarehouseRack.WarehouseAisle))]
    [MapProperty("Bins.Count", nameof(WarehouseRackDto.BinsCount))]
    public static partial WarehouseRackDto ToDto(this WarehouseRack rack);

    [MapperIgnoreSource(nameof(StorageBin.WarehouseRack))]
    [MapperIgnoreSource(nameof(StorageBin.StockItems))]
    [MapperIgnoreSource(nameof(StorageBin.OccupiedWeightGrams))]
    [MapperIgnoreSource(nameof(StorageBin.ReservedWeightGrams))]
    [MapperIgnoreSource(nameof(StorageBin.OccupiedVolumeCm3))]
    [MapperIgnoreSource(nameof(StorageBin.ReservedVolumeCm3))]
    [MapperIgnoreSource(nameof(StorageBin.RowVersion))]
    [MapPropertyFromSource(nameof(StorageBinSummaryDto.AvailableWeightGrams), Use = nameof(ComputeAvailableWeight))]
    [MapPropertyFromSource(nameof(StorageBinSummaryDto.TotalVolumeCm3), Use = nameof(ComputeTotalVolume))]
    [MapPropertyFromSource(nameof(StorageBinSummaryDto.AvailableVolumeCm3), Use = nameof(ComputeAvailableVolume))]
    public static partial StorageBinSummaryDto ToSummaryDto(this StorageBin bin);

    [MapperIgnoreSource(nameof(StorageBin.WarehouseRackId))]
    [MapProperty("WarehouseRack.WarehouseAisle.WarehouseZone.Warehouse.Id", nameof(StorageBinDetailsDto.WarehouseId))]
    [MapProperty("WarehouseRack.WarehouseAisle.WarehouseZone.Warehouse.Code", nameof(StorageBinDetailsDto.WarehouseCode))]
    [MapProperty("WarehouseRack.WarehouseAisle.WarehouseZone.Code", nameof(StorageBinDetailsDto.ZoneCode))]
    [MapProperty("WarehouseRack.WarehouseAisle.Code", nameof(StorageBinDetailsDto.AisleCode))]
    [MapProperty("WarehouseRack.Code", nameof(StorageBinDetailsDto.RackCode))]
    [MapPropertyFromSource(nameof(StorageBinDetailsDto.AvailableWeightGrams), Use = nameof(ComputeAvailableWeight))]
    [MapPropertyFromSource(nameof(StorageBinDetailsDto.TotalVolumeCm3), Use = nameof(ComputeTotalVolume))]
    [MapPropertyFromSource(nameof(StorageBinDetailsDto.AvailableVolumeCm3), Use = nameof(ComputeAvailableVolume))]
    public static partial StorageBinDetailsDto ToDetailsDto(this StorageBin bin);

    [MapperIgnoreSource(nameof(BinStockItem.StorageBinId))]
    [MapperIgnoreSource(nameof(BinStockItem.StorageBin))]
    [MapperIgnoreSource(nameof(BinStockItem.SsccBarcode))]
    [MapperIgnoreTarget(nameof(BinStockItemDto.SsccCode))]
    [MapProperty("Product.Sku", nameof(BinStockItemDto.ProductSku))]
    [MapProperty("Product.Name", nameof(BinStockItemDto.ProductName))]
    [MapPropertyFromSource(nameof(BinStockItemDto.AvailableQuantity), Use = nameof(ComputeAvailableQuantity))]
    public static partial BinStockItemDto ToDto(this BinStockItem item);

    public static string BuildLocationBarcode(
        string warehouseCode,
        string zoneCode,
        string aisleCode,
        string rackCode,
        int levelNumber,
        int binNumber)
        => $"{warehouseCode}-{zoneCode}-{aisleCode}-{rackCode}-L{levelNumber}-B{binNumber:D2}";

    // =========================================================
    // User Mappings & Computed Helpers
    // =========================================================

    [UserMapping(Default = true)]
    private static string MapRowVersion(byte[] rowVersion)
        => Convert.ToBase64String(rowVersion);

    [UserMapping(Default = false)]
    private static WarehouseStatus MapInitialWarehouseStatus(CreateWarehouseDto dto)
        => dto.ActivateImmediately ? WarehouseStatus.Active : WarehouseStatus.Maintenance;

    [UserMapping(Default = false)]
    private static int ComputeTotalBinsCount(Warehouse warehouse)
        => warehouse.Zones.SelectMany(z => z.Aisles).SelectMany(a => a.Racks).SelectMany(r => r.Bins).Count();

    [UserMapping(Default = false)]
    private static long ComputeTotalCapacityWeightGrams(Warehouse warehouse)
        => warehouse.Zones.SelectMany(z => z.Aisles).SelectMany(a => a.Racks).SelectMany(r => r.Bins).Sum(b => b.MaxWeightGrams);

    [UserMapping(Default = false)]
    private static long ComputeOccupiedWeightGrams(Warehouse warehouse)
        => warehouse.Zones.SelectMany(z => z.Aisles).SelectMany(a => a.Racks).SelectMany(r => r.Bins).Sum(b => b.OccupiedWeightGrams);

    [UserMapping(Default = false)]
    private static long ComputeReservedWeightGrams(Warehouse warehouse)
        => warehouse.Zones.SelectMany(z => z.Aisles).SelectMany(a => a.Racks).SelectMany(r => r.Bins).Sum(b => b.ReservedWeightGrams);

    [UserMapping(Default = false)]
    private static long ComputeAvailableWeight(StorageBin bin)
        => bin.MaxWeightGrams - (bin.OccupiedWeightGrams + bin.ReservedWeightGrams);

    [UserMapping(Default = false)]
    private static long ComputeTotalVolume(StorageBin bin)
        => (long)bin.LengthCm * bin.WidthCm * bin.HeightCm;

    [UserMapping(Default = false)]
    private static long ComputeAvailableVolume(StorageBin bin)
        => ComputeTotalVolume(bin) - (bin.OccupiedVolumeCm3 + bin.ReservedVolumeCm3);

    [UserMapping(Default = false)]
    private static int ComputeAvailableQuantity(BinStockItem item)
        => item.Quantity - item.AllocatedQuantity;
}
```

## File: Finex.Application/Services/Catalog/CatalogService.cs
```csharp
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Catalog;
using Finex.Application.Mappings.Catalog;
using Finex.Domain.Entities;
using Finex.Domain.Entities.Catalog;
using Finex.Domain.ValueObjects.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Finex.Application.Services.Catalog;

public sealed class CatalogService(
    IFinexDbContext dbContext,
    ICategoryCatalogCache catalogCache,
    ILogger<CatalogService> logger) : ICatalogService
{
    private const int MaxTreeDepth = 20;
    private const int CteRecursionGuard = 100;

    private static readonly ActivitySource CatalogActivitySource = new("Finex.WMS.API");

    public async Task<Result<IReadOnlyList<CategoryFlatNodeDto>>> GetCategoriesAsync(
        bool includeInactive = false,
        int? parentCategoryId = null,
        int? level = null,
        string? search = null,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.GetCategories");
        activity?.SetTag("catalog.include_inactive", includeInactive);
        activity?.SetTag("catalog.parent_id", parentCategoryId);
        activity?.SetTag("catalog.level", level);
        activity?.SetTag("catalog.has_search", !string.IsNullOrWhiteSpace(search));

        var snapshot = await catalogCache.GetSnapshotAsync(ct);
        IEnumerable<CategorySnapshotNode> query = snapshot.ById.Values;

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        if (parentCategoryId.HasValue)
            query = query.Where(c => c.ParentCategoryId == parentCategoryId.Value);

        if (level.HasValue)
            query = query.Where(c => c.Level == level.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var items = query
            .OrderBy(c => c.Level)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryFlatNodeDto(
                c.Id,
                c.Code,
                c.Name,
                c.Description,
                c.Level,
                c.IsActive,
                c.ParentCategoryId))
            .ToList()
            .AsReadOnly();

        activity?.SetTag("catalog.results_count", items.Count);

        logger.LogDebug(
            "Retrieved {ResultCount} flat product categories (IncludeInactive: {IncludeInactive}, ParentId: {ParentId}, Level: {Level}).",
            items.Count,
            includeInactive,
            parentCategoryId,
            level);

        return Result.Success<IReadOnlyList<CategoryFlatNodeDto>>(items);
    }

    public async Task<Result<CategoryDetailsDto>> GetCategoryByCodeAsync(
        string code,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.GetCategoryByCode");

        if (string.IsNullOrWhiteSpace(code))
        {
            var error = Error.Validation("Catalog.InvalidCode", "Category code is required.");
            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            return error;
        }

        var normalizedCode = code.Trim().ToUpperInvariant();
        activity?.SetTag("catalog.category_code", normalizedCode);

        var snapshot = await catalogCache.GetSnapshotAsync(ct);

        if (!snapshot.IdByCode.TryGetValue(normalizedCode, out var id))
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with code '{normalizedCode}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category lookup failed ({ErrorCode}) for code {CategoryCode}.",
                error.Code,
                normalizedCode);

            return error;
        }

        activity?.SetTag("catalog.category_id", id);
        return await GetCategoryByIdAsync(id, ct);
    }

    public async Task<Result> DeleteCategoryAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.DeleteCategory");
        activity?.SetTag("catalog.category_id", id);

        var category = await dbContext.ProductCategories
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with ID '{id}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Category deletion failed ({ErrorCode}) for ID {CategoryId}.", error.Code, id);
            return error;
        }

        activity?.SetTag("catalog.category_code", category.Code);

        var hasAnyChildren = await dbContext.ProductCategories
            .AsNoTracking()
            .AnyAsync(c => c.ParentCategoryId == id, ct);

        if (hasAnyChildren)
        {
            var error = Error.Conflict(
                "Catalog.HasSubCategories",
                "Cannot delete this category because it has subcategories. Delete or move its subcategories first.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category deletion rejected ({ErrorCode}) for {CategoryId} ({CategoryCode}): subcategories exist.",
                error.Code,
                category.Id,
                category.Code);

            return error;
        }

        var hasAssignedProducts = await dbContext.Products
            .AsNoTracking()
            .AnyAsync(p => p.CategoryId == id, ct);

        if (hasAssignedProducts)
        {
            var error = Error.Conflict(
                "Catalog.HasAssignedProducts",
                "Cannot delete this category because products are assigned to it. Deactivate the category instead.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category deletion rejected ({ErrorCode}) for {CategoryId} ({CategoryCode}): assigned products exist.",
                error.Code,
                category.Id,
                category.Code);

            return error;
        }

        dbContext.ProductCategories.Remove(category);
        await dbContext.SaveChangesAsync(ct);
        await catalogCache.RefreshProactivelyAsync(ct);

        logger.LogInformation(
            "Deleted unused product category {CategoryId} ({CategoryCode}).",
            category.Id,
            category.Code);

        return Result.Success();
    }

    public async Task<Result<CategoryDetailsDto>> CreateCategoryAsync(
        CreateCategoryDto dto,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.CreateCategory");
        activity?.SetTag("catalog.parent_id", dto.ParentCategoryId);
        activity?.SetTag("catalog.is_root", dto.ParentCategoryId is null);

        if (string.IsNullOrWhiteSpace(dto.Code))
        {
            var error = Error.Validation("Catalog.InvalidCode", "Category code is required.");
            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            return error;
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            var error = Error.Validation("Catalog.InvalidName", "Category name is required.");
            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            return error;
        }

        var normalizedCode = dto.Code.Trim().ToUpperInvariant();
        var normalizedName = dto.Name.Trim();
        var normalizedDescription = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

        activity?.SetTag("catalog.category_code", normalizedCode);

        CategoryAttributeSchema? schema = null;
        if (dto.ParentCategoryId is null)
        {
            if (dto.Attributes is null || dto.Attributes.Count == 0)
            {
                var error = Error.Validation(
                    "Catalog.RootSchemaRequired",
                    "A root category must define at least one custom attribute in its schema.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                logger.LogWarning(
                    "Root category creation rejected ({ErrorCode}) for code {CategoryCode}: missing attribute schema.",
                    error.Code,
                    normalizedCode);

                return error;
            }

            var schemaResult = BuildValidatedSchema(dto.Attributes);
            if (schemaResult.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, schemaResult.Error.Code);
                logger.LogWarning(
                    "Category creation rejected ({ErrorCode}) for code {CategoryCode}: {Reason}",
                    schemaResult.Error.Code,
                    normalizedCode,
                    schemaResult.Error.Description);

                return schemaResult.Error;
            }

            schema = schemaResult.Value;
            activity?.SetTag("catalog.schema_attributes_count", schema.Attributes.Count);
        }
        else if (dto.Attributes is { Count: > 0 })
        {
            var error = Error.Validation(
                "Catalog.SubCategorySchemaForbidden",
                "Subcategories inherit their attribute schema from the root category and cannot define their own schema.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Subcategory creation rejected ({ErrorCode}) for code {CategoryCode} under parent {ParentId}: custom schema forbidden.",
                error.Code,
                normalizedCode,
                dto.ParentCategoryId);

            return error;
        }

        var codeExists = await dbContext.ProductCategories
            .AsNoTracking()
            .AnyAsync(c => c.Code == normalizedCode, ct);

        if (codeExists)
        {
            var error = Error.Conflict(
                "Catalog.DuplicateConflict",
                $"A category with code '{normalizedCode}' already exists.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category creation rejected ({ErrorCode}) due to duplicate code {CategoryCode}.",
                error.Code,
                normalizedCode);

            return error;
        }

        var level = 1;
        string? parentCode = null;
        string? parentName = null;

        if (dto.ParentCategoryId.HasValue)
        {
            var parent = await dbContext.ProductCategories
                .AsNoTracking()
                .Where(c => c.Id == dto.ParentCategoryId.Value)
                .Select(c => new { c.Id, c.Code, c.Name, c.Level, c.IsActive })
                .FirstOrDefaultAsync(ct);

            if (parent is null)
            {
                var error = Error.NotFound(
                    "Catalog.ParentNotFound",
                    $"Parent category with ID '{dto.ParentCategoryId.Value}' was not found.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                logger.LogWarning(
                    "Category creation rejected ({ErrorCode}) for code {CategoryCode}: parent {ParentId} not found.",
                    error.Code,
                    normalizedCode,
                    dto.ParentCategoryId.Value);

                return error;
            }

            if (!parent.IsActive)
            {
                var error = Error.Failure(
                    "Catalog.ParentInactive",
                    "Cannot create a subcategory under an inactive parent category.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                logger.LogWarning(
                    "Category creation rejected ({ErrorCode}) for code {CategoryCode}: target parent {ParentId} is inactive.",
                    error.Code,
                    normalizedCode,
                    parent.Id);

                return error;
            }

            if (parent.Level + 1 > MaxTreeDepth)
            {
                var error = Error.Validation(
                    "Catalog.HierarchyRuleViolation",
                    $"The requested category hierarchy exceeds the maximum depth limit of {MaxTreeDepth} levels.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                logger.LogWarning(
                    "Category creation rejected ({ErrorCode}) for code {CategoryCode}: hierarchy depth limit exceeded under parent {ParentId}.",
                    error.Code,
                    normalizedCode,
                    parent.Id);

                return error;
            }

            level = parent.Level + 1;
            parentCode = parent.Code;
            parentName = parent.Name;
        }

        var nameExistsAtSameLevel = await dbContext.ProductCategories
            .AsNoTracking()
            .AnyAsync(c => c.ParentCategoryId == dto.ParentCategoryId && c.Name == normalizedName, ct);

        if (nameExistsAtSameLevel)
        {
            var error = Error.Conflict(
                "Catalog.DuplicateConflict",
                "A category with this name already exists at the same hierarchy level.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category creation rejected ({ErrorCode}) due to duplicate name '{CategoryName}' under parent {ParentId}.",
                error.Code,
                normalizedName,
                dto.ParentCategoryId);

            return error;
        }

        var now = DateTimeOffset.UtcNow;
        var entity = new ProductCategory
        {
            Code = normalizedCode,
            Name = normalizedName,
            Description = normalizedDescription,
            ParentCategoryId = dto.ParentCategoryId,
            Level = level,
            IsActive = true,
            AttributeSchema = schema,
            CreatedAtUtc = now
        };

        dbContext.ProductCategories.Add(entity);

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Catalog.DuplicateConflict");
            logger.LogWarning(
                ex,
                "Database unique constraint conflict while creating category {CategoryCode}.",
                normalizedCode);

            return Error.Conflict(
                "Catalog.DuplicateConflict",
                "A category with this code or name already exists.");
        }

        activity?.SetTag("catalog.category_id", entity.Id);
        activity?.SetTag("catalog.level", entity.Level);

        await catalogCache.RefreshProactivelyAsync(ct);

        logger.LogInformation(
            "Created product category {CategoryId} ({CategoryCode}) at Level {Level} under Parent {ParentId} with {AttributeCount} schema attributes.",
            entity.Id,
            entity.Code,
            entity.Level,
            entity.ParentCategoryId,
            schema?.Attributes.Count ?? 0);

        var snapshot = await catalogCache.GetSnapshotAsync(ct);
        snapshot.EffectiveSchemaById.TryGetValue(entity.Id, out var effectiveSchema);

        return new CategoryDetailsDto(
            entity.Id,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.Level,
            entity.IsActive,
            entity.ParentCategoryId,
            parentCode,
            parentName,
            SubCategoriesCount: 0,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc)
        {
            OwnAttributes = MapSchemaToDtos(entity.AttributeSchema),
            EffectiveSchema = effectiveSchema
        };
    }

    public async Task<Result<IReadOnlyList<CategoryTreeNodeDto>>> GetCategoryTreeAsync(
        bool includeInactive = false,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.GetCategoryTree");
        activity?.SetTag("catalog.include_inactive", includeInactive);

        var snapshot = await catalogCache.GetSnapshotAsync(ct);
        var tree = includeInactive ? snapshot.AllTree : snapshot.ActiveTree;

        activity?.SetTag("catalog.root_nodes_count", tree.Count);

        return Result.Success(tree);
    }

    public async Task<Result<CategoryDetailsDto>> GetCategoryByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.GetCategoryById");
        activity?.SetTag("catalog.category_id", id);

        var dto = await dbContext.ProductCategories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectToDetailsDto()
            .FirstOrDefaultAsync(ct);

        if (dto is null)
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with ID '{id}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Product category {CategoryId} was not found.", id);
            return error;
        }

        activity?.SetTag("catalog.category_code", dto.Code);

        var snapshot = await catalogCache.GetSnapshotAsync(ct);
        IReadOnlyList<AttributeDefinitionDto>? ownAttributes = null;
        if (snapshot.ById.TryGetValue(id, out var cachedNode))
        {
            ownAttributes = MapSchemaToDtos(cachedNode.AttributeSchema);
        }

        snapshot.EffectiveSchemaById.TryGetValue(id, out var effectiveSchema);
        activity?.SetTag("catalog.has_effective_schema", effectiveSchema is not null);

        return dto with
        {
            OwnAttributes = ownAttributes,
            EffectiveSchema = effectiveSchema
        };
    }

    public async Task<Result<EffectiveCategorySchemaDto>> GetEffectiveSchemaAsync(
        int categoryId,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.GetEffectiveSchema");
        activity?.SetTag("catalog.category_id", categoryId);

        var snapshot = await catalogCache.GetSnapshotAsync(ct);

        if (!snapshot.ById.ContainsKey(categoryId))
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with ID '{categoryId}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Effective schema lookup failed ({ErrorCode}) for category {CategoryId}.", error.Code, categoryId);
            return error;
        }

        if (!snapshot.EffectiveSchemaById.TryGetValue(categoryId, out var effectiveSchema) || effectiveSchema is null)
        {
            var error = Error.Validation(
                "Catalog.MissingEffectiveSchema",
                $"No attribute schema could be resolved for category '{categoryId}'.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Category {CategoryId} has no resolvable root attribute schema ({ErrorCode}).", categoryId, error.Code);
            return error;
        }

        activity?.SetTag("catalog.source_root_id", effectiveSchema.SourceRootCategoryId);
        activity?.SetTag("catalog.attributes_count", effectiveSchema.Attributes.Count);

        return effectiveSchema;
    }

    public async Task<Result<CategoryDetailsDto>> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.UpdateCategory");
        activity?.SetTag("catalog.category_id", id);
        activity?.SetTag("catalog.force_breaking_changes", dto.ForceBreakingChanges);

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            var error = Error.Validation("Catalog.InvalidName", "Category name is required.");
            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            return error;
        }

        var category = await dbContext.ProductCategories
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with ID '{id}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Category update failed ({ErrorCode}) for ID {CategoryId}.", error.Code, id);
            return error;
        }

        activity?.SetTag("catalog.category_code", category.Code);

        if (!category.IsActive)
        {
            var error = Error.Failure(
                "Catalog.InactiveCategoryLocked",
                $"Category '{id}' is currently inactive and cannot be modified until it is activated.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category update rejected ({ErrorCode}) for inactive category {CategoryId} ({CategoryCode}).",
                error.Code,
                id,
                category.Code);

            return error;
        }

        var normalizedName = dto.Name.Trim();

        var duplicateName = await dbContext.ProductCategories
            .AsNoTracking()
            .AnyAsync(c =>
                c.Id != id &&
                c.ParentCategoryId == category.ParentCategoryId &&
                c.Name == normalizedName, ct);

        if (duplicateName)
        {
            var error = Error.Conflict(
                "Catalog.DuplicateConflict",
                "A category with this name already exists at the same hierarchy level.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category update rejected ({ErrorCode}) for {CategoryId} ({CategoryCode}) due to duplicate name under parent {ParentId}.",
                error.Code,
                id,
                category.Code,
                category.ParentCategoryId);

            return error;
        }

        if (category.ParentCategoryId is null)
        {
            if (dto.Attributes is null || dto.Attributes.Count == 0)
            {
                var error = Error.Validation(
                    "Catalog.RootSchemaRequired",
                    "A root category must define at least one custom attribute in its schema.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                return error;
            }

            var newSchemaResult = BuildValidatedSchema(dto.Attributes);
            if (newSchemaResult.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, newSchemaResult.Error.Code);
                logger.LogWarning(
                    "Category schema update rejected ({ErrorCode}) for {CategoryId} ({CategoryCode}): {Reason}",
                    newSchemaResult.Error.Code,
                    id,
                    category.Code,
                    newSchemaResult.Error.Description);

                return newSchemaResult.Error;
            }

            var newSchema = newSchemaResult.Value;
            activity?.SetTag("catalog.schema_attributes_count", newSchema.Attributes.Count);

            if (category.AttributeSchema is not null)
            {
                var subtree = await dbContext.GetCategorySubtreeAsync(id, CteRecursionGuard, ct);
                var subtreeIds = subtree.Select(c => c.Id).ToList();

                var compatibilityResult = await ValidateSchemaEvolutionAsync(
                    activity,
                    category.Id,
                    category.Code,
                    category.AttributeSchema,
                    newSchema,
                    subtreeIds,
                    dto.ForceBreakingChanges,
                    ct);

                if (compatibilityResult.IsFailure)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, compatibilityResult.Error.Code);
                    return compatibilityResult.Error;
                }
            }

            category.AttributeSchema = newSchema;
        }
        else if (dto.Attributes is { Count: > 0 })
        {
            var error = Error.Validation(
                "Catalog.SubCategorySchemaForbidden",
                "Subcategories inherit their attribute schema from the root category and cannot define their own schema.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            return error;
        }

        category.Name = normalizedName;
        category.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        category.UpdatedAtUtc = DateTimeOffset.UtcNow;

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Catalog.DuplicateConflict");
            logger.LogWarning(
                ex,
                "Database unique constraint conflict while updating category {CategoryId} ({CategoryCode}).",
                id,
                category.Code);

            return Error.Conflict(
                "Catalog.DuplicateConflict",
                "A category with this name already exists at the same hierarchy level.");
        }

        await catalogCache.RefreshProactivelyAsync(ct);

        logger.LogInformation(
            "Updated product category {CategoryId} ({CategoryCode}) (ForceBreakingChanges: {ForceBreakingChanges}).",
            category.Id,
            category.Code,
            dto.ForceBreakingChanges);

        return await GetCategoryByIdAsync(id, ct);
    }

    public async Task<Result<CategoryDetailsDto>> MoveCategoryAsync(
        int id,
        MoveCategoryDto dto,
        CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.MoveCategory");
        activity?.SetTag("catalog.category_id", id);
        activity?.SetTag("catalog.new_parent_id", dto.NewParentCategoryId);

        var newParentCategoryId = dto.NewParentCategoryId;

        if (newParentCategoryId == id)
        {
            var error = Error.Conflict(
                "Catalog.InvalidHierarchy",
                "A category cannot be assigned as its own parent.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Category move rejected ({ErrorCode}) for {CategoryId}: self-parent assignment attempted.",
                error.Code,
                id);

            return error;
        }

        var newLevel = 1;
        string? newParentCode = null;
        string? newParentName = null;
        int? newRootId = null;

        if (newParentCategoryId.HasValue)
        {
            var ancestors = await dbContext.GetCategoryAncestorsAsync(
                newParentCategoryId.Value,
                CteRecursionGuard,
                ct);

            var newParent = ancestors.FirstOrDefault(a => a.Id == newParentCategoryId.Value);

            if (newParent is null || !newParent.IsActive)
            {
                var error = Error.Conflict(
                    "Catalog.InvalidHierarchy",
                    "The target parent category does not exist or is currently inactive.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                logger.LogWarning(
                    "Category move rejected ({ErrorCode}) for {CategoryId}: target parent {NewParentId} is missing or inactive.",
                    error.Code,
                    id,
                    newParentCategoryId.Value);

                return error;
            }

            if (ancestors.Any(a => a.Id == id))
            {
                var error = Error.Conflict(
                    "Catalog.InvalidHierarchy",
                    "Circular hierarchy detected: a category cannot be moved under one of its descendants.");

                activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                logger.LogWarning(
                    "Category move rejected ({ErrorCode}) for {CategoryId}: circular hierarchy detected via parent {NewParentId}.",
                    error.Code,
                    id,
                    newParentCategoryId.Value);

                return error;
            }

            newLevel = newParent.Level + 1;
            newParentCode = newParent.Code;
            newParentName = newParent.Name;
            newRootId = ancestors.FirstOrDefault(a => a.ParentCategoryId is null)?.Id;
        }

        CategoryDetailsDto? movedDetails = null;
        Error? domainError = null;
        var descendantsUpdated = 0;

        await dbContext.ExecuteInTransactionAsync(async token =>
        {
            var subtreeEntities = await dbContext.GetCategorySubtreeAsync(
                id,
                CteRecursionGuard,
                token);

            var targetEntity = subtreeEntities.FirstOrDefault(c => c.Id == id);
            if (targetEntity is null)
            {
                domainError = Error.NotFound(
                    "Catalog.CategoryNotFound",
                    $"Product category with ID '{id}' was not found.");
                return;
            }

            activity?.SetTag("catalog.category_code", targetEntity.Code);
            activity?.SetTag("catalog.old_level", targetEntity.Level);

            if (!targetEntity.IsActive)
            {
                domainError = Error.Failure(
                    "Catalog.InactiveCategoryLocked",
                    $"Category '{id}' is currently inactive and cannot be moved until it is activated.");
                return;
            }

            if (targetEntity.ParentCategoryId is null && newParentCategoryId.HasValue)
            {
                domainError = Error.Conflict(
                    "Catalog.InvalidHierarchy",
                    "A root category owns an attribute schema and cannot be moved under another category.");
                return;
            }

            if (targetEntity.ParentCategoryId.HasValue && newParentCategoryId is null)
            {
                domainError = Error.Conflict(
                    "Catalog.InvalidHierarchy",
                    "A subcategory cannot be promoted to a root category without defining a root attribute schema.");
                return;
            }

            var directChildrenCount = subtreeEntities.Count(c => c.ParentCategoryId == id);

            if (targetEntity.ParentCategoryId == newParentCategoryId)
            {
                movedDetails = new CategoryDetailsDto(
                    targetEntity.Id,
                    targetEntity.Code,
                    targetEntity.Name,
                    targetEntity.Description,
                    targetEntity.Level,
                    targetEntity.IsActive,
                    targetEntity.ParentCategoryId,
                    newParentCode,
                    newParentName,
                    directChildrenCount,
                    targetEntity.CreatedAtUtc,
                    targetEntity.UpdatedAtUtc);
                return;
            }

            if (targetEntity.ParentCategoryId.HasValue && newRootId.HasValue)
            {
                var currentAncestors = await dbContext.GetCategoryAncestorsAsync(id, CteRecursionGuard, token);
                var currentRootId = currentAncestors.FirstOrDefault(a => a.ParentCategoryId is null)?.Id;

                if (currentRootId != newRootId)
                {
                    var subtreeIds = subtreeEntities.Select(c => c.Id).ToList();
                    var hasProducts = await dbContext.Products
                        .AsNoTracking()
                        .AnyAsync(p => subtreeIds.Contains(p.CategoryId), token);

                    if (hasProducts)
                    {
                        domainError = Error.Conflict(
                            "Catalog.SchemaInheritanceConflict",
                            "Cannot move this subcategory to a different root category because products are already assigned under it.");
                        return;
                    }
                }
            }

            var nameConflict = await dbContext.ProductCategories
                .AsNoTracking()
                .AnyAsync(c =>
                    c.Id != id &&
                    c.ParentCategoryId == newParentCategoryId &&
                    c.Name == targetEntity.Name, token);

            if (nameConflict)
            {
                domainError = Error.Conflict(
                    "Catalog.DuplicateConflict",
                    "A category with this name already exists at the target hierarchy level.");
                return;
            }

            var levelDelta = newLevel - targetEntity.Level;
            if (levelDelta > 0)
            {
                var maxSubtreeLevel = subtreeEntities.Max(c => c.Level);
                if (maxSubtreeLevel + levelDelta > MaxTreeDepth)
                {
                    domainError = Error.Validation(
                        "Catalog.HierarchyRuleViolation",
                        $"Moving this category would exceed the maximum hierarchy depth limit of {MaxTreeDepth} levels.");
                    return;
                }
            }

            var now = DateTimeOffset.UtcNow;
            targetEntity.ParentCategoryId = newParentCategoryId;
            targetEntity.Level = newLevel;
            targetEntity.UpdatedAtUtc = now;

            if (levelDelta != 0)
            {
                foreach (var descendant in subtreeEntities.Where(c => c.Id != id))
                {
                    descendant.Level += levelDelta;
                    descendant.UpdatedAtUtc = now;
                    descendantsUpdated++;
                }
            }

            try
            {
                await dbContext.SaveChangesAsync(token);
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                logger.LogWarning(ex, "Database constraint conflict while moving category {CategoryId}.", id);
                domainError = Error.Conflict(
                    "Catalog.DuplicateConflict",
                    "A category with this name already exists at the target hierarchy level.");
                return;
            }

            movedDetails = new CategoryDetailsDto(
                targetEntity.Id,
                targetEntity.Code,
                targetEntity.Name,
                targetEntity.Description,
                targetEntity.Level,
                targetEntity.IsActive,
                targetEntity.ParentCategoryId,
                newParentCode,
                newParentName,
                directChildrenCount,
                targetEntity.CreatedAtUtc,
                targetEntity.UpdatedAtUtc);
        }, ct);

        if (domainError is not null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, domainError.Code);
            logger.LogWarning(
                "Category move rejected ({ErrorCode}) for {CategoryId} to parent {NewParentId}: {Reason}",
                domainError.Code,
                id,
                newParentCategoryId,
                domainError.Description);

            return domainError;
        }

        activity?.SetTag("catalog.new_level", newLevel);
        activity?.SetTag("catalog.affected_descendants_count", descendantsUpdated);

        await catalogCache.RefreshProactivelyAsync(ct);

        var snapshot = await catalogCache.GetSnapshotAsync(ct);
        snapshot.EffectiveSchemaById.TryGetValue(id, out var effectiveSchema);

        logger.LogInformation(
            "Moved category {CategoryId} ({CategoryCode}) to parent {NewParentId} at Level {NewLevel} ({DescendantsUpdated} descendants shifted).",
            id,
            movedDetails!.Code,
            newParentCategoryId,
            newLevel,
            descendantsUpdated);

        return movedDetails with
        {
            OwnAttributes = snapshot.ById.TryGetValue(id, out var node)
                ? MapSchemaToDtos(node.AttributeSchema)
                : null,
            EffectiveSchema = effectiveSchema
        };
    }

    public async Task<Result> DeactivateCategoryAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.DeactivateCategory");
        activity?.SetTag("catalog.category_id", id);

        var category = await dbContext.ProductCategories
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with ID '{id}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Category deactivation failed ({ErrorCode}) for ID {CategoryId}.", error.Code, id);
            return error;
        }

        activity?.SetTag("catalog.category_code", category.Code);

        if (!category.IsActive)
            return Result.Success();

        var hasActiveChildren = await dbContext.ProductCategories
            .AsNoTracking()
            .AnyAsync(c => c.ParentCategoryId == id && c.IsActive, ct);

        if (hasActiveChildren)
        {
            var error = Error.Conflict(
                "Catalog.HasActiveSubCategories",
                "Cannot deactivate this category while it still has active subcategories.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Deactivation blocked ({ErrorCode}) for category {CategoryId} ({CategoryCode}): active subcategories exist.",
                error.Code,
                category.Id,
                category.Code);

            return error;
        }

        var hasAssignedProducts = await dbContext.Products
            .AsNoTracking()
            .AnyAsync(p => p.CategoryId == id, ct);

        if (hasAssignedProducts)
        {
            var error = Error.Conflict(
                "Catalog.HasAssignedProducts",
                "Cannot deactivate this category while products are still assigned to it.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Deactivation blocked ({ErrorCode}) for category {CategoryId} ({CategoryCode}): assigned products exist.",
                error.Code,
                category.Id,
                category.Code);

            return error;
        }

        category.IsActive = false;
        category.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(ct);
        await catalogCache.RefreshProactivelyAsync(ct);

        logger.LogInformation("Deactivated product category {CategoryId} ({CategoryCode}).", category.Id, category.Code);

        return Result.Success();
    }

    public async Task<Result> ActivateCategoryAsync(int id, CancellationToken ct = default)
    {
        using var activity = StartActivity("CatalogService.ActivateCategory");
        activity?.SetTag("catalog.category_id", id);

        var category = await dbContext.ProductCategories
            .Include(c => c.ParentCategory)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
        {
            var error = Error.NotFound(
                "Catalog.CategoryNotFound",
                $"Product category with ID '{id}' was not found.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning("Category activation failed ({ErrorCode}) for ID {CategoryId}.", error.Code, id);
            return error;
        }

        activity?.SetTag("catalog.category_code", category.Code);
        activity?.SetTag("catalog.parent_id", category.ParentCategoryId);

        if (category.IsActive)
            return Result.Success();

        if (category.ParentCategory is not null && !category.ParentCategory.IsActive)
        {
            var error = Error.Conflict(
                "Catalog.ParentInactive",
                "Cannot activate a subcategory while its parent category is inactive.");

            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            logger.LogWarning(
                "Activation blocked ({ErrorCode}) for category {CategoryId} ({CategoryCode}): parent {ParentId} is inactive.",
                error.Code,
                category.Id,
                category.Code,
                category.ParentCategory.Id);

            return error;
        }

        category.IsActive = true;
        category.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(ct);
        await catalogCache.RefreshProactivelyAsync(ct);

        logger.LogInformation("Activated product category {CategoryId} ({CategoryCode}).", category.Id, category.Code);

        return Result.Success();
    }

    private static Result<CategoryAttributeSchema> BuildValidatedSchema(
        IReadOnlyList<AttributeDefinitionDto> attributeDtos)
    {
        try
        {
            var definitions = attributeDtos
                .Select(a => new CategoryAttributeDefinition(
                    a.Key,
                    a.Label,
                    a.DataType,
                    a.IsRequired,
                    a.Unit,
                    a.AllowedValues))
                .ToList();

            return new CategoryAttributeSchema(definitions);
        }
        catch (ArgumentException ex)
        {
            return Error.Validation("Catalog.InvalidSchema", ex.Message);
        }
    }

    private async Task<Result> ValidateSchemaEvolutionAsync(
        Activity? activity,
        int categoryId,
        string categoryCode,
        CategoryAttributeSchema existingSchema,
        CategoryAttributeSchema newSchema,
        IReadOnlyCollection<int> subtreeIds,
        bool forceBreakingChanges,
        CancellationToken ct)
    {
        var oldByKey = existingSchema.Attributes.ToDictionary(
            a => a.Key,
            StringComparer.OrdinalIgnoreCase);

        var newByKey = newSchema.Attributes.ToDictionary(
            a => a.Key,
            StringComparer.OrdinalIgnoreCase);

        var breakingReasons = new List<string>();

        foreach (var oldAttr in existingSchema.Attributes)
        {
            if (!newByKey.TryGetValue(oldAttr.Key, out var newAttr))
            {
                var affectedCount = await dbContext.CountProductsWithAttributeKeyAsync(
                    subtreeIds,
                    oldAttr.Key,
                    ct);

                if (affectedCount > 0)
                {
                    breakingReasons.Add(
                        $"Attribute '{oldAttr.Key}' is currently populated on {affectedCount} product(s).");
                }

                continue;
            }

            if (newAttr.DataType != oldAttr.DataType)
            {
                var affectedCount = await dbContext.CountProductsWithAttributeKeyAsync(
                    subtreeIds,
                    oldAttr.Key,
                    ct);

                if (affectedCount > 0)
                {
                    breakingReasons.Add(
                        $"Changing data type of '{oldAttr.Key}' from '{oldAttr.DataType}' to '{newAttr.DataType}' affects {affectedCount} existing product(s).");
                }
            }

            if (!oldAttr.IsRequired && newAttr.IsRequired)
            {
                var totalProducts = await dbContext.Products
                    .AsNoTracking()
                    .CountAsync(p => subtreeIds.Contains(p.CategoryId), ct);

                var populatedCount = await dbContext.CountProductsWithAttributeKeyAsync(
                    subtreeIds,
                    oldAttr.Key,
                    ct);

                var missingCount = totalProducts - populatedCount;
                if (missingCount > 0)
                {
                    breakingReasons.Add(
                        $"Making '{oldAttr.Key}' required leaves {missingCount} existing product(s) without a value.");
                }
            }

            if (oldAttr.AllowedValues is { Count: > 0 } && newAttr.AllowedValues is { Count: > 0 })
            {
                var newAllowedSet = new HashSet<string>(newAttr.AllowedValues, StringComparer.OrdinalIgnoreCase);
                foreach (var removedValue in oldAttr.AllowedValues.Where(v => !newAllowedSet.Contains(v)))
                {
                    var affectedCount = await dbContext.CountProductsWithAttributeValueAsync(
                        subtreeIds,
                        oldAttr.Key,
                        removedValue,
                        ct);

                    if (affectedCount > 0)
                    {
                        breakingReasons.Add(
                            $"Allowed value '{removedValue}' on '{oldAttr.Key}' is used by {affectedCount} existing product(s).");
                    }
                }
            }
        }

        foreach (var newAttr in newSchema.Attributes.Where(a => !oldByKey.ContainsKey(a.Key)))
        {
            if (newAttr.IsRequired)
            {
                var existingProductsCount = await dbContext.Products
                    .AsNoTracking()
                    .CountAsync(p => subtreeIds.Contains(p.CategoryId), ct);

                if (existingProductsCount > 0)
                {
                    breakingReasons.Add(
                        $"New required attribute '{newAttr.Key}' will not be present on {existingProductsCount} existing product(s).");
                }
            }
        }

        if (breakingReasons.Count == 0)
            return Result.Success();

        activity?.AddEvent(new ActivityEvent(
            "Breaking schema changes detected",
            tags: new ActivityTagsCollection
            {
                { "catalog.breaking_reasons_count", breakingReasons.Count },
                { "catalog.force_breaking_changes", forceBreakingChanges }
            }));

        if (!forceBreakingChanges)
        {
            logger.LogWarning(
                "Breaking schema update blocked ({ErrorCode}) for category {CategoryId} ({CategoryCode}): {Reasons}",
                "Catalog.SchemaBreakingChange",
                categoryId,
                categoryCode,
                string.Join(" | ", breakingReasons));

            return Error.Conflict(
                "Catalog.SchemaBreakingChange",
                $"{string.Join(" ", breakingReasons)} Set 'forceBreakingChanges = true' to confirm and apply this schema update intentionally.");
        }

        logger.LogWarning(
            "Manager forced breaking schema changes on category {CategoryId} ({CategoryCode}): {Reasons}",
            categoryId,
            categoryCode,
            string.Join(" | ", breakingReasons));

        return Result.Success();
    }

    private static IReadOnlyList<AttributeDefinitionDto>? MapSchemaToDtos(CategoryAttributeSchema? schema)
    {
        if (schema is null)
            return null;

        return schema.Attributes
            .Select(a => new AttributeDefinitionDto(
                a.Key,
                a.Label,
                a.DataType,
                a.IsRequired,
                a.Unit,
                a.AllowedValues))
            .ToList()
            .AsReadOnly();
    }

    private static Activity? StartActivity(string operationName)
        => Activity.Current?.Source.StartActivity(operationName, ActivityKind.Internal)
           ?? CatalogActivitySource.StartActivity(operationName, ActivityKind.Internal);

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        => ex.InnerException is SqlException { Number: 2601 or 2627 };
}
```

## File: Finex.Application/Services/Catalog/CategoryCatalogCache.cs
```csharp
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using ZiggyCreatures.Caching.Fusion;

namespace Finex.Application.Services.Catalog;

public sealed class CategoryCatalogCache(
    IFusionCache cache,
    IServiceScopeFactory scopeFactory,
    ILogger<CategoryCatalogCache> logger) : ICategoryCatalogCache, IDisposable
{
    private const string SnapshotCacheKey = "catalog:categories:snapshot:v1";

    private static readonly ActivitySource CatalogActivitySource = new("Finex.WMS.API");

    private static readonly FusionCacheEntryOptions CacheOptions = new FusionCacheEntryOptions()
        .SetDuration(TimeSpan.FromHours(24))
        .SetEagerRefresh(0.8f)
        .SetFailSafe(
            isEnabled: true,
            maxDuration: TimeSpan.FromDays(7),
            throttleDuration: TimeSpan.FromSeconds(30))
        .SetFactoryTimeouts(
            softTimeout: TimeSpan.FromMilliseconds(500),
            hardTimeout: TimeSpan.FromSeconds(5));

    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public async ValueTask<CategoryCatalogSnapshot> GetSnapshotAsync(CancellationToken ct = default)
    {
        using var activity = StartActivity("CategoryCatalogCache.GetSnapshot");
        activity?.SetTag("cache.key", SnapshotCacheKey);

        var dbQueried = false;
        var sw = Stopwatch.StartNew();

        var snapshot = await cache.GetOrSetAsync<CategoryCatalogSnapshot>(
            SnapshotCacheKey,
            async (_, token) =>
            {
                dbQueried = true;
                activity?.AddEvent(new ActivityEvent("Cache miss: querying SQL Server for category catalog snapshot"));
                return await LoadSnapshotFromDatabaseAsync(token);
            },
            CacheOptions,
            token: ct);

        sw.Stop();

        activity?.SetTag("cache.hit", !dbQueried);
        activity?.SetTag("catalog.cached_categories_count", snapshot.ById.Count);

        if (dbQueried)
        {
            logger.LogInformation(
                "Loaded category catalog snapshot ({CategoryCount} categories) into FusionCache under {CacheKey} in {ElapsedMs} ms.",
                snapshot.ById.Count,
                SnapshotCacheKey,
                sw.ElapsedMilliseconds);
        }
        else
        {
            logger.LogDebug(
                "Category catalog cache hit for {CacheKey} ({CategoryCount} categories) in {ElapsedMs:F3} ms.",
                SnapshotCacheKey,
                snapshot.ById.Count,
                sw.Elapsed.TotalMilliseconds);
        }

        return snapshot;
    }

    public async Task RefreshProactivelyAsync(CancellationToken ct = default)
    {
        using var activity = StartActivity("CategoryCatalogCache.RefreshProactively");
        activity?.SetTag("cache.key", SnapshotCacheKey);

        var sw = Stopwatch.StartNew();

        await _refreshLock.WaitAsync(ct);
        try
        {
            activity?.AddEvent(new ActivityEvent("Evicting stale category catalog snapshot from cache"));
            await cache.RemoveAsync(SnapshotCacheKey, token: ct);

            var freshSnapshot = await LoadSnapshotFromDatabaseAsync(ct);
            await cache.SetAsync(SnapshotCacheKey, freshSnapshot, CacheOptions, token: ct);

            sw.Stop();

            activity?.SetTag("catalog.cached_categories_count", freshSnapshot.ById.Count);
            activity?.SetTag("cache.refresh_duration_ms", sw.ElapsedMilliseconds);

            logger.LogInformation(
                "Proactively refreshed category catalog cache {CacheKey} with {CategoryCount} categories in {ElapsedMs} ms.",
                SnapshotCacheKey,
                freshSnapshot.ById.Count,
                sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            sw.Stop();
            activity?.SetStatus(ActivityStatusCode.Error, ex.GetType().Name);
            activity?.AddEvent(new ActivityEvent("Proactive cache refresh failed; cache evicted for lazy reload"));

            logger.LogWarning(
                ex,
                "Proactive category cache refresh failed for {CacheKey} after {ElapsedMs} ms; cache evicted and will lazy-reload on next read.",
                SnapshotCacheKey,
                sw.ElapsedMilliseconds);
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task<CategoryCatalogSnapshot> LoadSnapshotFromDatabaseAsync(CancellationToken ct)
    {
        using var activity = StartActivity("CategoryCatalogCache.LoadSnapshotFromDatabase");
        var sw = Stopwatch.StartNew();

        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IFinexDbContext>();

        var nodes = await dbContext.ProductCategories
            .AsNoTracking()
            .OrderBy(c => c.Level)
            .ThenBy(c => c.Name)
            .Select(c => new CategorySnapshotNode(
                c.Id,
                c.Code,
                c.Name,
                c.Description,
                c.Level,
                c.IsActive,
                c.ParentCategoryId,
                c.AttributeSchema))
            .ToListAsync(ct);

        var snapshot = CategoryCatalogSnapshot.Create(nodes);
        sw.Stop();

        activity?.SetTag("catalog.loaded_nodes_count", nodes.Count);
        activity?.SetTag("db.query_duration_ms", sw.ElapsedMilliseconds);

        return snapshot;
    }

    private static Activity? StartActivity(string operationName)
        => Activity.Current?.Source.StartActivity(operationName, ActivityKind.Internal)
           ?? CatalogActivitySource.StartActivity(operationName, ActivityKind.Internal);

    public void Dispose()
    {
        _refreshLock.Dispose();
    }
}
```

## File: Finex.Application/Services/Catalog/CategoryCatalogSnapshot.cs
```csharp
using Finex.Application.DTOs.Catalog;
using System.Collections.Frozen;

namespace Finex.Application.Services.Catalog
{
    public sealed class CategoryCatalogSnapshot
    {
        public static readonly CategoryCatalogSnapshot Empty = Create([]);

        public DateTimeOffset BuiltAtUtc { get; }
        public FrozenDictionary<int, CategorySnapshotNode> ById { get; }
        public FrozenDictionary<string, int> IdByCode { get; }
        public FrozenDictionary<int, EffectiveCategorySchemaDto?> EffectiveSchemaById { get; }
        public IReadOnlyList<CategoryTreeNodeDto> ActiveTree { get; }
        public IReadOnlyList<CategoryTreeNodeDto> AllTree { get; }

        private CategoryCatalogSnapshot(
            DateTimeOffset builtAtUtc,
            FrozenDictionary<int, CategorySnapshotNode> byId,
            FrozenDictionary<string, int> idByCode,
            FrozenDictionary<int, EffectiveCategorySchemaDto?> effectiveSchemaById,
            IReadOnlyList<CategoryTreeNodeDto> activeTree,
            IReadOnlyList<CategoryTreeNodeDto> allTree)
        {
            BuiltAtUtc = builtAtUtc;
            ById = byId;
            IdByCode = idByCode;
            EffectiveSchemaById = effectiveSchemaById;
            ActiveTree = activeTree;
            AllTree = allTree;
        }

        public static CategoryCatalogSnapshot Create(IReadOnlyList<CategorySnapshotNode> nodes)
        {
            var now = DateTimeOffset.UtcNow;

            if (nodes.Count == 0)
            {
                return new CategoryCatalogSnapshot(
                    now,
                    FrozenDictionary<int, CategorySnapshotNode>.Empty,
                    FrozenDictionary<string, int>.Empty,
                    FrozenDictionary<int, EffectiveCategorySchemaDto?>.Empty,
                    [],
                    []);
            }

            var byIdDict = new Dictionary<int, CategorySnapshotNode>(nodes.Count);
            var idByCodeDict = new Dictionary<string, int>(nodes.Count, StringComparer.OrdinalIgnoreCase);

            foreach (var node in nodes)
            {
                byIdDict[node.Id] = node;
                idByCodeDict[node.Code] = node.Id;
            }

            var byId = byIdDict.ToFrozenDictionary();
            var idByCode = idByCodeDict.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
            var effectiveSchemas = BuildEffectiveSchemas(nodes, byId);
            var activeTree = BuildTree(nodes, includeInactive: false);
            var allTree = BuildTree(nodes, includeInactive: true);

            return new CategoryCatalogSnapshot(
                now,
                byId,
                idByCode,
                effectiveSchemas,
                activeTree,
                allTree);
        }

        private static FrozenDictionary<int, EffectiveCategorySchemaDto?> BuildEffectiveSchemas(
            IReadOnlyList<CategorySnapshotNode> nodes,
            FrozenDictionary<int, CategorySnapshotNode> byId)
        {
            var mappedAttributesByOwnerId = new Dictionary<int, IReadOnlyList<AttributeDefinitionDto>>();
            foreach (var node in nodes)
            {
                if (node.AttributeSchema is not null)
                {
                    mappedAttributesByOwnerId[node.Id] = node.AttributeSchema.Attributes
                        .Select(a => new AttributeDefinitionDto(
                            a.Key,
                            a.Label,
                            a.DataType,
                            a.IsRequired,
                            a.Unit,
                            a.AllowedValues))
                        .ToList()
                        .AsReadOnly();
                }
            }

            var result = new Dictionary<int, EffectiveCategorySchemaDto?>(nodes.Count);

            foreach (var node in nodes)
            {
                CategorySnapshotNode? schemaOwner = null;
                var current = node;
                var visited = new HashSet<int>();

                while (current is not null && visited.Add(current.Id))
                {
                    if (current.AttributeSchema is not null)
                    {
                        schemaOwner = current;
                        break;
                    }

                    current = current.ParentCategoryId.HasValue &&
                              byId.TryGetValue(current.ParentCategoryId.Value, out var parent)
                        ? parent
                        : null;
                }

                result[node.Id] = schemaOwner is not null &&
                                  mappedAttributesByOwnerId.TryGetValue(schemaOwner.Id, out var attrs)
                    ? new EffectiveCategorySchemaDto(
                        CategoryId: node.Id,
                        CategoryCode: node.Code,
                        CategoryName: node.Name,
                        SourceRootCategoryId: schemaOwner.Id,
                        SourceRootCategoryCode: schemaOwner.Code,
                        SourceRootCategoryName: schemaOwner.Name,
                        Attributes: attrs)
                    : null;
            }

            return result.ToFrozenDictionary();
        }

        private static IReadOnlyList<CategoryTreeNodeDto> BuildTree(
            IReadOnlyList<CategorySnapshotNode> nodes,
            bool includeInactive)
        {
            var filtered = includeInactive
                ? nodes
                : nodes.Where(n => n.IsActive).ToList();

            if (filtered.Count == 0)
                return [];

            var builders = new Dictionary<int, MutableNode>(filtered.Count);
            var roots = new List<MutableNode>();

            foreach (var node in filtered)
            {
                builders[node.Id] = new MutableNode(node);
            }

            foreach (var node in filtered)
            {
                var current = builders[node.Id];

                if (node.ParentCategoryId is null)
                {
                    roots.Add(current);
                }
                else if (builders.TryGetValue(node.ParentCategoryId.Value, out var parentBuilder))
                {
                    parentBuilder.Children.Add(current);
                }
            }

            return roots.Select(ToDto).ToList().AsReadOnly();
        }

        private static CategoryTreeNodeDto ToDto(MutableNode node)
        {
            var children = node.Children.Count == 0
                ? (IReadOnlyList<CategoryTreeNodeDto>)[]
                : node.Children.Select(ToDto).ToList().AsReadOnly();

            return new CategoryTreeNodeDto(
                node.Data.Id,
                node.Data.Code,
                node.Data.Name,
                node.Data.Description,
                node.Data.Level,
                node.Data.IsActive,
                node.Data.ParentCategoryId,
                children)
            {
                HasOwnSchema = node.Data.AttributeSchema is not null
            };
        }

        private sealed class MutableNode(CategorySnapshotNode data)
        {
            public CategorySnapshotNode Data { get; } = data;
            public List<MutableNode> Children { get; } = [];
        }
    }
}
```

## File: Finex.Application/Services/Catalog/CategorySnapshotNode.cs
```csharp
using Finex.Domain.ValueObjects.Catalog;

namespace Finex.Application.Services.Catalog
{
    public sealed record CategorySnapshotNode(
     int Id,
     string Code,
     string Name,
     string? Description,
     int Level,
     bool IsActive,
     int? ParentCategoryId,
     CategoryAttributeSchema? AttributeSchema);
}
```

## File: Finex.Application/Services/Production/ProductionShiftService.cs
```csharp
using Finex.Application.Common.Models;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Production;
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Production;
using Finex.Application.Mappings;
using Finex.Domain.Enums.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using ZiggyCreatures.Caching.Fusion;

namespace Finex.Application.Services.Production;

public sealed class ProductionShiftService(
    IFinexDbContext dbContext,
    IFusionCache fusionCache,
    ILogger<ProductionShiftService> logger) : IProductionShiftService
{
    private const string ReportsCacheTag = "production:reports";

    public async Task<Result<int>> IngestShiftReportAsync(
        ShiftProductionReportDto dto,
        CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity(
            "ProductionShiftService.IngestShiftReport",
            ActivityKind.Internal);

        activity?.SetTag("production.plant_code", dto.PlantCode);
        activity?.SetTag("production.line_code", dto.LineCode);
        activity?.SetTag("production.shift_code", dto.ShiftCode);
        activity?.SetTag("production.date", dto.ProductionDate.ToString("yyyy-MM-dd"));

        var seenSscc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in dto.ProducedLines)
        {
            foreach (var container in line.Containers)
            {
                if (!seenSscc.Add(container.SsccBarcode.Trim()))
                {
                    var error = Error.Validation(
                        "ProductionShift.DuplicateSsccInReport",
                        $"SSCC barcode '{container.SsccBarcode}' is duplicated within the shift report.");

                    activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                    logger.LogWarning(
                        "Shift report ingestion rejected ({ErrorCode}) for {Plant}/{Line}/{Shift} on {Date}: duplicate SSCC '{SsccBarcode}'.",
                        error.Code,
                        dto.PlantCode,
                        dto.LineCode,
                        dto.ShiftCode,
                        dto.ProductionDate,
                        container.SsccBarcode);

                    return error;
                }

                foreach (var child in container.ChildContainers)
                {
                    if (!seenSscc.Add(child.SsccBarcode.Trim()))
                    {
                        var error = Error.Validation(
                            "ProductionShift.DuplicateSsccInReport",
                            $"SSCC barcode '{child.SsccBarcode}' is duplicated within the shift report.");

                        activity?.SetStatus(ActivityStatusCode.Error, error.Code);
                        logger.LogWarning(
                            "Shift report ingestion rejected ({ErrorCode}) for {Plant}/{Line}/{Shift} on {Date}: duplicate SSCC '{SsccBarcode}'.",
                            error.Code,
                            dto.PlantCode,
                            dto.LineCode,
                            dto.ShiftCode,
                            dto.ProductionDate,
                            child.SsccBarcode);

                        return error;
                    }
                }
            }
        }

        activity?.SetTag("production.total_sscc_count", seenSscc.Count);

        try
        {
            var txResult = await dbContext.ExecuteInTransactionAsync<Result<int>>(async ct =>
            {
                var existingReports = await dbContext.ShiftProductionReports
                    .Where(r =>
                        r.PlantCode == dto.PlantCode &&
                        r.LineCode == dto.LineCode &&
                        r.ShiftCode == dto.ShiftCode &&
                        r.ProductionDate == dto.ProductionDate)
                    .OrderByDescending(r => r.RevisionNumber)
                    .ToListAsync(ct);

                if (existingReports.Any(r => r.Status == ShiftReportStatus.Approved))
                {
                    return Error.Conflict(
                        "ProductionShift.AlreadyApproved",
                        $"Shift report for {dto.PlantCode}/{dto.LineCode}/{dto.ShiftCode} on {dto.ProductionDate:yyyy-MM-dd} is already approved and locked.");
                }

                if (existingReports.Any(r => r.Status == ShiftReportStatus.PendingReview))
                {
                    return Error.Conflict(
                        "ProductionShift.DuplicatePendingReport",
                        $"An active shift report for {dto.PlantCode}/{dto.LineCode}/{dto.ShiftCode} on {dto.ProductionDate:yyyy-MM-dd} is already pending manager review.");
                }

                var latestRejected = existingReports.FirstOrDefault(r => r.Status == ShiftReportStatus.Rejected);
                var nextRevision = latestRejected is null ? 1 : latestRejected.RevisionNumber + 1;

                var report = dto.ToEntity();
                report.RevisionNumber = nextRevision;

                dbContext.ShiftProductionReports.Add(report);
                await dbContext.SaveChangesAsync(ct);

                if (latestRejected is not null)
                {
                    latestRejected.SupersededByReportId = report.Id;
                    await dbContext.SaveChangesAsync(ct);
                }

                activity?.SetTag("production.report_id", report.Id);
                activity?.SetTag("production.revision_number", report.RevisionNumber);

                return report.Id;
            }, cancellationToken);

            if (txResult.IsFailure)
            {
                activity?.SetStatus(ActivityStatusCode.Error, txResult.Error.Code);
                logger.LogWarning(
                    "Shift report ingestion rejected ({ErrorCode}) for {Plant}/{Line}/{Shift} on {Date}.",
                    txResult.Error.Code,
                    dto.PlantCode,
                    dto.LineCode,
                    dto.ShiftCode,
                    dto.ProductionDate);

                return txResult;
            }

            await InvalidateReportsCacheAsync(cancellationToken);

            logger.LogInformation(
                "Ingested shift report {ReportId} (Rev {Revision}) for {Plant}/{Line}/{Shift} on {Date} with {LineCount} produced lines and {SsccCount} SSCC containers.",
                txResult.Value,
                activity?.GetTagItem("production.revision_number"),
                dto.PlantCode,
                dto.LineCode,
                dto.ShiftCode,
                dto.ProductionDate,
                dto.ProducedLines.Count,
                seenSscc.Count);

            return txResult;
        }
        catch (DbUpdateException ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "ProductionShift.ConcurrencyConflict");
            logger.LogWarning(
                ex,
                "Database constraint conflict while ingesting shift report for {Plant}/{Line}/{Shift} on {Date}.",
                dto.PlantCode,
                dto.LineCode,
                dto.ShiftCode,
                dto.ProductionDate);

            return Error.Conflict(
                "ProductionShift.ConcurrencyConflict",
                "A duplicate active shift report or duplicate SSCC barcode was detected concurrently.");
        }
    }

    public async Task<Result> RejectShiftReportAsync(
        int reportId,
        string rejectionReason,
        string reviewedBy,
        CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity(
            "ProductionShiftService.RejectShiftReport",
            ActivityKind.Internal);

        activity?.SetTag("production.report_id", reportId);
        activity?.SetTag("production.reviewed_by", reviewedBy);

        if (reportId < 1)
        {
            return Error.Validation(
                "ProductionShift.InvalidReportId",
                "Report ID must be a positive integer.");
        }

        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            return Error.Validation(
                "ProductionShift.RejectionReasonRequired",
                "Rejection reason is required.");
        }

        if (string.IsNullOrWhiteSpace(reviewedBy))
        {
            return Error.Validation(
                "ProductionShift.ReviewerRequired",
                "Reviewer identifier is required.");
        }

        var txResult = await dbContext.ExecuteInTransactionAsync<Result>(async ct =>
        {
            var report = await dbContext.ShiftProductionReports
                .Include(r => r.ProducedLines)
                .ThenInclude(l => l.SsccBarcodes)
                .FirstOrDefaultAsync(r => r.Id == reportId, ct);

            if (report is null)
            {
                return Error.NotFound(
                    "ProductionShift.NotFound",
                    $"Shift production report with ID '{reportId}' was not found.");
            }

            if (report.Status != ShiftReportStatus.PendingReview)
            {
                return Error.Conflict(
                    "ProductionShift.InvalidStateTransition",
                    $"Shift report '{reportId}' cannot be rejected because its current status is '{report.Status}'.");
            }

            report.Status = ShiftReportStatus.Rejected;
            report.RejectionReason = rejectionReason.Trim();
            report.ReviewedBy = reviewedBy.Trim();
            report.ReviewedAtUtc = DateTimeOffset.UtcNow;

            foreach (var barcode in report.ProducedLines.SelectMany(l => l.SsccBarcodes))
            {
                barcode.IsActive = false;
            }

            await dbContext.SaveChangesAsync(ct);

            return Result.Success();
        }, cancellationToken);

        if (txResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, txResult.Error.Code);
            logger.LogWarning(
                "Failed to reject shift report {ReportId} by {ReviewedBy}. Reason: {ErrorCode}",
                reportId,
                reviewedBy,
                txResult.Error.Code);

            return txResult;
        }

        await InvalidateReportsCacheAsync(cancellationToken);

        logger.LogInformation(
            "Shift report {ReportId} was rejected by {ReviewedBy}.",
            reportId,
            reviewedBy);

        return Result.Success();
    }

    public async Task<Result<PagedData<ShiftProductionReportSummaryDto>>> GetShiftReportsAsync(
        ShiftReportStatus? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity(
            "ProductionShiftService.GetShiftReports",
            ActivityKind.Internal);

        if (page < 1)
        {
            return Error.Validation(
                "ProductionShift.InvalidPage",
                "Page number must be greater than or equal to 1.");
        }

        if (pageSize is < 1 or > 100)
        {
            return Error.Validation(
                "ProductionShift.InvalidPageSize",
                "Page size must be between 1 and 100.");
        }

        if (status.HasValue && !Enum.IsDefined(status.Value))
        {
            logger.LogWarning(
                "Rejected shift reports query due to undefined status filter: {StatusValue}",
                (int)status.Value);

            return Error.Validation(
                "ProductionShift.InvalidStatus",
                "The specified shift report status filter is invalid.");
        }

        var statusKey = status?.ToString() ?? "All";
        var cacheKey = $"production:reports:list:{statusKey}:p{page}:s{pageSize}";

        activity?.SetTag("production.filter_status", statusKey);
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        var dbQueried = false;

        var pagedResult = await fusionCache.GetOrSetAsync<PagedData<ShiftProductionReportSummaryDto>>(
            key: cacheKey,
            factory: async (_, ct) =>
            {
                dbQueried = true;
                activity?.AddEvent(new ActivityEvent("Cache miss: querying SQL Server for shift reports list"));

                var baseQuery = dbContext.ShiftProductionReports.AsNoTracking();

                if (status.HasValue)
                {
                    baseQuery = baseQuery.Where(r => r.Status == status.Value);
                }

                var totalCount = await baseQuery.CountAsync(ct);

                var items = totalCount == 0
                    ? []
                    : await baseQuery
                        .OrderByDescending(r => r.ProductionDate)
                        .ThenByDescending(r => r.Id)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ProjectToSummaryDto()
                        .ToListAsync(ct);

                logger.LogInformation(
                    "Loaded {ReturnedCount} of {TotalCount} shift reports from SQL Server (Status: {Status}, Page: {Page}).",
                    items.Count,
                    totalCount,
                    statusKey,
                    page);

                return new PagedData<ShiftProductionReportSummaryDto>(
                    items,
                    page,
                    pageSize,
                    totalCount);
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(5))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(
                    isEnabled: true,
                    maxDuration: TimeSpan.FromMinutes(30),
                    throttleDuration: TimeSpan.FromSeconds(10))
                .SetFactoryTimeouts(
                    softTimeout: TimeSpan.FromMilliseconds(250),
                    hardTimeout: TimeSpan.FromSeconds(5)),
            tags: [ReportsCacheTag],
            token: cancellationToken);

        activity?.SetTag("cache.hit", !dbQueried);
        activity?.SetTag("production.total_count", pagedResult.TotalCount);

        return pagedResult;
    }

    public async Task<Result<ShiftProductionReportDetailsDto>> GetShiftReportByIdAsync(
        int reportId,
        CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity(
            "ProductionShiftService.GetShiftReportById",
            ActivityKind.Internal);

        activity?.SetTag("production.report_id", reportId);

        if (reportId < 1)
        {
            return Error.Validation(
                "ProductionShift.InvalidReportId",
                "Report ID must be a positive integer.");
        }

        var cacheKey = $"production:reports:details:{reportId}";
        var dbQueried = false;

        var report = await fusionCache.GetOrSetAsync<ShiftProductionReportDetailsDto?>(
            key: cacheKey,
            factory: async (ctx, ct) =>
            {
                dbQueried = true;
                activity?.AddEvent(new ActivityEvent("Cache miss: querying SQL Server for report details"));

                var entityDto = await dbContext.ShiftProductionReports
                    .AsNoTracking()
                    .Where(r => r.Id == reportId)
                    .ProjectToDetailsDto()
                    .FirstOrDefaultAsync(ct);

                if (entityDto is null)
                {
                    ctx.Options.SetDuration(TimeSpan.Zero);
                    return null;
                }

                logger.LogInformation(
                    "Loaded shift report {ReportId} details ({LinesCount} lines) from SQL Server.",
                    reportId,
                    entityDto.ProducedLines.Count);

                return entityDto;
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(5))
                .SetEagerRefresh(0.8f)
                .SetFailSafe(
                    isEnabled: true,
                    maxDuration: TimeSpan.FromMinutes(30),
                    throttleDuration: TimeSpan.FromSeconds(10))
                .SetFactoryTimeouts(
                    softTimeout: TimeSpan.FromMilliseconds(250),
                    hardTimeout: TimeSpan.FromSeconds(5)),
            tags: [ReportsCacheTag],
            token: cancellationToken);

        activity?.SetTag("cache.hit", !dbQueried);

        if (report is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "ProductionShift.NotFound");
            logger.LogWarning("Shift production report {ReportId} was not found.", reportId);

            return Error.NotFound(
                "ProductionShift.NotFound",
                $"Shift production report with ID '{reportId}' was not found.");
        }

        return report;
    }

    public async Task<Result> ApproveShiftReportAsync(
        int reportId,
        string reviewedBy,
        CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity(
            "ProductionShiftService.ApproveShiftReport",
            ActivityKind.Internal);

        activity?.SetTag("production.report_id", reportId);
        activity?.SetTag("production.reviewed_by", reviewedBy);

        if (reportId < 1)
        {
            return Error.Validation(
                "ProductionShift.InvalidReportId",
                "Report ID must be a positive integer.");
        }

        if (string.IsNullOrWhiteSpace(reviewedBy))
        {
            return Error.Validation(
                "ProductionShift.ReviewerRequired",
                "Reviewer identifier is required.");
        }

        var txResult = await dbContext.ExecuteInTransactionAsync<Result>(async ct =>
        {
            var report = await dbContext.ShiftProductionReports
                .FirstOrDefaultAsync(r => r.Id == reportId, ct);

            if (report is null)
            {
                return Error.NotFound(
                    "ProductionShift.NotFound",
                    $"Shift production report with ID '{reportId}' was not found.");
            }

            if (report.Status != ShiftReportStatus.PendingReview)
            {
                return Error.Conflict(
                    "ProductionShift.InvalidStateTransition",
                    $"Shift report '{reportId}' cannot be approved because its current status is '{report.Status}'.");
            }

            report.Status = ShiftReportStatus.Approved;
            report.ReviewedBy = reviewedBy.Trim();
            report.ReviewedAtUtc = DateTimeOffset.UtcNow;

            await dbContext.SaveChangesAsync(ct);

            return Result.Success();
        }, cancellationToken);

        if (txResult.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, txResult.Error.Code);
            logger.LogWarning(
                "Failed to approve shift report {ReportId} by {ReviewedBy}. Reason: {ErrorCode}",
                reportId,
                reviewedBy,
                txResult.Error.Code);

            return txResult;
        }

        await InvalidateReportsCacheAsync(cancellationToken);

        logger.LogInformation(
            "Shift report {ReportId} was approved by {ReviewedBy}.",
            reportId,
            reviewedBy);

        return Result.Success();
    }

    private async Task InvalidateReportsCacheAsync(CancellationToken cancellationToken)
    {
        await fusionCache.RemoveByTagAsync(ReportsCacheTag, token: cancellationToken);
        logger.LogDebug("Invalidated FusionCache entries for tag {CacheTag}.", ReportsCacheTag);
    }
}
```

## File: Finex.Application/Services/Products/CatalogReferenceMetadata.cs
```csharp
using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Finex.Application.DTOs.Catalog;
using Finex.Domain.Enums.Products;

namespace Finex.Application.Services.Products;

public sealed record CompiledAttributeRule(
    AttributeDefinitionDto Definition,
    FrozenDictionary<string, string>? CanonicalAllowedValues);

public sealed record CompiledCategorySchema(
    FrozenDictionary<string, CompiledAttributeRule> RulesByKey,
    ImmutableArray<AttributeDefinitionDto> RequiredAttributes);

public static class FastEnum<TEnum> where TEnum : struct, Enum
{
    private static readonly FrozenSet<TEnum> DefinedValues =
        Enum.GetValues<TEnum>().ToFrozenSet();

    public static bool IsDefined(TEnum value) => DefinedValues.Contains(value);
}

public static class CatalogReferenceMetadata
{
    public static readonly SearchValues<char> AllowedCodeChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789._-");

    public static readonly SearchValues<char> AllowedIdempotencyKeyChars = AllowedCodeChars;

    private static readonly ConditionalWeakTable<EffectiveCategorySchemaDto, CompiledCategorySchema> SchemaCache = new();

    public static bool IsValidStatus(ProductStatus value) => FastEnum<ProductStatus>.IsDefined(value);
    public static bool IsValidStorageZone(StorageZoneType value) => FastEnum<StorageZoneType>.IsDefined(value);
    public static bool IsValidTrackingMode(TrackingMode value) => FastEnum<TrackingMode>.IsDefined(value);
    public static bool IsValidPackagingType(PackagingType value) => FastEnum<PackagingType>.IsDefined(value);

    public static CompiledCategorySchema GetOrCompileSchema(EffectiveCategorySchemaDto schema)
        => SchemaCache.GetValue(schema, static s => CompileSchema(s));

    private static CompiledCategorySchema CompileSchema(EffectiveCategorySchemaDto schema)
    {
        var rules = new Dictionary<string, CompiledAttributeRule>(
            schema.Attributes.Count,
            StringComparer.OrdinalIgnoreCase);

        var requiredBuilder = ImmutableArray.CreateBuilder<AttributeDefinitionDto>();

        foreach (var attr in schema.Attributes)
        {
            FrozenDictionary<string, string>? canonicalAllowed = null;

            if (attr.AllowedValues is { Count: > 0 })
            {
                var allowedMap = new Dictionary<string, string>(
                    attr.AllowedValues.Count,
                    StringComparer.OrdinalIgnoreCase);

                foreach (var allowed in attr.AllowedValues)
                {
                    if (!string.IsNullOrWhiteSpace(allowed))
                    {
                        var trimmed = allowed.Trim();
                        allowedMap.TryAdd(trimmed, trimmed);
                    }
                }

                if (allowedMap.Count > 0)
                    canonicalAllowed = allowedMap.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
            }

            rules[attr.Key] = new CompiledAttributeRule(attr, canonicalAllowed);

            if (attr.IsRequired)
                requiredBuilder.Add(attr);
        }

        return new CompiledCategorySchema(
            rules.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
            requiredBuilder.ToImmutable());
    }
}
```

## File: Finex.Application/Services/Products/ProductFingerprintService.cs
```csharp
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Finex.Application.DTOs.Products;
using Finex.Application.Interfaces.Products;

namespace Finex.Application.Services.Products;

public sealed class ProductFingerprintService : IProductFingerprintService
{
    private static readonly JsonSerializerOptions CanonicalJsonOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never
    };

    public string ComputeActorScopeHash(string? actorId)
    {
        if (string.IsNullOrWhiteSpace(actorId))
            return "anonymous";

        var trimmed = actorId.Trim();
        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(trimmed), hash);
        return Convert.ToHexString(hash[..16]);
    }

    public string ComputeCanonicalCreateFingerprint(
        CreateProductDto dto,
        string normalizedSku,
        string? normalizedUnitBarcode,
        string? normalizedCartonBarcode,
        IReadOnlyDictionary<string, object?> normalizedSpecs)
    {
        var canonicalSpecs = normalizedSpecs.Count == 0
            ? Array.Empty<KeyValuePair<string, object?>>()
            : normalizedSpecs
                .Where(kvp => kvp.Value is not null)
                .Select(kvp => new KeyValuePair<string, object?>(
                    kvp.Key.ToLowerInvariant(),
                    kvp.Value is decimal dec
                        ? dec.ToString("G29", CultureInfo.InvariantCulture)
                        : kvp.Value))
                .OrderBy(kvp => kvp.Key, StringComparer.Ordinal)
                .ToArray();

        var canonicalPayload = new CanonicalCreateModel(
            Sku: normalizedSku,
            UnitBarcode: normalizedUnitBarcode,
            CartonBarcode: normalizedCartonBarcode,
            Name: dto.Name.Trim(),
            Description: string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            CategoryId: dto.CategoryId,
            GrossWeightGrams: dto.PhysicalProperties.GrossWeightGrams.ToString("G29", CultureInfo.InvariantCulture),
            NetWeightGrams: dto.PhysicalProperties.NetWeightGrams.ToString("G29", CultureInfo.InvariantCulture),
            LengthCm: dto.PhysicalProperties.LengthCm.ToString("G29", CultureInfo.InvariantCulture),
            WidthCm: dto.PhysicalProperties.WidthCm.ToString("G29", CultureInfo.InvariantCulture),
            HeightCm: dto.PhysicalProperties.HeightCm.ToString("G29", CultureInfo.InvariantCulture),
            PackagingType: (int)dto.PhysicalProperties.PackagingType,
            PackCapacity: dto.PhysicalProperties.PackCapacity,
            StorageZone: (int)dto.PhysicalProperties.StorageZone,
            CartonsPerPallet: dto.PhysicalProperties.CartonsPerPallet,
            TechnicalSpecs: canonicalSpecs,
            TrackingMode: (int)dto.TrackingMode,
            ShelfLifeDays: dto.ShelfLifeDays,
            MaxStackLayers: dto.MaxStackLayers,
            MinStockLevel: dto.MinStockLevel,
            ActivateImmediately: dto.ActivateImmediately);

        var bytes = JsonSerializer.SerializeToUtf8Bytes(canonicalPayload, CanonicalJsonOptions);
        Span<byte> hashBytes = stackalloc byte[32];
        SHA256.HashData(bytes, hashBytes);
        return Convert.ToHexString(hashBytes);
    }

    private sealed record CanonicalCreateModel(
        string Sku,
        string? UnitBarcode,
        string? CartonBarcode,
        string Name,
        string? Description,
        int CategoryId,
        string GrossWeightGrams,
        string NetWeightGrams,
        string LengthCm,
        string WidthCm,
        string HeightCm,
        int PackagingType,
        int PackCapacity,
        int StorageZone,
        int? CartonsPerPallet,
        KeyValuePair<string, object?>[] TechnicalSpecs,
        int TrackingMode,
        int? ShelfLifeDays,
        int? MaxStackLayers,
        int? MinStockLevel,
        bool ActivateImmediately);
}
```

## File: Finex.Application/Services/Products/ProductService.cs
```csharp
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
```

## File: Finex.Application/Services/Products/ProductSpecValidator.cs
```csharp
using System.Globalization;
using System.Text.Json;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.Interfaces.Products;
using Finex.Domain.Enums.Catalog;

namespace Finex.Application.Services.Products;

public sealed class ProductSpecValidator : IProductSpecValidator
{
    private const NumberStyles StrictDecimalStyles =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    public Result<Dictionary<string, object?>> ValidateAndNormalizeSpecs(
        IDictionary<string, object?>? rawSpecs,
        EffectiveCategorySchemaDto schema,
        bool enforceRequired)
    {
        var compiled = CatalogReferenceMetadata.GetOrCompileSchema(schema);
        var normalized = new Dictionary<string, object?>(
            rawSpecs?.Count ?? 0,
            StringComparer.OrdinalIgnoreCase);

        if (rawSpecs is not null)
        {
            foreach (var (rawKey, rawValue) in rawSpecs)
            {
                if (!compiled.RulesByKey.TryGetValue(rawKey, out var rule))
                {
                    return Error.Validation(
                        "Product.UnknownTechnicalSpec",
                        $"Attribute '{rawKey}' is not defined in the category schema.");
                }

                var unwrapResult = TryUnwrapJsonElement(rule.Definition.Key, rawValue);
                if (unwrapResult.IsFailure)
                    return unwrapResult.Error;

                if (unwrapResult.Value is null)
                    continue;

                var coercedResult = CoerceAndValidateValue(rule, unwrapResult.Value);
                if (coercedResult.IsFailure)
                    return coercedResult.Error;

                normalized[rule.Definition.Key] = coercedResult.Value;
            }
        }

        if (enforceRequired)
        {
            foreach (var reqAttr in compiled.RequiredAttributes)
            {
                if (!normalized.TryGetValue(reqAttr.Key, out var val) ||
                    val is null ||
                    (val is string s && string.IsNullOrWhiteSpace(s)))
                {
                    return Error.Validation(
                        "Product.RequiredTechnicalSpecMissing",
                        $"Required technical specification '{reqAttr.Key}' is missing.");
                }
            }
        }

        return normalized;
    }

    private static Result<object?> TryUnwrapJsonElement(string key, object? value)
    {
        if (value is not JsonElement element)
            return Result.Success<object?>(value);

        return element.ValueKind switch
        {
            JsonValueKind.String => Result.Success<object?>(element.GetString()),
            JsonValueKind.Number => Result.Success<object?>(
                element.TryGetInt64(out var l) ? l : element.GetDecimal()),
            JsonValueKind.True => Result.Success<object?>(true),
            JsonValueKind.False => Result.Success<object?>(false),
            JsonValueKind.Null or JsonValueKind.Undefined => Result.Success<object?>(null),
            JsonValueKind.Object or JsonValueKind.Array => Error.Validation(
                "Product.InvalidSpecType",
                $"Specification '{key}' cannot be a JSON object or array."),
            _ => Error.Validation(
                "Product.InvalidSpecType",
                $"Unsupported JSON token for specification '{key}'.")
        };
    }

    private static Result<object> CoerceAndValidateValue(CompiledAttributeRule rule, object value)
    {
        var def = rule.Definition;

        switch (def.DataType)
        {
            case AttributeDataType.String:
                {
                    if (value is not string rawStr)
                        return Error.Validation("Product.InvalidSpecType", $"Specification '{def.Key}' expects a string value.");

                    var str = rawStr.Trim();
                    if (str.Length == 0)
                        return Error.Validation("Product.InvalidSpecValue", $"Specification '{def.Key}' cannot be empty.");

                    if (rule.CanonicalAllowedValues is { Count: > 0 })
                    {
                        if (!rule.CanonicalAllowedValues.TryGetValue(str, out var canonicalAllowed))
                        {
                            return Error.Validation(
                                "Product.InvalidSpecAllowedValue",
                                $"Value for '{def.Key}' is not in the allowed values list.");
                        }

                        return canonicalAllowed;
                    }

                    return str;
                }

            case AttributeDataType.Number:
                {
                    if (value is decimal d)
                        return d;

                    if (value is int i)
                        return (decimal)i;

                    if (value is long l)
                        return (decimal)l;

                    if (value is float f)
                    {
                        var cleanText = f.ToString("G7", CultureInfo.InvariantCulture);
                        if (decimal.TryParse(cleanText, StrictDecimalStyles, CultureInfo.InvariantCulture, out var cleanDec))
                            return cleanDec;
                    }

                    if (value is double dbl)
                    {
                        var cleanText = dbl.ToString("G15", CultureInfo.InvariantCulture);
                        if (decimal.TryParse(cleanText, StrictDecimalStyles, CultureInfo.InvariantCulture, out var cleanDec))
                            return cleanDec;
                    }

                    if (value is string s)
                    {
                        var trimmed = s.Trim();
                        if (decimal.TryParse(trimmed, StrictDecimalStyles, CultureInfo.InvariantCulture, out var parsedDec))
                            return parsedDec;
                    }

                    return Error.Validation("Product.InvalidSpecType", $"Specification '{def.Key}' expects a valid decimal number.");
                }

            case AttributeDataType.Boolean:
                {
                    if (value is bool b)
                        return b;

                    if (value is string s)
                    {
                        var trimmed = s.Trim();
                        if (string.Equals(trimmed, "true", StringComparison.OrdinalIgnoreCase))
                            return true;
                        if (string.Equals(trimmed, "false", StringComparison.OrdinalIgnoreCase))
                            return false;
                    }

                    return Error.Validation(
                        "Product.InvalidSpecType",
                        $"Specification '{def.Key}' expects a boolean value ('true' or 'false').");
                }

            default:
                return Error.Validation("Product.InvalidSpecType", $"Unsupported data type for specification '{def.Key}'.");
        }
    }
}
```

## File: Finex.Application/Services/Warehouses/WarehouseService.cs
```csharp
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
                        .AsNoTracking()= Stopwatch.StartNew();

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
            if (scopedIdemCacheKey is not null && requestFingerprint is not null)
            {
                var racedIdem = await fusionCache.TryGetAsync<IdempotentCreateZoneEntry>(scopedIdemCacheKey, token: ct);
                if (racedIdem.HasValue &&
                    string.Equals(racedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetTag("idempotency.replayed", true);
                    return racedIdem.Value.Response;
                }
            }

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

        await InvalidateWarehouseCacheAsync(warehouseId, ct);

        var zoneDto = zone.ToDto();

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateZoneEntry(requestFingerprint, zoneDto),
                options => options.SetDuration(TimeSpan.FromHours(24)),
                token: ct);
        }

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
            if (scopedIdemCacheKey is not null && requestFingerprint is not null)
            {
                var racedIdem = await fusionCache.TryGetAsync<IdempotentCreateAisleEntry>(scopedIdemCacheKey, token: ct);
                if (racedIdem.HasValue &&
                    string.Equals(racedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetTag("idempotency.replayed", true);
                    return racedIdem.Value.Response;
                }
            }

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

        await fusionCache.RemoveAsync(AislesByZoneCacheKey(zoneId), token: ct);
        await InvalidateWarehouseCacheAsync(warehouseId.Value, ct);

        var aisleDto = aisle.ToDto();

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateAisleEntry(requestFingerprint, aisleDto),
                options => options.SetDuration(TimeSpan.FromHours(24)),
                token: ct);
        }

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
            if (scopedIdemCacheKey is not null && requestFingerprint is not null)
            {
                var racedIdem = await fusionCache.TryGetAsync<IdempotentCreateRackEntry>(scopedIdemCacheKey, token: ct);
                if (racedIdem.HasValue &&
                    string.Equals(racedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetTag("idempotency.replayed", true);
                    return racedIdem.Value.Response;
                }
            }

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

        await fusionCache.RemoveAsync(RacksByAisleCacheKey(aisleId), token: ct);
        await fusionCache.RemoveAsync(AislesByZoneCacheKey(aisleInfo.WarehouseZoneId), token: ct);

        var rackDto = rack.ToDto();

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentCreateRackEntry(requestFingerprint, rackDto),
                options => options.SetDuration(TimeSpan.FromHours(24)),
                token: ct);
        }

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

        var totalSw = Stopwatch.StartNew();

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
            .FirstOrDefaultAsync(ct);
        fetchSw.Stop();

        if (rackInfo is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "WarehouseRack.NotFound");
            return Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found.");
        }

        activity?.SetTag("aisle.id", rackInfo.WarehouseAisleId);

        long totalCapacityAfterGeneration;
        try
        {
            var existingAllocatedWeight = rackInfo.ExistingBins.Sum(b => b.MaxWeightGrams);
            var addedAllocatedWeight = checked((long)totalNewBins * dto.MaxWeightGrams);
            totalCapacityAfterGeneration = checked(existingAllocatedWeight + addedAllocatedWeight);
        }
        catch (OverflowException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.WeightOverflow");
            return Error.Validation(
                "StorageBin.WeightOverflow",
                "Calculated bin weight capacity exceeds the maximum supported value.");
        }

        if (totalCapacityAfterGeneration > rackInfo.MaxLoadWeightGrams)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.ExceedsRackLoadLimit");
            return Error.Validation(
                "StorageBin.ExceedsRackLoadLimit",
                $"Total bin weight capacity ({totalCapacityAfterGeneration:N0} g) exceeds rack structural limit ({rackInfo.MaxLoadWeightGrams:N0} g).");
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
                    activity?.SetStatus(ActivityStatusCode.Error, "StorageBin.DuplicatePosition");
                    return Error.Conflict(
                        "StorageBin.DuplicatePosition",
                        $"Bin at Level {level}, Position {binNum} already exists on rack '{rackInfo.RackCode}'.");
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
        try
        {
            using var dbSpan = FinexTelemetry.ActivitySource.StartActivity(
                "WarehouseService.BulkGenerateBins.DbSave",
                ActivityKind.Internal);

            dbContext.StorageBins.AddRange(newBins);
            await dbContext.SaveChangesAsync(ct);

            saveSw.Stop();
            dbSpan?.SetTag("db.inserted_rows", newBins.Count);
            dbSpan?.SetTag("db.elapsed_ms", saveSw.Elapsed.TotalMilliseconds);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            if (scopedIdemCacheKey is not null && requestFingerprint is not null)
            {
                var racedIdem = await fusionCache.TryGetAsync<IdempotentBulkGenerateBinsEntry>(scopedIdemCacheKey, token: ct);
                if (racedIdem.HasValue &&
                    string.Equals(racedIdem.Value.PayloadHash, requestFingerprint, StringComparison.Ordinal))
                {
                    activity?.SetTag("idempotency.replayed", true);
                    return racedIdem.Value.Response;
                }
            }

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

        await fusionCache.RemoveAsync(BinsByRackCacheKey(rackId), token: ct);
        await fusionCache.RemoveAsync(RacksByAisleCacheKey(rackInfo.WarehouseAisleId), token: ct);
        await InvalidateWarehouseListCacheAsync(ct);

        var summaries = new List<StorageBinSummaryDto>(newBins.Count);
        foreach (var bin in newBins)
            summaries.Add(bin.ToSummaryDto());

        var resultDto = new BulkGenerateBinsResultDto(rackId, summaries.Count, summaries);

        if (scopedIdemCacheKey is not null && requestFingerprint is not null)
        {
            await fusionCache.SetAsync(
                scopedIdemCacheKey,
                new IdempotentBulkGenerateBinsEntry(requestFingerprint, resultDto),
                options => options.SetDuration(TimeSpan.FromHours(24)),
                token: ct);
        }

        totalSw.Stop();
        activity?.SetTag("bins.generated_count", summaries.Count);
        activity?.SetTag("db.fetch_ms", fetchSw.Elapsed.TotalMilliseconds);
        activity?.SetTag("db.save_ms", saveSw.Elapsed.TotalMilliseconds);
        activity?.SetTag("elapsed_ms", totalSw.Elapsed.TotalMilliseconds);

        if (totalSw.Elapsed.TotalMilliseconds > SlowWriteThresholdMs)
        {
            logger.LogWarning(
                "Slow bulk bin generation ({ElapsedMs:F2} ms, Fetch={FetchMs:F2} ms, Save={SaveMs:F2} ms) for RackId={RackId}, Count={Count}.",
                totalSw.Elapsed.TotalMilliseconds, fetchSw.Elapsed.TotalMilliseconds, saveSw.Elapsed.TotalMilliseconds, rackId, summaries.Count);
        }

        logger.LogInformation(
            "Generated {Count} storage bins on rack {RackId} ({WarehouseCode}-{ZoneCode}-{AisleCode}-{RackCode}).",
            summaries.Count, rackId, rackInfo.WarehouseCode, rackInfo.ZoneCode, rackInfo.AisleCode, rackInfo.RackCode);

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
```

## File: Finex.Application/Validators/Catalog/CreateCategoryDtoValidator.cs
```csharp
using Finex.Application.DTOs.Catalog;
using FluentValidation;

namespace Finex.Application.Validators.Catalog
{
    public sealed class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Category code is required.")
                .MaximumLength(50).WithMessage("Category code cannot exceed 50 characters.")
                .Matches("^[A-Za-z0-9_-]+$").WithMessage("Category code can only contain English letters, numbers, hyphens, and underscores.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(150).WithMessage("Category name cannot exceed 150 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.ParentCategoryId)
                .GreaterThan(0).When(x => x.ParentCategoryId.HasValue)
                .WithMessage("ParentCategoryId must be a positive integer.");
        }
    }
}
```

## File: Finex.Application/Validators/Catalog/MoveCategoryDtoValidator.cs
```csharp
using Finex.Application.DTOs.Catalog;
using FluentValidation;

namespace Finex.Application.Validators.Catalog;

public sealed class MoveCategoryDtoValidator : AbstractValidator<MoveCategoryDto>
{
    public MoveCategoryDtoValidator()
    {
        RuleFor(x => x.NewParentCategoryId)
            .GreaterThan(0)
            .When(x => x.NewParentCategoryId.HasValue)
            .WithMessage("NewParentCategoryId must be a positive integer.");
    }
}
```

## File: Finex.Application/Validators/Catalog/UpdateCategoryDtoValidator.cs
```csharp
using Finex.Application.DTOs.Catalog;
using FluentValidation;

namespace Finex.Application.Validators.Catalog
{
    public sealed class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(150).WithMessage("Category name cannot exceed 150 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
        }
    }
}
```

## File: Finex.Application/Validators/Production/ProducedChildContainerDtoValidator.cs
```csharp
using Finex.Application.DTOs.Production;
using Finex.Domain.Enums.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Production
{
    public sealed class ProducedChildContainerDtoValidator : AbstractValidator<ProducedChildContainerDto>
    {
        public ProducedChildContainerDtoValidator()
        {
            RuleFor(x => x.SsccBarcode)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.UnitType)
                .Equal(PackagingType.Carton)
                .WithMessage("Child containers inside a pallet must be of type Carton.");

            RuleFor(x => x.UnitsQuantity)
                .GreaterThan(0);
        }
    }
}
```

## File: Finex.Application/Validators/Production/ProducedContainerDtoValidator.cs
```csharp
using Finex.Application.DTOs.Production;
using Finex.Domain.Enums.Products;
using FluentValidation;

namespace Finex.Application.Validators.Production;

public sealed class ProducedContainerDtoValidator : AbstractValidator<ProducedContainerDto>
{
    public ProducedContainerDtoValidator()
    {
        RuleFor(x => x.SsccBarcode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.UnitType)
            .Must(t => t is PackagingType.Pallet or PackagingType.Carton)
            .WithMessage("Root container UnitType must be either Pallet or Carton.");

        RuleFor(x => x.UnitsQuantity)
            .GreaterThan(0);

        RuleFor(x => x.ChildContainers)
            .NotNull()
            .Must(c => c.Count <= 200)
            .WithMessage("A single pallet cannot contain more than 200 child cartons.");

        RuleFor(x => x.ChildContainers)
            .Empty()
            .When(x => x.UnitType != PackagingType.Pallet)
            .WithMessage("Only Pallet containers can have child containers.");

        RuleFor(x => x)
            .Must(x => x.ChildContainers.Count == 0 || x.ChildContainers.Sum(c => c.UnitsQuantity) == x.UnitsQuantity)
            .WithMessage("The sum of child cartons' UnitsQuantity must equal the parent pallet's UnitsQuantity.");

        RuleForEach(x => x.ChildContainers)
            .SetValidator(new ProducedChildContainerDtoValidator());
    }
}
```

## File: Finex.Application/Validators/Production/ProducedLineDtoValidator.cs
```csharp
using Finex.Application.DTOs.Production;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Production
{
    public sealed class ProducedLineDtoValidator : AbstractValidator<ProducedLineDto>
    {
        public ProducedLineDtoValidator()
        {
            RuleFor(x => x.Sku)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.UnitName)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.UnitBarcode)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Quantity)
                .GreaterThan(0);

            RuleFor(x => x.ProductionDate)
                .NotEqual(default(DateOnly));

            RuleFor(x => x.ExpiryDate)
                .NotEqual(default(DateOnly))
                .GreaterThanOrEqualTo(x => x.ProductionDate)
                .WithMessage("Expiry date cannot be earlier than production date.");

            RuleFor(x => x.Containers)
                .NotNull()
                .Must(x => x.Count <= 500)
                .WithMessage("A single produced line cannot exceed 500 root containers.");

            RuleFor(x => x)
                .Must(x => x.Containers.Count == 0 || x.Containers.Sum(c => c.UnitsQuantity) == x.Quantity)
                .WithMessage("The sum of root containers' UnitsQuantity must equal the produced line Quantity.");

            RuleFor(x => x.Containers)
                .Must(HaveUniqueSsccBarcodes)
                .WithMessage("Duplicate SSCC barcodes found within the same produced line.");

            RuleForEach(x => x.Containers)
                .SetValidator(new ProducedContainerDtoValidator());
        }

        private static bool HaveUniqueSsccBarcodes(IReadOnlyList<ProducedContainerDto> containers)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var container in containers)
            {
                if (!seen.Add(container.SsccBarcode.Trim()))
                    return false;

                foreach (var child in container.ChildContainers)
                {
                    if (!seen.Add(child.SsccBarcode.Trim()))
                        return false;
                }
            }

            return true;
        }
    }
}
```

## File: Finex.Application/Validators/Production/ShiftProductionReportDtoValidator.cs
```csharp
using Finex.Application.DTOs.Production;
using FluentValidation;

namespace Finex.Application.Validators.Production
{
    public sealed class ShiftProductionReportDtoValidator : AbstractValidator<ShiftProductionReportDto>
    {
        public ShiftProductionReportDtoValidator()
        {
            RuleFor(x => x.PlantCode)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.LineCode)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.ShiftCode)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.ShiftSupervisorCode)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.ProductionDate)
                .NotEqual(default(DateOnly));

            RuleFor(x => x.ShiftStartedAt)
                .NotEqual(default(DateTimeOffset));

            RuleFor(x => x.ShiftEndedAt)
                .NotEqual(default(DateTimeOffset))
                .GreaterThan(x => x.ShiftStartedAt)
                .WithMessage("Shift end time must be after shift start time.");

            RuleFor(x => x.ProducedLines)
                .NotNull()
                .Must(x => x.Count is > 0 and <= 1000)
                .WithMessage("ProducedLines must contain between 1 and 1000 items.");

            RuleForEach(x => x.ProducedLines)
                .SetValidator(new ProducedLineDtoValidator());
        }
    }
}
```

## File: Finex.Application/Validators/Products/CreateProductDtoValidator.cs
```csharp
using Finex.Application.DTOs.Products;
using FluentValidation;

namespace Finex.Application.Validators.Products;

public sealed class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        ProductValidationRules.ApplyCommonRules(
            this,
            x => x.Sku,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.Name,
            x => x.Description,
            x => x.Description,
            x => x.CategoryId,
            x => x.PhysicalProperties,
            x => x.TechnicalSpecs,
            x => x.TechnicalSpecs,
            x => x.TrackingMode,
            x => x.TrackingMode,
            x => x.ShelfLifeDays,
            x => x.ShelfLifeDays,
            x => x.MaxStackLayers,
            x => x.MaxStackLayers,
            x => x.MinStockLevel,
            x => x.MinStockLevel);
    }
}
```

## File: Finex.Application/Validators/Products/PhysicalPropertiesDtoValidator.cs
```csharp
using Finex.Application.DTOs.Products;
using Finex.Application.Services.Products;
using FluentValidation;

namespace Finex.Application.Validators.Products;

public sealed class PhysicalPropertiesDtoValidator : AbstractValidator<PhysicalPropertiesDto>
{
    public PhysicalPropertiesDtoValidator()
    {
        RuleFor(x => x.NetWeightGrams)
            .GreaterThan(0).WithMessage("Net weight must be greater than 0.");

        RuleFor(x => x.GrossWeightGrams)
            .GreaterThanOrEqualTo(x => x.NetWeightGrams)
            .WithMessage("Gross weight must be greater than or equal to net weight.");

        RuleFor(x => x.LengthCm)
            .GreaterThan(0).WithMessage("Length must be greater than 0.");

        RuleFor(x => x.WidthCm)
            .GreaterThan(0).WithMessage("Width must be greater than 0.");

        RuleFor(x => x.HeightCm)
            .GreaterThan(0).WithMessage("Height must be greater than 0.");

        RuleFor(x => x.PackagingType)
            .Must(CatalogReferenceMetadata.IsValidPackagingType)
            .WithMessage("Invalid packaging type.");

        RuleFor(x => x.StorageZone)
            .Must(CatalogReferenceMetadata.IsValidStorageZone)
            .WithMessage("Invalid storage zone.");

        RuleFor(x => x.PackCapacity)
            .GreaterThanOrEqualTo(1).WithMessage("Pack capacity must be at least 1.");

        RuleFor(x => x.CartonsPerPallet)
            .GreaterThanOrEqualTo(1).WithMessage("Cartons per pallet must be at least 1.")
            .When(x => x.CartonsPerPallet.HasValue);
    }
}
```

## File: Finex.Application/Validators/Products/ProductValidationRules.cs
```csharp
using System.Linq.Expressions;
using Finex.Application.DTOs.Products;
using Finex.Application.Services.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Catalog;
using FluentValidation;

namespace Finex.Application.Validators.Products;

internal static class ProductValidationRules
{
    internal static readonly PhysicalPropertiesDtoValidator SharedPhysicalValidator = new();

    public static bool IsValidCodeToken(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var span = value.AsSpan().Trim();
        return span.Length is >= 1 and <= 64
               && span.IndexOfAnyExcept(CatalogReferenceMetadata.AllowedCodeChars) < 0;
    }

    public static void ApplyCommonRules<TDto>(
        AbstractValidator<TDto> validator,
        Expression<Func<TDto, string>> skuSelector,
        Expression<Func<TDto, string?>> unitBarcodeSelector,
        Expression<Func<TDto, string?>> cartonBarcodeSelector,
        Func<TDto, string?> getUnitBarcode,
        Func<TDto, string?> getCartonBarcode,
        Expression<Func<TDto, string>> nameSelector,
        Expression<Func<TDto, string?>> descriptionSelector,
        Func<TDto, string?> getDescription,
        Expression<Func<TDto, int>> categoryIdSelector,
        Expression<Func<TDto, PhysicalPropertiesDto>> physicalPropsSelector,
        Expression<Func<TDto, IEnumerable<KeyValuePair<string, object?>>?>> specsSelector,
        Func<TDto, Dictionary<string, object?>?> getSpecs,
        Expression<Func<TDto, TrackingMode>> trackingModeSelector,
        Func<TDto, TrackingMode> getTrackingMode,
        Expression<Func<TDto, int?>> shelfLifeSelector,
        Func<TDto, int?> getShelfLife,
        Expression<Func<TDto, int?>> maxStackLayersSelector,
        Func<TDto, int?> getMaxStackLayers,
        Expression<Func<TDto, int?>> minStockLevelSelector,
        Func<TDto, int?> getMinStockLevel)
    {
        validator.RuleFor(skuSelector)
            .NotEmpty().WithMessage("SKU is required.")
            .MaximumLength(64).WithMessage("SKU cannot exceed 64 characters.")
            .Must(IsValidCodeToken).WithMessage("SKU can only contain English letters, numbers, dots, hyphens, and underscores.");

        validator.RuleFor(unitBarcodeSelector)
            .MaximumLength(64).WithMessage("Unit barcode cannot exceed 64 characters.")
            .Must(IsValidCodeToken).WithMessage("Unit barcode contains invalid characters.")
            .When(x => !string.IsNullOrWhiteSpace(getUnitBarcode(x)));

        validator.RuleFor(cartonBarcodeSelector)
            .MaximumLength(64).WithMessage("Carton barcode cannot exceed 64 characters.")
            .Must(IsValidCodeToken).WithMessage("Carton barcode contains invalid characters.")
            .When(x => !string.IsNullOrWhiteSpace(getCartonBarcode(x)));

        validator.RuleFor(x => x)
            .Must(x =>
            {
                var unit = getUnitBarcode(x);
                var carton = getCartonBarcode(x);
                return string.IsNullOrWhiteSpace(unit)
                       || string.IsNullOrWhiteSpace(carton)
                       || !string.Equals(unit.Trim(), carton.Trim(), StringComparison.OrdinalIgnoreCase);
            })
            .WithMessage("UnitBarcode and CartonBarcode must be distinct.");

        validator.RuleFor(nameSelector)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name cannot exceed 200 characters.");

        validator.RuleFor(descriptionSelector)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => getDescription(x) is not null);

        validator.RuleFor(categoryIdSelector)
            .GreaterThan(0).WithMessage("CategoryId must be a positive integer.");

        validator.RuleFor(physicalPropsSelector)
            .NotNull().WithMessage("Physical properties are required.")
            .SetValidator(SharedPhysicalValidator);

        validator.RuleFor(x => getSpecs(x))
            .Must(specs => specs!.Count <= CategoryAttributeSchema.MaxAttributesPerCategory)
            .WithMessage($"TechnicalSpecs cannot exceed {CategoryAttributeSchema.MaxAttributesPerCategory} attributes.")
            .When(x => getSpecs(x) is not null);

        validator.RuleForEach(specsSelector)
            .ChildRules(pair =>
            {
                pair.RuleFor(kvp => kvp.Key)
                    .NotEmpty().WithMessage("Specification key cannot be empty.")
                    .MaximumLength(CategoryAttributeDefinition.MaxKeyLength);
            })
            .When(x => getSpecs(x) is not null);

        validator.RuleFor(trackingModeSelector)
            .Must(CatalogReferenceMetadata.IsValidTrackingMode)
            .WithMessage("Invalid tracking mode.");

        validator.RuleFor(shelfLifeSelector)
            .NotNull().GreaterThan(0)
            .When(x => getTrackingMode(x) == TrackingMode.BatchAndExpiry)
            .WithMessage("ShelfLifeDays is required and must be greater than 0 when TrackingMode is BatchAndExpiry.");

        validator.RuleFor(shelfLifeSelector)
            .GreaterThan(0).WithMessage("ShelfLifeDays must be greater than 0.")
            .When(x => getTrackingMode(x) != TrackingMode.BatchAndExpiry && getShelfLife(x).HasValue);

        validator.RuleFor(maxStackLayersSelector)
            .GreaterThanOrEqualTo(1).WithMessage("MaxStackLayers must be at least 1.")
            .When(x => getMaxStackLayers(x).HasValue);

        validator.RuleFor(minStockLevelSelector)
            .GreaterThanOrEqualTo(0).WithMessage("MinStockLevel cannot be negative.")
            .When(x => getMinStockLevel(x).HasValue);
    }
}
```

## File: Finex.Application/Validators/Products/UpdateProductDtoValidator.cs
```csharp
using System.Buffers.Binary;
using Finex.Application.DTOs.Products;
using FluentValidation;

namespace Finex.Application.Validators.Products;

public sealed class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductDtoValidator()
    {
        ProductValidationRules.ApplyCommonRules(
            this,
            x => x.Sku,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.Name,
            x => x.Description,
            x => x.Description,
            x => x.CategoryId,
            x => x.PhysicalProperties,
            x => x.TechnicalSpecs,
            x => x.TechnicalSpecs,
            x => x.TrackingMode,
            x => x.TrackingMode,
            x => x.ShelfLifeDays,
            x => x.ShelfLifeDays,
            x => x.MaxStackLayers,
            x => x.MaxStackLayers,
            x => x.MinStockLevel,
            x => x.MinStockLevel);

        RuleFor(x => x.RowVersion)
            .NotEmpty().WithMessage("RowVersion is required for optimistic concurrency.")
            .Must(IsValidRowVersionToken)
            .WithMessage("RowVersion must be a valid non-zero 8-byte Base64 concurrency token.");
    }

    private static bool IsValidRowVersionToken(string? rv)
    {
        if (string.IsNullOrWhiteSpace(rv))
            return false;

        Span<byte> buffer = stackalloc byte[16];
        return Convert.TryFromBase64String(rv.Trim(), buffer, out var bytesWritten)
               && bytesWritten == 8
               && BinaryPrimitives.ReadUInt64BigEndian(buffer[..8]) != 0;
    }
}
```

## File: Finex.Application/Validators/Warehouses/BulkGenerateBinsDtoValidator.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class BulkGenerateBinsDtoValidator : AbstractValidator<BulkGenerateBinsDto>
    {
        public BulkGenerateBinsDtoValidator()
        {
            RuleFor(x => x.StartLevel)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.EndLevel)
                .GreaterThanOrEqualTo(x => x.StartLevel)
                .WithMessage("EndLevel must be greater than or equal to StartLevel.");

            RuleFor(x => x.BinsPerLevel)
                .InclusiveBetween(1, 50)
                .WithMessage("BinsPerLevel must be between 1 and 50.");

            RuleFor(x => x)
                .Must(x => (x.EndLevel - x.StartLevel + 1) * x.BinsPerLevel <= 500)
                .WithMessage("Cannot generate more than 500 bins in a single batch.");

            RuleFor(x => x.BinRole)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid bin role.");

            RuleFor(x => x.LengthCm).GreaterThan(0);
            RuleFor(x => x.WidthCm).GreaterThan(0);
            RuleFor(x => x.HeightCm).GreaterThan(0);
            RuleFor(x => x.MaxWeightGrams).GreaterThan(0);
        }
    }
}
```

## File: Finex.Application/Validators/Warehouses/CreateWarehouseAisleDtoValidator.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseAisleDtoValidator : AbstractValidator<CreateWarehouseAisleDto>
    {
        public CreateWarehouseAisleDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(5)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Aisle code must be alphanumeric.");

            RuleFor(x => x.EntranceDistanceFromDockMeters)
                .GreaterThanOrEqualTo(0m);

            RuleFor(x => x.AisleWidthCm)
                .GreaterThan(0);
        }
    }
}
```

## File: Finex.Application/Validators/Warehouses/CreateWarehouseDtoValidator.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using Finex.Domain.Enums.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseDtoValidator : AbstractValidator<CreateWarehouseDto>
    {
        public CreateWarehouseDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Warehouse code is required.")
                .MaximumLength(15).WithMessage("Warehouse code cannot exceed 15 characters.")
                .Matches("^[A-Za-z0-9-]+$").WithMessage("Warehouse code can only contain letters, numbers, and hyphens.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Warehouse name is required.")
                .MaximumLength(150).WithMessage("Warehouse name cannot exceed 150 characters.");

            RuleFor(x => x.WarehouseType)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid warehouse type.");

            RuleFor(x => x.PlantCode)
                .NotEmpty().WithMessage("PlantCode is required for a PlantBuffer warehouse.")
                .MaximumLength(30).WithMessage("PlantCode cannot exceed 30 characters.")
                .When(x => x.WarehouseType == WarehouseType.PlantBuffer);

            RuleFor(x => x.PlantCode)
                .Empty().WithMessage("PlantCode must be empty for a DistributionCenter warehouse.")
                .When(x => x.WarehouseType == WarehouseType.DistributionCenter);

            RuleFor(x => x.Governorate)
                .NotEmpty().WithMessage("Governorate is required.")
                .MaximumLength(100);

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(100);

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(300);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m).WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m).WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x)
                .Must(x => x.OperatingEndTime != x.OperatingStartTime)
                .WithMessage("Operating end time must differ from operating start time.");
        }
    }
}
```

## File: Finex.Application/Validators/Warehouses/CreateWarehouseRackDtoValidator.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseRackDtoValidator : AbstractValidator<CreateWarehouseRackDto>
    {
        public CreateWarehouseRackDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(5)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Rack code must be alphanumeric.");

            RuleFor(x => x.Side)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid rack side.");

            RuleFor(x => x.TotalDistanceFromDockMeters)
                .GreaterThanOrEqualTo(0m);

            RuleFor(x => x.MaxLoadWeightGrams)
                .GreaterThan(0);
        }
    }
}
```

## File: Finex.Application/Validators/Warehouses/CreateWarehouseZoneDtoValidator.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseZoneDtoValidator : AbstractValidator<CreateWarehouseZoneDto>
    {
        public CreateWarehouseZoneDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(5)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Zone code must be alphanumeric.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(120);

            RuleFor(x => x.ZoneType)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid storage zone type.");

            RuleFor(x => x.VelocityClass)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid velocity class.");
        }
    }
}
```

## File: Finex.Application/Validators/Warehouses/UpdateWarehouseDtoValidator.cs
```csharp
using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class UpdateWarehouseDtoValidator : AbstractValidator<UpdateWarehouseDto>
    {
        public UpdateWarehouseDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().MaximumLength(150);

            RuleFor(x => x.Governorate)
                .NotEmpty().MaximumLength(100);

            RuleFor(x => x.City)
                .NotEmpty().MaximumLength(100);

            RuleFor(x => x.Address)
                .NotEmpty().MaximumLength(300);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m);

            RuleFor(x => x.Status)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid warehouse status.");

            RuleFor(x => x)
                .Must(x => x.OperatingEndTime != x.OperatingStartTime)
                .WithMessage("Operating end time must differ from operating start time.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion concurrency token is required.");
        }
    }
}
```

## File: Finex.Application/DependencyInjection.cs
```csharp
using Finex.Application.Interfaces.Catalog;
using Finex.Application.Interfaces.Production;
using Finex.Application.Interfaces.Warehouses;
using Finex.Application.Services.Catalog;
using Finex.Application.Services.Production;
using Finex.Application.Services.Warehouses;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Finex.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddFinexApplication(this IServiceCollection services)
        {
            services.AddScoped<IProductionShiftService, ProductionShiftService>();
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddScoped<ICatalogService, CatalogService>();
            services.AddSingleton<ICategoryCatalogCache, CategoryCatalogCache>();
            services.AddScoped<IWarehouseService, WarehouseService>();
            return services;
        }
    }
}
```

## File: Finex.Application/Finex.Application.csproj
```
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="12.2.0" />
    <PackageReference Include="Microsoft.Data.SqlClient" Version="7.1.2" />
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.15" />
    <PackageReference Include="Riok.Mapperly" Version="4.3.1" />
    <PackageReference Include="ZiggyCreatures.FusionCache" Version="2.9.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Finex.Domain\Finex.Domain.csproj" />
  </ItemGroup>

</Project>
```

## File: Finex.Domain/Entities/Catalog/ProductCategory.cs
```csharp
using Finex.Domain.ValueObjects.Catalog;

namespace Finex.Domain.Entities.Catalog
{
    public sealed class ProductCategory
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int Level { get; set; } = 1;

        public bool IsActive { get; set; } = true;
        public CategoryAttributeSchema? AttributeSchema { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }

        public int? ParentCategoryId { get; set; }
        public ProductCategory? ParentCategory { get; set; }
        public ICollection<ProductCategory> SubCategories { get; set; } = [];
    }
}
```

## File: Finex.Domain/Entities/Production/ProducedLine.cs
```csharp
namespace Finex.Domain.Entities.Production
{
    public class ProducedLine
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public string UnitBarcode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateOnly ProductionDate { get; set; }
        public DateOnly ExpiryDate { get; set; }

        public int ShiftProductionReportId { get; set; }
        public ShiftProductionReport ShiftProductionReport { get; set; } = null!;

        public ICollection<ProducedLineSsccBarcode> SsccBarcodes { get; set; } = new List<ProducedLineSsccBarcode>();
    }
}
```

## File: Finex.Domain/Entities/Production/ProducedLineSsccBarcode.cs
```csharp
using Finex.Domain.Entities.Production;
using Finex.Domain.Enums.Products;

namespace Finex.Domain.Entities;

public sealed class ProducedLineSsccBarcode
{
    public int Id { get; set; }
    public string SsccBarcode { get; set; } = string.Empty;
    public PackagingType UnitType { get; set; }
    public int UnitsQuantity { get; set; }
    public bool IsActive { get; set; } = true;

    public int? ParentSsccId { get; set; }
    public ProducedLineSsccBarcode? ParentSscc { get; set; }
    public ICollection<ProducedLineSsccBarcode> ChildContainers { get; set; } = [];

    public int ProducedLineId { get; set; }
    public ProducedLine ProducedLine { get; set; } = null!;
}
```

## File: Finex.Domain/Entities/Production/ShiftProductionReport.cs
```csharp
using Finex.Domain.Enums.Production;

namespace Finex.Domain.Entities.Production;

public sealed class ShiftProductionReport
{
    public int Id { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string LineCode { get; set; } = string.Empty;
    public string ShiftCode { get; set; } = string.Empty;
    public DateOnly ProductionDate { get; set; }
    public DateTimeOffset ShiftStartedAt { get; set; }
    public DateTimeOffset ShiftEndedAt { get; set; }
    public string ShiftSupervisorCode { get; set; } = string.Empty;

    public ShiftReportStatus Status { get; set; } = ShiftReportStatus.PendingReview;
    public int RevisionNumber { get; set; } = 1;
    public string? RejectionReason { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }

    public int? SupersededByReportId { get; set; }
    public ShiftProductionReport? SupersededByReport { get; set; }

    public ICollection<ProducedLine> ProducedLines { get; set; } = [];
}
```

## File: Finex.Domain/Entities/Products/Product.cs
```csharp
using Finex.Domain.Entities.Catalog;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Products;

namespace Finex.Domain.Entities.Products;

public sealed class Product
{
    public int Id { get; set; }

    public string Sku { get; set; } = string.Empty;
    public string? UnitBarcode { get; set; }
    public string? CartonBarcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; } = null!;

    public PhysicalProperties PhysicalProperties { get; set; } = null!;

    public Dictionary<string, object?> TechnicalSpecs { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public TrackingMode TrackingMode { get; set; } = TrackingMode.BatchOnly;
    public int? ShelfLifeDays { get; set; }
    public int? MaxStackLayers { get; set; }
    public int? MinStockLevel { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Draft;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public bool CanReceiveFromProduction => Status == ProductStatus.Active;
    public bool CanDispatchFromWarehouse => Status is ProductStatus.Active or ProductStatus.Discontinued;
}
```

## File: Finex.Domain/Entities/Warehouses/BinStockItem.cs
```csharp
using Finex.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class BinStockItem
    {
        public int Id { get; set; }

        public int StorageBinId { get; set; }
        public StorageBin StorageBin { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int? SsccBarcodeId { get; set; }
        public ProducedLineSsccBarcode? SsccBarcode { get; set; }

        public string BatchNumber { get; set; } = string.Empty;
        public DateOnly ProductionDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        public int Quantity { get; set; }
        public int AllocatedQuantity { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }

        public int AvailableQuantity => Quantity - AllocatedQuantity;
    }
}
```

## File: Finex.Domain/Entities/Warehouses/StockTransferItem.cs
```csharp
using Finex.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class StockTransferItem
    {
        public int Id { get; set; }

        public int StockTransferOrderId { get; set; }
        public StockTransferOrder StockTransferOrder { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int? SsccBarcodeId { get; set; }
        public ProducedLineSsccBarcode? SsccBarcode { get; set; }

        public int SourceBinId { get; set; }
        public StorageBin SourceBin { get; set; } = null!;

        public string BatchNumber { get; set; } = string.Empty;
        public DateOnly ProductionDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        public int DispatchedQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public int DamagedOrMissingQuantity { get; set; }

        public int PendingQuantity => DispatchedQuantity - ReceivedQuantity - DamagedOrMissingQuantity;
    }
}
```

## File: Finex.Domain/Entities/Warehouses/StockTransferOrder.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class StockTransferOrder
    {
        public int Id { get; set; }

        public string TransferNumber { get; set; } = string.Empty;

        public int SourceWarehouseId { get; set; }
        public Warehouse SourceWarehouse { get; set; } = null!;

        public int DestinationWarehouseId { get; set; }
        public Warehouse DestinationWarehouse { get; set; } = null!;

        public int? TripId { get; set; }

        public StockTransferStatus Status { get; set; } = StockTransferStatus.Draft;

        public DateTimeOffset? DispatchedAtUtc { get; set; }
        public DateTimeOffset? EstimatedArrivalUtc { get; set; }
        public DateTimeOffset? ActualArrivalUtc { get; set; }

        public string? DispatchedByUserId { get; set; }
        public string? ReceivedByUserId { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public ICollection<StockTransferItem> Items { get; set; } = [];
    }
}
```

## File: Finex.Domain/Entities/Warehouses/StorageBin.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class StorageBin
    {
        public int Id { get; set; }

        public int WarehouseRackId { get; set; }
        public WarehouseRack WarehouseRack { get; set; } = null!;

        public int LevelNumber { get; set; }
        public int BinNumber { get; set; }
        public string BinCode { get; set; } = string.Empty;
        public string LocationBarcode { get; set; } = string.Empty;
        public BinRole BinRole { get; set; } = BinRole.PalletReserve;

        public int LengthCm { get; set; }
        public int WidthCm { get; set; }
        public int HeightCm { get; set; }
        public long MaxWeightGrams { get; set; }

        public long OccupiedWeightGrams { get; set; }
        public long OccupiedVolumeCm3 { get; set; }
        public long ReservedWeightGrams { get; set; }
        public long ReservedVolumeCm3 { get; set; }

        public bool AllowMixedSkus { get; set; }
        public bool AllowMixedBatches { get; set; }
        public BinStatus Status { get; set; } = BinStatus.Available;

        public byte[] RowVersion { get; set; } = [];

        public ICollection<BinStockItem> StockItems { get; set; } = [];

        public long TotalVolumeCm3 => (long)LengthCm * WidthCm * HeightCm;
        public long AvailableWeightGrams => MaxWeightGrams - OccupiedWeightGrams - ReservedWeightGrams;
        public long AvailableVolumeCm3 => TotalVolumeCm3 - OccupiedVolumeCm3 - ReservedVolumeCm3;

        public static string BuildLocationBarcode(
            string warehouseCode,
            string zoneCode,
            string aisleCode,
            string rackCode,
            int levelNumber,
            int binNumber)
            => $"{warehouseCode}-{zoneCode}-{aisleCode}-{rackCode}-L{levelNumber}-B{binNumber:D2}";
    }
}
```

## File: Finex.Domain/Entities/Warehouses/Warehouse.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class Warehouse
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public WarehouseType WarehouseType { get; set; } = WarehouseType.DistributionCenter;
        public string? PlantCode { get; set; }

        public string Governorate { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public TimeOnly OperatingStartTime { get; set; }
        public TimeOnly OperatingEndTime { get; set; }

        public WarehouseStatus Status { get; set; } = WarehouseStatus.Active;

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public ICollection<WarehouseZone> Zones { get; set; } = [];

        public bool IsOperational => Status == WarehouseStatus.Active;
    }
}
```

## File: Finex.Domain/Entities/Warehouses/WarehouseAisle.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class WarehouseAisle
    {
        public int Id { get; set; }

        public int WarehouseZoneId { get; set; }
        public WarehouseZone WarehouseZone { get; set; } = null!;

        public string Code { get; set; } = string.Empty;
        public decimal EntranceDistanceFromDockMeters { get; set; }
        public int AisleWidthCm { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<WarehouseRack> Racks { get; set; } = [];
    }
}
```

## File: Finex.Domain/Entities/Warehouses/WarehouseRack.cs
```csharp
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class WarehouseRack
    {
        public int Id { get; set; }

        public int WarehouseAisleId { get; set; }
        public WarehouseAisle WarehouseAisle { get; set; } = null!;

        public string Code { get; set; } = string.Empty;
        public RackSide Side { get; set; } = RackSide.Left;
        public decimal TotalDistanceFromDockMeters { get; set; }
        public long MaxLoadWeightGrams { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<StorageBin> Bins { get; set; } = [];
    }
}
```

## File: Finex.Domain/Entities/Warehouses/WarehouseZone.cs
```csharp
using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class WarehouseZone
    {
        public int Id { get; set; }

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public StorageZoneType ZoneType { get; set; } = StorageZoneType.AmbientDry;
        public StorageVelocityClass VelocityClass { get; set; } = StorageVelocityClass.FastA;
        public bool IsActive { get; set; } = true;

        public ICollection<WarehouseAisle> Aisles { get; set; } = [];
    }
}
```

## File: Finex.Domain/Enums/Catalog/AttributeDataType.cs
```csharp
namespace Finex.Domain.Enums.Catalog
{
    public enum AttributeDataType
    {
        String = 1,
        Number = 2,
        Boolean = 3
    }
}
```

## File: Finex.Domain/Enums/Production/ShiftReportStatus.cs
```csharp
namespace Finex.Domain.Enums.Production
{
    public enum ShiftReportStatus
    {
        PendingReview = 1,
        Approved = 2,
        Rejected = 3
    }
}
```

## File: Finex.Domain/Enums/Products/PackagingType.cs
```csharp
namespace Finex.Domain.Enums.Products
{
    public enum PackagingType
    {
        Box = 1,          // Individual retail box
        Carton = 2,       // Master shipping carton
        ShrinkWrap = 3,   // Heat-shrink wrap
        Bale = 4,         // Compressed bale
        SingleRoll = 5,   // Single roll (jumbo, industrial, or center-pull)
        Bag = 6,          // Bag, flexible pouch, or refill pack
        Pallet = 7,       // Full pallet (bulk handling unit)
        Bundle = 8,       // Multi-unit bundle or pack (e.g., 4 or 6 rolls)
        Unit = 9          // Single device or dispenser unit
    }
}
```

## File: Finex.Domain/Enums/Products/ProductStatus.cs
```csharp
namespace Finex.Domain.Enums.Products
{
    public enum ProductStatus
    {
        Draft = 1,
        Active = 2,
        Discontinued = 3,
        Archived = 4
    }
}
```

## File: Finex.Domain/Enums/Products/StorageZoneType.cs
```csharp
namespace Finex.Domain.Enums.Products
{
    public enum StorageZoneType
    {
        AmbientDry = 1,             // Standard dry storage away from moisture and direct sunlight (dry tissues, diapers)
        TemperatureControlled = 2,  // Climate-controlled moderate temperature (wet wipes, disinfectants, natural oils)
        FoodGradeOdorFree = 3,      // Odor-isolated and food-grade compliant (table napkins, food-oil absorbent wipes)
        ChemicalIsolated = 4,       // Chemically isolated storage (chemical and grease absorbent pads/wipes)
        CleanroomDustFree = 5,      // Dust- and lint-isolated environment (lint-free wipes for laboratories)
        ElectronicsProtected = 6    // Shock- and moisture-protected storage (automatic and electronic dispensers)
    }
}
```

## File: Finex.Domain/Enums/Products/TrackingMode.cs
```csharp
namespace Finex.Domain.Enums.Products
{
    public enum TrackingMode
    {
        BatchOnly = 1,
        BatchAndExpiry = 2,
        Serial = 3
    }
}
```

## File: Finex.Domain/Enums/Warehouses/BinRole.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum BinRole
    {
        PalletReserve = 1,   // Upper rack levels for full closed pallets
        CartonPicking = 2,   // Ground/accessible levels for order picking
        BulkFloor = 3,       // Open floor slots for oversized pallets or hazardous drums
        ReceivingDock = 4,   // Inbound staging area from production or transfers
        DispatchStaging = 5  // Outbound lanes for CVRP truck loading
    }
}
```

## File: Finex.Domain/Enums/Warehouses/BinStatus.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum BinStatus
    {
        Available = 1,
        Full = 2,
        Blocked = 3,
        Quarantine = 4
    }
}
```

## File: Finex.Domain/Enums/Warehouses/RackSide.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum RackSide
    {
        Left = 1,
        Right = 2
    }
}
```

## File: Finex.Domain/Enums/Warehouses/StockTransferStatus.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum StockTransferStatus
    {
        Draft = 1,
        Allocated = 2,
        InTransit = 3,
        PartiallyReceived = 4,
        Completed = 5,
        Cancelled = 6
    }
}
```

## File: Finex.Domain/Enums/Warehouses/StorageVelocityClass.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum StorageVelocityClass
    {
        FastA = 1,   // High-turnover items placed closest to docks (ABC - Class A)
        MediumB = 2, // Moderate-turnover items (ABC - Class B)
        SlowC = 3    // Low-turnover items placed in deeper aisles (ABC - Class C)
    }
}
```

## File: Finex.Domain/Enums/Warehouses/WarehouseStatus.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum WarehouseStatus
    {
        Active = 1,
        Maintenance = 2,
        Closed = 3
    }
}
```

## File: Finex.Domain/Enums/Warehouses/WarehouseType.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum WarehouseType
    {
        PlantBuffer = 1,        // On-site staging buffer attached to a manufacturing plant
        DistributionCenter = 2  // Regional storage and order fulfillment warehouse
    }
}
```

## File: Finex.Domain/ValueObjects/Catalog/CategoryAttributeDefinition.cs
```csharp
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Finex.Domain.Enums.Catalog;

namespace Finex.Domain.ValueObjects.Catalog;

public sealed record CategoryAttributeDefinition
{
    public const int MaxKeyLength = 50;
    public const int MaxLabelLength = 100;
    public const int MaxUnitLength = 20;
    public const int MaxAllowedValuesCount = 50;
    public const int MaxAllowedValueLength = 100;

    private static readonly Regex ValidKeyRegex = new(
        "^[a-zA-Z][a-zA-Z0-9_]{1,49}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string Key { get; }
    public string Label { get; }
    public AttributeDataType DataType { get; }
    public bool IsRequired { get; }
    public string? Unit { get; }
    public IReadOnlyList<string>? AllowedValues { get; }

    private CategoryAttributeDefinition()
    {
        Key = string.Empty;
        Label = string.Empty;
    }

    [JsonConstructor]
    public CategoryAttributeDefinition(
        string key,
        string label,
        AttributeDataType dataType,
        bool isRequired,
        string? unit = null,
        IReadOnlyList<string>? allowedValues = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Attribute key cannot be empty.", nameof(key));

        var trimmedKey = key.Trim();
        if (trimmedKey.Length > MaxKeyLength || !ValidKeyRegex.IsMatch(trimmedKey))
            throw new ArgumentException(
                $"Attribute key '{trimmedKey}' must be 2-{MaxKeyLength} chars, start with an English letter, and contain only letters, numbers, or underscores.",
                nameof(key));

        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Attribute label cannot be empty.", nameof(label));

        var trimmedLabel = label.Trim();
        if (trimmedLabel.Length > MaxLabelLength)
            throw new ArgumentException($"Attribute label cannot exceed {MaxLabelLength} characters.", nameof(label));

        if (!Enum.IsDefined(dataType))
            throw new ArgumentOutOfRangeException(nameof(dataType), "Invalid attribute data type.");

        string? trimmedUnit = null;
        if (!string.IsNullOrWhiteSpace(unit))
        {
            trimmedUnit = unit.Trim();
            if (trimmedUnit.Length > MaxUnitLength)
                throw new ArgumentException($"Attribute unit cannot exceed {MaxUnitLength} characters.", nameof(unit));
        }

        Key = trimmedKey;
        Label = trimmedLabel;
        DataType = dataType;
        IsRequired = isRequired;
        Unit = trimmedUnit;

        if (allowedValues is not null)
        {
            if (dataType != AttributeDataType.String)
                throw new ArgumentException("AllowedValues can only be defined for String attributes.", nameof(allowedValues));

            var normalizedAllowed = allowedValues
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => v.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (normalizedAllowed.Count == 0)
                throw new ArgumentException("AllowedValues cannot be empty when specified.", nameof(allowedValues));

            if (normalizedAllowed.Count > MaxAllowedValuesCount)
                throw new ArgumentException($"AllowedValues cannot exceed {MaxAllowedValuesCount} options.", nameof(allowedValues));

            if (normalizedAllowed.Any(v => v.Length > MaxAllowedValueLength))
                throw new ArgumentException($"Each option in AllowedValues cannot exceed {MaxAllowedValueLength} characters.", nameof(allowedValues));

            AllowedValues = normalizedAllowed.AsReadOnly();
        }
    }
}
```

## File: Finex.Domain/ValueObjects/Catalog/CategoryAttributeSchema.cs
```csharp
using System.Text.Json.Serialization;

namespace Finex.Domain.ValueObjects.Catalog;

public sealed record CategoryAttributeSchema
{
    public const int MaxAttributesPerCategory = 30;

    public IReadOnlyList<CategoryAttributeDefinition> Attributes { get; }

    private CategoryAttributeSchema()
    {
        Attributes = [];
    }

    [JsonConstructor]
    public CategoryAttributeSchema(IReadOnlyList<CategoryAttributeDefinition> attributes)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        if (attributes.Count == 0)
            throw new ArgumentException("Schema must contain at least one attribute definition.", nameof(attributes));

        if (attributes.Count > MaxAttributesPerCategory)
            throw new ArgumentException($"Schema cannot contain more than {MaxAttributesPerCategory} attributes.", nameof(attributes));

        var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var attr in attributes)
        {
            if (!seenKeys.Add(attr.Key))
                throw new ArgumentException($"Duplicate attribute key '{attr.Key}' in category schema.", nameof(attributes));
        }

        Attributes = attributes.ToList().AsReadOnly();
    }
}
```

## File: Finex.Domain/ValueObjects/Products/PhysicalProperties.cs
```csharp
using Finex.Domain.Enums.Products;

namespace Finex.Domain.ValueObjects.Products;

public sealed record PhysicalProperties
{
    public decimal GrossWeightGrams { get; private set; }
    public decimal NetWeightGrams { get; private set; }

    public decimal LengthCm { get; private set; }
    public decimal WidthCm { get; private set; }
    public decimal HeightCm { get; private set; }
    public decimal VolumeCm3 { get; private set; }

    public PackagingType PackagingType { get; private set; }
    public int PackCapacity { get; private set; }
    public int? CartonsPerPallet { get; private set; }
    public StorageZoneType StorageZone { get; private set; }

    private PhysicalProperties() { }

    public PhysicalProperties(
        decimal grossWeightGrams,
        decimal netWeightGrams,
        decimal lengthCm,
        decimal widthCm,
        decimal heightCm,
        PackagingType packagingType,
        int packCapacity,
        StorageZoneType storageZone,
        int? cartonsPerPallet = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(netWeightGrams);
        ArgumentOutOfRangeException.ThrowIfLessThan(grossWeightGrams, netWeightGrams);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lengthCm);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(widthCm);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(heightCm);
        ArgumentOutOfRangeException.ThrowIfLessThan(packCapacity, 1);

        if (cartonsPerPallet.HasValue)
            ArgumentOutOfRangeException.ThrowIfLessThan(cartonsPerPallet.Value, 1);

        if (!Enum.IsDefined(packagingType))
            throw new ArgumentOutOfRangeException(nameof(packagingType), "Invalid packaging type.");

        if (!Enum.IsDefined(storageZone))
            throw new ArgumentOutOfRangeException(nameof(storageZone), "Invalid storage zone.");

        GrossWeightGrams = grossWeightGrams;
        NetWeightGrams = netWeightGrams;
        LengthCm = lengthCm;
        WidthCm = widthCm;
        HeightCm = heightCm;
        VolumeCm3 = Math.Round(lengthCm * widthCm * heightCm, 2);
        PackagingType = packagingType;
        PackCapacity = packCapacity;
        CartonsPerPallet = cartonsPerPallet;
        StorageZone = storageZone;
    }
}
```

## File: Finex.Domain/Finex.Domain.csproj
```
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <Compile Remove="Common\**" />
    <Compile Remove="Exceptions\**" />
    <EmbeddedResource Remove="Common\**" />
    <EmbeddedResource Remove="Exceptions\**" />
    <None Remove="Common\**" />
    <None Remove="Exceptions\**" />
  </ItemGroup>

</Project>
```

## File: Finex.Infrastructure/Background/ResilientBackgroundService.cs
```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Finex.Infrastructure.Background
{
    public abstract class ResilientBackgroundService(
    ILogger logger,
    TimeSpan? failureBackoff = null) : BackgroundService
    {
        private static readonly ActivitySource BackgroundActivitySource = new("Finex.WMS.API.BackgroundWorkers");
        private readonly TimeSpan _backoff = failureBackoff ?? TimeSpan.FromSeconds(5);

        protected abstract string WorkerName { get; }

        protected abstract Task ExecuteIterationAsync(CancellationToken stoppingToken);

        protected override sealed async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Background worker {WorkerName} started.", WorkerName);

            while (!stoppingToken.IsCancellationRequested)
            {
                using Activity? activity = BackgroundActivitySource.StartActivity(
                    $"{WorkerName}.Iteration",
                    ActivityKind.Internal);

                try
                {
                    await ExecuteIterationAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    activity?.SetTag("exception.type", ex.GetType().FullName);

                    logger.LogError(
                        ex,
                        "Unhandled error in background worker {WorkerName}. Retrying after {BackoffSeconds}s.",
                        WorkerName,
                        _backoff.TotalSeconds);

                    try
                    {
                        await Task.Delay(_backoff, stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                }
            }

            logger.LogInformation("Background worker {WorkerName} stopped gracefully.", WorkerName);
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Catalog/ProductCategoryConfiguration.cs
```csharp
using Finex.Domain.Entities.Catalog;
using Finex.Domain.ValueObjects.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Finex.Infrastructure.Persistence.Configurations.Catalog
{
    public sealed class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.ToTable("ProductCategories", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_ProductCategories_NoSelfParent",
                    "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                tableBuilder.HasCheckConstraint(
                    "CK_ProductCategories_ValidLevel",
                    "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
            });

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Code)
                 .IsRequired()
                 .IsUnicode(false)
                 .HasMaxLength(50);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.Property(c => c.Level)
                .IsRequired();

            builder.Property(c => c.IsActive)
                .IsRequired();

            builder.Property(c => c.CreatedAtUtc)
                .IsRequired();

            builder.Property(c => c.UpdatedAtUtc);

            builder.HasIndex(c => c.Code)
                .IsUnique()
                .HasDatabaseName("UX_ProductCategories_Code");

            builder.HasIndex(c => c.Name)
                .IsUnique()
                .HasFilter("[ParentCategoryId] IS NULL")
                .HasDatabaseName("UX_ProductCategories_RootName");

            builder.HasIndex(c => new { c.ParentCategoryId, c.Name })
                .IsUnique()
                .HasFilter("[ParentCategoryId] IS NOT NULL")
                .HasDatabaseName("UX_ProductCategories_ParentId_Name");

            builder.HasIndex(c => c.ParentCategoryId)
                .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

            builder.HasIndex(c => new { c.IsActive, c.Level, c.ParentCategoryId })
                .HasFilter("[IsActive] = 1")
                .HasDatabaseName("IX_ProductCategories_ActiveHierarchy");

            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            var schemaJsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                Converters = { new JsonStringEnumConverter() }
            };

            var schemaConverter = new ValueConverter<CategoryAttributeSchema?, string?>(
                v => v == null ? null : JsonSerializer.Serialize(v, schemaJsonOptions),
                v => string.IsNullOrWhiteSpace(v) ? null : JsonSerializer.Deserialize<CategoryAttributeSchema>(v, schemaJsonOptions));

            var schemaComparer = new ValueComparer<CategoryAttributeSchema?>(
                (a, b) => JsonSerializer.Serialize(a, schemaJsonOptions) == JsonSerializer.Serialize(b, schemaJsonOptions),
                v => v == null ? 0 : JsonSerializer.Serialize(v, schemaJsonOptions).GetHashCode(),
                v => v == null ? null : JsonSerializer.Deserialize<CategoryAttributeSchema>(JsonSerializer.Serialize(v, schemaJsonOptions), schemaJsonOptions));

            builder.Property(c => c.AttributeSchema)
               .HasColumnType("json")
               .HasConversion(schemaConverter, schemaComparer)
               .IsRequired(false);
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Production/ProducedLineConfiguration.cs
```csharp
using Finex.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Production
{
    public sealed class ProducedLineConfiguration : IEntityTypeConfiguration<ProducedLine>
    {
        public void Configure(EntityTypeBuilder<ProducedLine> builder)
        {
            builder.ToTable("ProducedLines");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Sku)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.UnitName)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.UnitBarcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            builder.HasMany(x => x.SsccBarcodes)
                .WithOne(b => b.ProducedLine)
                .HasForeignKey(b => b.ProducedLineId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Production/ProducedLineSsccBarcodeConfiguration.cs
```csharp
using Finex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Production;

public sealed class ProducedLineSsccBarcodeConfiguration : IEntityTypeConfiguration<ProducedLineSsccBarcode>
{
    public void Configure(EntityTypeBuilder<ProducedLineSsccBarcode> builder)
    {
        builder.ToTable("ProducedLineSsccBarcodes", table =>
        {
            table.HasCheckConstraint(
                "CK_ProducedLineSsccBarcodes_ValidUnitsQuantity",
                "[UnitsQuantity] >= 1");

            table.HasCheckConstraint(
                "CK_ProducedLineSsccBarcodes_NoSelfParent",
                "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

            table.HasCheckConstraint(
                "CK_ProducedLineSsccBarcodes_PalletIsRoot",
                "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SsccBarcode)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.UnitType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.UnitsQuantity)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasOne(x => x.ParentSscc)
            .WithMany(x => x.ChildContainers)
            .HasForeignKey(x => x.ParentSsccId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SsccBarcode)
            .IsUnique()
            .HasFilter("[IsActive] = 1")
            .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc");

        builder.HasIndex(x => x.ParentSsccId)
            .HasFilter("[ParentSsccId] IS NOT NULL")
            .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId");

        builder.HasIndex(x => new { x.ProducedLineId, x.ParentSsccId })
            .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Production/ShiftProductionConfiguration.cs
```csharp
using Finex.Domain.Entities.Production;
using Finex.Domain.Enums.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Production;

public sealed class ShiftProductionReportConfiguration : IEntityTypeConfiguration<ShiftProductionReport>
{
    public void Configure(EntityTypeBuilder<ShiftProductionReport> builder)
    {
        builder.ToTable("ShiftProductionReports");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PlantCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.LineCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ShiftCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ShiftSupervisorCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasDefaultValue(ShiftReportStatus.PendingReview)
            .IsRequired();

        builder.Property(x => x.RevisionNumber)
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(500);

        builder.Property(x => x.ReviewedBy)
            .HasMaxLength(100);

        builder.HasIndex(x => new { x.PlantCode, x.LineCode, x.ProductionDate, x.ShiftCode })
            .IsUnique()
            .HasFilter("[Status] <> 3")
            .HasDatabaseName("UX_ShiftProductionReports_ActiveShift");

        builder.HasOne(x => x.SupersededByReport)
            .WithMany()
            .HasForeignKey(x => x.SupersededByReportId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.ProducedLines)
            .WithOne(p => p.ShiftProductionReport)
            .HasForeignKey(p => p.ShiftProductionReportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Products/ProductConfiguration.cs
```csharp
using Finex.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace Finex.Infrastructure.Persistence.Configurations.Products;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    private static readonly JsonSerializerOptions SpecsJsonOptions = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", table =>
        {
            table.HasCheckConstraint(
                "CK_Products_ValidWeights",
                "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");

            table.HasCheckConstraint(
                "CK_Products_ValidDimensions",
                "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

            table.HasCheckConstraint(
                "CK_Products_ValidPackCapacity",
                "[PackCapacity] >= 1");

            table.HasCheckConstraint(
                "CK_Products_ValidShelfLife",
                "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

            table.HasCheckConstraint(
                "CK_Products_ValidMaxStackLayers",
                "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

            table.HasCheckConstraint(
                "CK_Products_ValidMinStockLevel",
                "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

            table.HasCheckConstraint(
                "CK_Products_DistinctBarcodes",
                "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

            table.HasCheckConstraint(
                "CK_Products_ValidCartonsPerPallet",
                "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku).HasMaxLength(64).IsRequired();
        builder.Property(p => p.UnitBarcode).HasMaxLength(64).IsRequired(false);
        builder.Property(p => p.CartonBarcode).HasMaxLength(64).IsRequired(false);
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(1000).IsRequired(false);

        builder.Property(p => p.TrackingMode).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(p => p.ShelfLifeDays).IsRequired(false);
        builder.Property(p => p.MaxStackLayers).IsRequired(false);
        builder.Property(p => p.MinStockLevel).IsRequired(false);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(30).IsRequired();

        builder.Property(p => p.CreatedAtUtc).IsRequired();
        builder.Property(p => p.UpdatedAtUtc).IsRequired(false);
        builder.Property(p => p.RowVersion).IsRowVersion();

        builder.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(p => p.PhysicalProperties, phys =>
        {
            phys.Property(x => x.GrossWeightGrams).HasColumnName("GrossWeightGrams").HasPrecision(12, 2).IsRequired();
            phys.Property(x => x.NetWeightGrams).HasColumnName("NetWeightGrams").HasPrecision(12, 2).IsRequired();
            phys.Property(x => x.LengthCm).HasColumnName("LengthCm").HasPrecision(10, 2).IsRequired();
            phys.Property(x => x.WidthCm).HasColumnName("WidthCm").HasPrecision(10, 2).IsRequired();
            phys.Property(x => x.HeightCm).HasColumnName("HeightCm").HasPrecision(10, 2).IsRequired();
            phys.Property(x => x.VolumeCm3)
                .HasColumnName("VolumeCm3")
                .HasPrecision(18, 2)
                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", stored: true)
                .ValueGeneratedOnAddOrUpdate();
            phys.Property(x => x.PackagingType).HasColumnName("PackagingType").HasConversion<string>().HasMaxLength(30).IsRequired();
            phys.Property(x => x.PackCapacity).HasColumnName("PackCapacity").IsRequired();
            phys.Property(x => x.CartonsPerPallet).HasColumnName("CartonsPerPallet").IsRequired(false);
            phys.Property(x => x.StorageZone).HasColumnName("StorageZone").HasConversion<string>().HasMaxLength(30).IsRequired();
        });

        builder.Navigation(p => p.PhysicalProperties).IsRequired();

        var specsConverter = new ValueConverter<Dictionary<string, object?>, string>(
            v => JsonSerializer.Serialize(v, SpecsJsonOptions),
            v => DeserializeSpecs(v));

        var specsComparer = new ValueComparer<Dictionary<string, object?>>(
            (a, b) => AreSpecsEqual(a, b),
            v => ComputeSpecsHashCode(v),
            v => new Dictionary<string, object?>(v, StringComparer.OrdinalIgnoreCase));

        builder.Property(p => p.TechnicalSpecs)
            .HasColumnType("json")
            .HasConversion(specsConverter, specsComparer)
            .IsRequired();

        builder.HasIndex(p => p.Sku)
            .IsUnique()
            .HasDatabaseName("UX_Products_Sku");

        builder.HasIndex(p => p.UnitBarcode)
            .IsUnique()
            .HasFilter("[UnitBarcode] IS NOT NULL")
            .HasDatabaseName("UX_Products_UnitBarcode");

        builder.HasIndex(p => p.CartonBarcode)
            .IsUnique()
            .HasFilter("[CartonBarcode] IS NOT NULL")
            .HasDatabaseName("UX_Products_CartonBarcode");

        builder.HasIndex(p => new { p.Name, p.Id })
            .IncludeProperties(p => new
            {
                p.CategoryId,
                p.Status,
                p.Sku,
                p.UnitBarcode,
                p.CartonBarcode,
                p.TrackingMode
            })
            .HasDatabaseName("IX_Products_Name_Id");

        builder.HasIndex(p => new { p.Status, p.CategoryId, p.Name, p.Id })
            .IncludeProperties(p => new
            {
                p.Sku,
                p.UnitBarcode,
                p.CartonBarcode,
                p.TrackingMode
            })
            .HasDatabaseName("IX_Products_Status_Category_Name_Id");
    }

    private static bool AreSpecsEqual(Dictionary<string, object?>? a, Dictionary<string, object?>? b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null || a.Count != b.Count)
            return false;

        foreach (var (key, valA) in a)
        {
            if (!b.TryGetValue(key, out var valB) || !Equals(valA, valB))
                return false;
        }

        return true;
    }

    private static int ComputeSpecsHashCode(Dictionary<string, object?>? specs)
    {
        if (specs is null || specs.Count == 0)
            return 0;

        var entriesHash = 0;
        foreach (var (key, val) in specs)
        {
            var entryHash = HashCode.Combine(
                StringComparer.OrdinalIgnoreCase.GetHashCode(key),
                val);
            entriesHash ^= entryHash;
        }

        return HashCode.Combine(specs.Count, entriesHash);
    }

    private static Dictionary<string, object?> DeserializeSpecs(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        var raw = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, SpecsJsonOptions)
                  ?? new Dictionary<string, JsonElement>();

        var result = new Dictionary<string, object?>(raw.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var (key, element) in raw)
        {
            result[key] = element.ValueKind switch
            {
                JsonValueKind.String => element.GetString(),
                JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDecimal(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null
            };
        }

        return result;
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/BinStockItemConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class BinStockItemConfiguration : IEntityTypeConfiguration<BinStockItem>
    {
        public void Configure(EntityTypeBuilder<BinStockItem> builder)
        {
            builder.ToTable("BinStockItems", t =>
            {
                t.HasCheckConstraint(
                    "CK_BinStockItems_Quantities",
                    "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");

                t.HasCheckConstraint(
                    "CK_BinStockItems_Dates",
                    "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
            });

            builder.HasKey(s => s.Id);

            builder.Property(s => s.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Ignore(s => s.AvailableQuantity);

            builder.HasOne(s => s.StorageBin)
                .WithMany(b => b.StockItems)
                .HasForeignKey(s => s.StorageBinId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.SsccBarcode)
                .WithMany()
                .HasForeignKey(s => s.SsccBarcodeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new { s.ProductId, s.ExpiryDate });

            builder.HasIndex(s => new { s.StorageBinId, s.ProductId });

            builder.HasIndex(s => s.SsccBarcodeId)
                .IsUnique()
                .HasFilter("[SsccBarcodeId] IS NOT NULL");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/StockTransferItemConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class StockTransferItemConfiguration : IEntityTypeConfiguration<StockTransferItem>
    {
        public void Configure(EntityTypeBuilder<StockTransferItem> builder)
        {
            builder.ToTable("StockTransferItems", t =>
            {
                t.HasCheckConstraint(
                    "CK_StockTransferItems_Quantities",
                    "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");

                t.HasCheckConstraint(
                    "CK_StockTransferItems_Dates",
                    "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
            });

            builder.HasKey(i => i.Id);

            builder.Property(i => i.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Ignore(i => i.PendingQuantity);

            builder.HasOne(i => i.StockTransferOrder)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.StockTransferOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.SsccBarcode)
                .WithMany()
                .HasForeignKey(i => i.SsccBarcodeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.SourceBin)
                .WithMany()
                .HasForeignKey(i => i.SourceBinId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => new { i.StockTransferOrderId, i.ProductId });

            builder.HasIndex(i => i.SsccBarcodeId)
                .HasFilter("[SsccBarcodeId] IS NOT NULL");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/StockTransferOrderConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class StockTransferOrderConfiguration : IEntityTypeConfiguration<StockTransferOrder>
    {
        public void Configure(EntityTypeBuilder<StockTransferOrder> builder)
        {
            builder.ToTable("StockTransferOrders", t =>
            {
                t.HasCheckConstraint(
                    "CK_StockTransferOrders_DifferentWarehouses",
                    "[SourceWarehouseId] <> [DestinationWarehouseId]");

                t.HasCheckConstraint(
                    "CK_StockTransferOrders_Status",
                    "[Status] IN (1, 2, 3, 4, 5, 6)");

                t.HasCheckConstraint(
                    "CK_StockTransferOrders_ArrivalSequence",
                    "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");
            });

            builder.HasKey(o => o.Id);

            builder.Property(o => o.TransferNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(o => o.Status)
                .IsRequired();

            builder.Property(o => o.DispatchedByUserId)
                .HasMaxLength(450);

            builder.Property(o => o.ReceivedByUserId)
                .HasMaxLength(450);

            builder.Property(o => o.RowVersion)
                .IsRowVersion();

            builder.HasOne(o => o.SourceWarehouse)
                .WithMany()
                .HasForeignKey(o => o.SourceWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.DestinationWarehouse)
                .WithMany()
                .HasForeignKey(o => o.DestinationWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(o => o.TransferNumber)
                .IsUnique();

            builder.HasIndex(o => new { o.DestinationWarehouseId, o.Status });

            builder.HasIndex(o => new { o.SourceWarehouseId, o.Status });

            builder.HasIndex(o => o.TripId)
                .HasFilter("[TripId] IS NOT NULL");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/StorageBinConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses;

public sealed class StorageBinConfiguration : IEntityTypeConfiguration<StorageBin>
{
    public void Configure(EntityTypeBuilder<StorageBin> builder)
    {
        builder.ToTable("StorageBins", t =>
        {
            t.HasCheckConstraint(
                "CK_StorageBins_LevelAndBin",
                "[LevelNumber] >= 1 AND [BinNumber] >= 1");

            t.HasCheckConstraint(
                "CK_StorageBins_Dimensions",
                "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

            t.HasCheckConstraint(
                "CK_StorageBins_MaxWeight",
                "[MaxWeightGrams] > 0");

            t.HasCheckConstraint(
                "CK_StorageBins_WeightCapacity",
                "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");

            t.HasCheckConstraint(
                "CK_StorageBins_VolumeCapacity",
                "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");

            t.HasCheckConstraint(
                "CK_StorageBins_BinRole",
                "[BinRole] IN (1, 2, 3, 4, 5)");

            t.HasCheckConstraint(
                "CK_StorageBins_Status",
                "[Status] IN (1, 2, 3, 4)");
        });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.BinCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(b => b.LocationBarcode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.BinRole)
            .IsRequired();

        builder.Property(b => b.Status)
            .IsRequired();

        builder.Property(b => b.RowVersion)
            .IsRowVersion();

        builder.Ignore(b => b.TotalVolumeCm3);
        builder.Ignore(b => b.AvailableWeightGrams);
        builder.Ignore(b => b.AvailableVolumeCm3);

        builder.HasOne(b => b.WarehouseRack)
            .WithMany(r => r.Bins)
            .HasForeignKey(b => b.WarehouseRackId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => b.LocationBarcode)
            .IsUnique()
            .HasDatabaseName("UX_StorageBins_LocationBarcode");

        builder.HasIndex(b => new { b.WarehouseRackId, b.LevelNumber, b.BinNumber })
            .IsUnique();

        builder.HasIndex(b => new { b.BinRole, b.Status });
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/WarehouseAisleConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseAisleConfiguration : IEntityTypeConfiguration<WarehouseAisle>
    {
        public void Configure(EntityTypeBuilder<WarehouseAisle> builder)
        {
            builder.ToTable("WarehouseAisles", t =>
            {
                t.HasCheckConstraint(
                    "CK_WarehouseAisles_EntranceDistance",
                    "[EntranceDistanceFromDockMeters] >= 0");

                t.HasCheckConstraint(
                    "CK_WarehouseAisles_Width",
                    "[AisleWidthCm] > 0");
            });

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(a => a.EntranceDistanceFromDockMeters)
                .HasPrecision(8, 2);

            builder.HasOne(a => a.WarehouseZone)
                .WithMany(z => z.Aisles)
                .HasForeignKey(a => a.WarehouseZoneId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.WarehouseZoneId, a.Code })
                .IsUnique();
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/WarehouseConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses;

public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses", t =>
        {
            t.HasCheckConstraint(
                "CK_Warehouses_OperatingHours",
                "[OperatingEndTime] <> [OperatingStartTime]");

            t.HasCheckConstraint(
                "CK_Warehouses_WarehouseType",
                "[WarehouseType] IN (1, 2)");

            t.HasCheckConstraint(
                "CK_Warehouses_PlantBufferLinkage",
                "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

            t.HasCheckConstraint(
                "CK_Warehouses_Status",
                "[Status] IN (1, 2, 3)");

            t.HasCheckConstraint(
                "CK_Warehouses_Latitude",
                "[Latitude] >= -90 AND [Latitude] <= 90");

            t.HasCheckConstraint(
                "CK_Warehouses_Longitude",
                "[Longitude] >= -180 AND [Longitude] <= 180");
        });

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Code)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(w => w.WarehouseType)
            .IsRequired();

        builder.Property(w => w.PlantCode)
            .HasMaxLength(30);

        builder.Property(w => w.Governorate)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(w => w.Latitude)
            .HasPrecision(10, 8);

        builder.Property(w => w.Longitude)
            .HasPrecision(11, 8);

        builder.Property(w => w.OperatingStartTime)
            .IsRequired();

        builder.Property(w => w.OperatingEndTime)
            .IsRequired();

        builder.Property(w => w.Status)
            .IsRequired();

        builder.Property(w => w.RowVersion)
            .IsRowVersion();

        builder.Ignore(w => w.IsOperational);

        builder.HasIndex(w => w.Code)
            .IsUnique()
            .HasDatabaseName("UX_Warehouses_Code");

        builder.HasIndex(w => w.PlantCode)
            .IsUnique()
            .HasFilter("[PlantCode] IS NOT NULL")
            .HasDatabaseName("UX_Warehouses_PlantCode");

        builder.HasIndex(w => new { w.Governorate, w.Status });
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/WarehouseRackConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseRackConfiguration : IEntityTypeConfiguration<WarehouseRack>
    {
        public void Configure(EntityTypeBuilder<WarehouseRack> builder)
        {
            builder.ToTable("WarehouseRacks", t =>
            {
                t.HasCheckConstraint(
                    "CK_WarehouseRacks_Side",
                    "[Side] IN (1, 2)");

                t.HasCheckConstraint(
                    "CK_WarehouseRacks_TotalDistance",
                    "[TotalDistanceFromDockMeters] >= 0");

                t.HasCheckConstraint(
                    "CK_WarehouseRacks_MaxLoadWeight",
                    "[MaxLoadWeightGrams] > 0");
            });

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Code)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(r => r.Side)
                .IsRequired();

            builder.Property(r => r.TotalDistanceFromDockMeters)
                .HasPrecision(8, 2);

            builder.HasOne(r => r.WarehouseAisle)
                .WithMany(a => a.Racks)
                .HasForeignKey(r => r.WarehouseAisleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => new { r.WarehouseAisleId, r.Code })
                .IsUnique();
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Configurations/Warehouses/WarehouseZoneConfiguration.cs
```csharp
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseZoneConfiguration : IEntityTypeConfiguration<WarehouseZone>
    {
        public void Configure(EntityTypeBuilder<WarehouseZone> builder)
        {
            builder.ToTable("WarehouseZones", t =>
            {
                t.HasCheckConstraint(
                    "CK_WarehouseZones_ZoneType",
                    "[ZoneType] IN (1, 2, 3, 4, 5, 6)");

                t.HasCheckConstraint(
                    "CK_WarehouseZones_VelocityClass",
                    "[VelocityClass] IN (1, 2, 3)");
            });

            builder.HasKey(z => z.Id);

            builder.Property(z => z.Code)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(z => z.Name)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(z => z.ZoneType)
                .IsRequired();

            builder.Property(z => z.VelocityClass)
                .IsRequired();

            builder.HasOne(z => z.Warehouse)
                .WithMany(w => w.Zones)
                .HasForeignKey(z => z.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(z => new { z.WarehouseId, z.Code })
                .IsUnique();

            builder.HasIndex(z => new { z.WarehouseId, z.ZoneType, z.VelocityClass });
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261121152954_InitialProductionSchema.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialProductionSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShiftProductionReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LineCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ShiftCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ShiftStartedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ShiftEndedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ShiftSupervisorCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftProductionReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProducedLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sku = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    UnitName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UnitBarcode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ShiftProductionReportId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducedLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProducedLines_ShiftProductionReports_ShiftProductionReportId",
                        column: x => x.ShiftProductionReportId,
                        principalTable: "ShiftProductionReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProducedLineSsccBarcodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SsccBarcode = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ProducedLineId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducedLineSsccBarcodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProducedLineSsccBarcodes_ProducedLines_ProducedLineId",
                        column: x => x.ProducedLineId,
                        principalTable: "ProducedLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLines_ShiftProductionReportId",
                table: "ProducedLines",
                column: "ShiftProductionReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId",
                table: "ProducedLineSsccBarcodes",
                column: "ProducedLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_SsccBarcode",
                table: "ProducedLineSsccBarcodes",
                column: "SsccBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShiftProductionReports_PlantCode_LineCode_ProductionDate_ShiftCode",
                table: "ShiftProductionReports",
                columns: new[] { "PlantCode", "LineCode", "ProductionDate", "ShiftCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProducedLineSsccBarcodes");

            migrationBuilder.DropTable(
                name: "ProducedLines");

            migrationBuilder.DropTable(
                name: "ShiftProductionReports");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261121152954_InitialProductionSchema.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261121152954_InitialProductionSchema")]
    partial class InitialProductionSchema
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("ProducedLineId");

                    b.HasIndex("SsccBarcode")
                        .IsUnique();

                    b.ToTable("ProducedLineSsccBarcodes", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.HasKey("Id");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique();

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261123172348_AddShiftReportReviewLifecycle.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShiftReportReviewLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShiftProductionReports_PlantCode_LineCode_ProductionDate_ShiftCode",
                table: "ShiftProductionReports");

            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_SsccBarcode",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "ShiftProductionReports",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReviewedAtUtc",
                table: "ShiftProductionReports",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedBy",
                table: "ShiftProductionReports",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RevisionNumber",
                table: "ShiftProductionReports",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ShiftProductionReports",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "SupersededByReportId",
                table: "ShiftProductionReports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ProducedLineSsccBarcodes",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShiftProductionReports_SupersededByReportId",
                table: "ShiftProductionReports",
                column: "SupersededByReportId");

            migrationBuilder.CreateIndex(
                name: "UX_ShiftProductionReports_ActiveShift",
                table: "ShiftProductionReports",
                columns: new[] { "PlantCode", "LineCode", "ProductionDate", "ShiftCode" },
                unique: true,
                filter: "[Status] <> 3");

            migrationBuilder.CreateIndex(
                name: "UX_ProducedLineSsccBarcodes_ActiveSscc",
                table: "ProducedLineSsccBarcodes",
                column: "SsccBarcode",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftProductionReports_ShiftProductionReports_SupersededByReportId",
                table: "ShiftProductionReports",
                column: "SupersededByReportId",
                principalTable: "ShiftProductionReports",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftProductionReports_ShiftProductionReports_SupersededByReportId",
                table: "ShiftProductionReports");

            migrationBuilder.DropIndex(
                name: "IX_ShiftProductionReports_SupersededByReportId",
                table: "ShiftProductionReports");

            migrationBuilder.DropIndex(
                name: "UX_ShiftProductionReports_ActiveShift",
                table: "ShiftProductionReports");

            migrationBuilder.DropIndex(
                name: "UX_ProducedLineSsccBarcodes_ActiveSscc",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "ShiftProductionReports");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "ShiftProductionReports");

            migrationBuilder.DropColumn(
                name: "ReviewedBy",
                table: "ShiftProductionReports");

            migrationBuilder.DropColumn(
                name: "RevisionNumber",
                table: "ShiftProductionReports");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ShiftProductionReports");

            migrationBuilder.DropColumn(
                name: "SupersededByReportId",
                table: "ShiftProductionReports");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftProductionReports_PlantCode_LineCode_ProductionDate_ShiftCode",
                table: "ShiftProductionReports",
                columns: new[] { "PlantCode", "LineCode", "ProductionDate", "ShiftCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_SsccBarcode",
                table: "ProducedLineSsccBarcodes",
                column: "SsccBarcode",
                unique: true);
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261123172348_AddShiftReportReviewLifecycle.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261123172348_AddShiftReportReviewLifecycle")]
    partial class AddShiftReportReviewLifecycle
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("ProducedLineId");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProducedLineSsccBarcodes", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261124205035_AddProductCategoriesHierarchy.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductCategoriesHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Level = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ParentCategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategories", x => x.Id);
                    table.CheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");
                    table.CheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                    table.ForeignKey(
                        name: "FK_ProductCategories_ProductCategories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "ProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_ActiveHierarchy",
                table: "ProductCategories",
                columns: new[] { "IsActive", "Level", "ParentCategoryId" },
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_ParentCategoryId",
                table: "ProductCategories",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "UX_ProductCategories_Code",
                table: "ProductCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ProductCategories_ParentId_Name",
                table: "ProductCategories",
                columns: new[] { "ParentCategoryId", "Name" },
                unique: true,
                filter: "[ParentCategoryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_ProductCategories_RootName",
                table: "ProductCategories",
                column: "Name",
                unique: true,
                filter: "[ParentCategoryId] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductCategories");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261124205035_AddProductCategoriesHierarchy.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261124205035_AddProductCategoriesHierarchy")]
    partial class AddProductCategoriesHierarchy
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("ProducedLineId");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProducedLineSsccBarcodes", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261126190331_AddProductsAndCategorySchema.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductsAndCategorySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AttributeSchema",
                table: "ProductCategories",
                type: "json",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sku = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    UnitBarcode = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CartonBarcode = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    GrossWeightGrams = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    NetWeightGrams = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    LengthCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    WidthCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    HeightCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    VolumeCm3 = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, computedColumnSql: "ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", stored: true),
                    PackagingType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PackCapacity = table.Column<int>(type: "int", nullable: false),
                    StorageZone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TechnicalSpecs = table.Column<string>(type: "json", nullable: false),
                    TrackingMode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ShelfLifeDays = table.Column<int>(type: "int", nullable: true),
                    MaxStackLayers = table.Column<int>(type: "int", nullable: true),
                    MinStockLevel = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.CheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");
                    table.CheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");
                    table.CheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");
                    table.CheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");
                    table.CheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");
                    table.CheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");
                    table.CheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                    table.ForeignKey(
                        name: "FK_Products_ProductCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId_Status",
                table: "Products",
                columns: new[] { "CategoryId", "Status" });

            migrationBuilder.CreateIndex(
                name: "UX_Products_CartonBarcode",
                table: "Products",
                column: "CartonBarcode",
                unique: true,
                filter: "[CartonBarcode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Products_UnitBarcode",
                table: "Products",
                column: "UnitBarcode",
                unique: true,
                filter: "[UnitBarcode] IS NOT NULL");

            migrationBuilder.Sql("""
                CREATE JSON INDEX IX_Products_TechnicalSpecs_HotPaths
                ON Products (TechnicalSpecs)
                FOR ('$.plyCount', '$.pullCount', '$.foldType', '$.size', '$.phLevel');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS IX_Products_TechnicalSpecs_HotPaths ON Products;");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropColumn(
                name: "AttributeSchema",
                table: "ProductCategories");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261126190331_AddProductsAndCategorySchema.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261126190331_AddProductsAndCategorySchema")]
    partial class AddProductsAndCategorySchema
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("ProducedLineId");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProducedLineSsccBarcodes", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CartonBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<int?>("MaxStackLayers")
                        .HasColumnType("int");

                    b.Property<int?>("MinStockLevel")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int?>("ShelfLifeDays")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TechnicalSpecs")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("TrackingMode")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("UnitBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("CartonBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_CartonBarcode")
                        .HasFilter("[CartonBarcode] IS NOT NULL");

                    b.HasIndex("Sku")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_Sku");

                    b.HasIndex("UnitBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_UnitBarcode")
                        .HasFilter("[UnitBarcode] IS NOT NULL");

                    b.HasIndex("CategoryId", "Status")
                        .HasDatabaseName("IX_Products_CategoryId_Status");

                    b.ToTable("Products", null, t =>
                        {
                            t.HasCheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

                            t.HasCheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

                            t.HasCheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

                            t.HasCheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("AttributeSchema")
                        .HasColumnType("json");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Product", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "Category")
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.OwnsOne("Finex.Domain.ValueObjects.Catalog.PhysicalProperties", "PhysicalProperties", b1 =>
                        {
                            b1.Property<int>("ProductId")
                                .HasColumnType("int");

                            b1.Property<decimal>("GrossWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("GrossWeightGrams");

                            b1.Property<decimal>("HeightCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("HeightCm");

                            b1.Property<decimal>("LengthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("LengthCm");

                            b1.Property<decimal>("NetWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("NetWeightGrams");

                            b1.Property<int>("PackCapacity")
                                .HasColumnType("int")
                                .HasColumnName("PackCapacity");

                            b1.Property<string>("PackagingType")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("PackagingType");

                            b1.Property<string>("StorageZone")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("StorageZone");

                            b1.Property<decimal>("VolumeCm3")
                                .ValueGeneratedOnAddOrUpdate()
                                .HasPrecision(18, 2)
                                .HasColumnType("decimal(18,2)")
                                .HasColumnName("VolumeCm3")
                                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", true);

                            b1.Property<decimal>("WidthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("WidthCm");

                            b1.HasKey("ProductId");

                            b1.ToTable("Products");

                            b1.WithOwner()
                                .HasForeignKey("ProductId");
                        });

                    b.Navigation("Category");

                    b.Navigation("PhysicalProperties")
                        .IsRequired();
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261130135225_AddHierarchicalSsccContainers.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHierarchicalSsccContainers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.AddColumn<int>(
                name: "CartonsPerPallet",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitType",
                table: "ProducedLineSsccBarcodes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "UnitsQuantity",
                table: "ProducedLineSsccBarcodes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_ValidCartonsPerPallet",
                table: "Products",
                sql: "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                column: "ParentSsccId",
                filter: "[ParentSsccId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                columns: new[] { "ProducedLineId", "ParentSsccId" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_NoSelfParent",
                table: "ProducedLineSsccBarcodes",
                sql: "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_PalletIsRoot",
                table: "ProducedLineSsccBarcodes",
                sql: "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_ValidUnitsQuantity",
                table: "ProducedLineSsccBarcodes",
                sql: "[UnitsQuantity] >= 1");

            migrationBuilder.AddForeignKey(
                name: "FK_ProducedLineSsccBarcodes_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                column: "ParentSsccId",
                principalTable: "ProducedLineSsccBarcodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProducedLineSsccBarcodes_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_ValidCartonsPerPallet",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_NoSelfParent",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_PalletIsRoot",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_ValidUnitsQuantity",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "CartonsPerPallet",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "UnitsQuantity",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId",
                table: "ProducedLineSsccBarcodes",
                column: "ProducedLineId");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261130135225_AddHierarchicalSsccContainers.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261130135225_AddHierarchicalSsccContainers")]
    partial class AddHierarchicalSsccContainers
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int?>("ParentSsccId")
                        .HasColumnType("int");

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("UnitType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int>("UnitsQuantity")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId")
                        .HasFilter("[ParentSsccId] IS NOT NULL");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.HasIndex("ProducedLineId", "ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");

                    b.ToTable("ProducedLineSsccBarcodes", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_NoSelfParent", "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_PalletIsRoot", "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_ValidUnitsQuantity", "[UnitsQuantity] >= 1");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CartonBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<int?>("MaxStackLayers")
                        .HasColumnType("int");

                    b.Property<int?>("MinStockLevel")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int?>("ShelfLifeDays")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TechnicalSpecs")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("TrackingMode")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("UnitBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("CartonBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_CartonBarcode")
                        .HasFilter("[CartonBarcode] IS NOT NULL");

                    b.HasIndex("Sku")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_Sku");

                    b.HasIndex("UnitBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_UnitBarcode")
                        .HasFilter("[UnitBarcode] IS NOT NULL");

                    b.HasIndex("CategoryId", "Status")
                        .HasDatabaseName("IX_Products_CategoryId_Status");

                    b.ToTable("Products", null, t =>
                        {
                            t.HasCheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

                            t.HasCheckConstraint("CK_Products_ValidCartonsPerPallet", "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

                            t.HasCheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

                            t.HasCheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("AttributeSchema")
                        .HasColumnType("json");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "ParentSscc")
                        .WithMany("ChildContainers")
                        .HasForeignKey("ParentSsccId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ParentSscc");

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Product", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "Category")
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.OwnsOne("Finex.Domain.ValueObjects.Catalog.PhysicalProperties", "PhysicalProperties", b1 =>
                        {
                            b1.Property<int>("ProductId")
                                .HasColumnType("int");

                            b1.Property<int?>("CartonsPerPallet")
                                .HasColumnType("int")
                                .HasColumnName("CartonsPerPallet");

                            b1.Property<decimal>("GrossWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("GrossWeightGrams");

                            b1.Property<decimal>("HeightCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("HeightCm");

                            b1.Property<decimal>("LengthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("LengthCm");

                            b1.Property<decimal>("NetWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("NetWeightGrams");

                            b1.Property<int>("PackCapacity")
                                .HasColumnType("int")
                                .HasColumnName("PackCapacity");

                            b1.Property<string>("PackagingType")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("PackagingType");

                            b1.Property<string>("StorageZone")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("StorageZone");

                            b1.Property<decimal>("VolumeCm3")
                                .ValueGeneratedOnAddOrUpdate()
                                .HasPrecision(18, 2)
                                .HasColumnType("decimal(18,2)")
                                .HasColumnName("VolumeCm3")
                                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", true);

                            b1.Property<decimal>("WidthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("WidthCm");

                            b1.HasKey("ProductId");

                            b1.ToTable("Products");

                            b1.WithOwner()
                                .HasForeignKey("ProductId");
                        });

                    b.Navigation("Category");

                    b.Navigation("PhysicalProperties")
                        .IsRequired();
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Navigation("ChildContainers");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261201160432_OptimizeProductIndexesAndConstraints.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OptimizeProductIndexesAndConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId_Status",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name_Id",
                table: "Products",
                columns: new[] { "Name", "Id" })
                .Annotation("SqlServer:Include", new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products",
                columns: new[] { "Status", "CategoryId", "Name", "Id" })
                .Annotation("SqlServer:Include", new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Name_Id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId_Status",
                table: "Products",
                columns: new[] { "CategoryId", "Status" });
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261201160432_OptimizeProductIndexesAndConstraints.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261201160432_OptimizeProductIndexesAndConstraints")]
    partial class OptimizeProductIndexesAndConstraints
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int?>("ParentSsccId")
                        .HasColumnType("int");

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("UnitType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int>("UnitsQuantity")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId")
                        .HasFilter("[ParentSsccId] IS NOT NULL");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.HasIndex("ProducedLineId", "ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");

                    b.ToTable("ProducedLineSsccBarcodes", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_NoSelfParent", "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_PalletIsRoot", "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_ValidUnitsQuantity", "[UnitsQuantity] >= 1");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CartonBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<int?>("MaxStackLayers")
                        .HasColumnType("int");

                    b.Property<int?>("MinStockLevel")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int?>("ShelfLifeDays")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TechnicalSpecs")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("TrackingMode")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("UnitBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("CartonBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_CartonBarcode")
                        .HasFilter("[CartonBarcode] IS NOT NULL");

                    b.HasIndex("CategoryId");

                    b.HasIndex("Sku")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_Sku");

                    b.HasIndex("UnitBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_UnitBarcode")
                        .HasFilter("[UnitBarcode] IS NOT NULL");

                    b.HasIndex("Name", "Id")
                        .HasDatabaseName("IX_Products_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Name", "Id"), new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.HasIndex("Status", "CategoryId", "Name", "Id")
                        .HasDatabaseName("IX_Products_Status_Category_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Status", "CategoryId", "Name", "Id"), new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.ToTable("Products", null, t =>
                        {
                            t.HasCheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

                            t.HasCheckConstraint("CK_Products_ValidCartonsPerPallet", "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

                            t.HasCheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

                            t.HasCheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("AttributeSchema")
                        .HasColumnType("json");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "ParentSscc")
                        .WithMany("ChildContainers")
                        .HasForeignKey("ParentSsccId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ParentSscc");

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Product", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "Category")
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.OwnsOne("Finex.Domain.ValueObjects.Products.PhysicalProperties", "PhysicalProperties", b1 =>
                        {
                            b1.Property<int>("ProductId")
                                .HasColumnType("int");

                            b1.Property<int?>("CartonsPerPallet")
                                .HasColumnType("int")
                                .HasColumnName("CartonsPerPallet");

                            b1.Property<decimal>("GrossWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("GrossWeightGrams");

                            b1.Property<decimal>("HeightCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("HeightCm");

                            b1.Property<decimal>("LengthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("LengthCm");

                            b1.Property<decimal>("NetWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("NetWeightGrams");

                            b1.Property<int>("PackCapacity")
                                .HasColumnType("int")
                                .HasColumnName("PackCapacity");

                            b1.Property<string>("PackagingType")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("PackagingType");

                            b1.Property<string>("StorageZone")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("StorageZone");

                            b1.Property<decimal>("VolumeCm3")
                                .ValueGeneratedOnAddOrUpdate()
                                .HasPrecision(18, 2)
                                .HasColumnType("decimal(18,2)")
                                .HasColumnName("VolumeCm3")
                                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", true);

                            b1.Property<decimal>("WidthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("WidthCm");

                            b1.HasKey("ProductId");

                            b1.ToTable("Products");

                            b1.WithOwner()
                                .HasForeignKey("ProductId");
                        });

                    b.Navigation("Category");

                    b.Navigation("PhysicalProperties")
                        .IsRequired();
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Navigation("ChildContainers");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261208125710_AddWarehouseAndStockTransferSchema.cs
```csharp
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseAndStockTransferSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    WarehouseType = table.Column<int>(type: "int", nullable: false),
                    PlantCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Governorate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(10,8)", precision: 10, scale: 8, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(11,8)", precision: 11, scale: 8, nullable: false),
                    OperatingStartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    OperatingEndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                    table.CheckConstraint("CK_Warehouses_Latitude", "[Latitude] >= -90 AND [Latitude] <= 90");
                    table.CheckConstraint("CK_Warehouses_Longitude", "[Longitude] >= -180 AND [Longitude] <= 180");
                    table.CheckConstraint("CK_Warehouses_OperatingHours", "[OperatingEndTime] <> [OperatingStartTime]");
                    table.CheckConstraint("CK_Warehouses_PlantBufferLinkage", "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");
                    table.CheckConstraint("CK_Warehouses_Status", "[Status] IN (1, 2, 3)");
                    table.CheckConstraint("CK_Warehouses_WarehouseType", "[WarehouseType] IN (1, 2)");
                });

            migrationBuilder.CreateTable(
                name: "StockTransferOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SourceWarehouseId = table.Column<int>(type: "int", nullable: false),
                    DestinationWarehouseId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DispatchedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstimatedArrivalUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ActualArrivalUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DispatchedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReceivedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransferOrders", x => x.Id);
                    table.CheckConstraint("CK_StockTransferOrders_ArrivalSequence", "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");
                    table.CheckConstraint("CK_StockTransferOrders_DifferentWarehouses", "[SourceWarehouseId] <> [DestinationWarehouseId]");
                    table.CheckConstraint("CK_StockTransferOrders_Status", "[Status] IN (1, 2, 3, 4, 5, 6)");
                    table.ForeignKey(
                        name: "FK_StockTransferOrders_Warehouses_DestinationWarehouseId",
                        column: x => x.DestinationWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferOrders_Warehouses_SourceWarehouseId",
                        column: x => x.SourceWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseZones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ZoneType = table.Column<int>(type: "int", nullable: false),
                    VelocityClass = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseZones", x => x.Id);
                    table.CheckConstraint("CK_WarehouseZones_VelocityClass", "[VelocityClass] IN (1, 2, 3)");
                    table.CheckConstraint("CK_WarehouseZones_ZoneType", "[ZoneType] IN (1, 2, 3, 4, 5, 6)");
                    table.ForeignKey(
                        name: "FK_WarehouseZones_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseAisles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseZoneId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    EntranceDistanceFromDockMeters = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    AisleWidthCm = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseAisles", x => x.Id);
                    table.CheckConstraint("CK_WarehouseAisles_EntranceDistance", "[EntranceDistanceFromDockMeters] >= 0");
                    table.CheckConstraint("CK_WarehouseAisles_Width", "[AisleWidthCm] > 0");
                    table.ForeignKey(
                        name: "FK_WarehouseAisles_WarehouseZones_WarehouseZoneId",
                        column: x => x.WarehouseZoneId,
                        principalTable: "WarehouseZones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseRacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseAisleId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Side = table.Column<int>(type: "int", nullable: false),
                    TotalDistanceFromDockMeters = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    MaxLoadWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseRacks", x => x.Id);
                    table.CheckConstraint("CK_WarehouseRacks_MaxLoadWeight", "[MaxLoadWeightGrams] > 0");
                    table.CheckConstraint("CK_WarehouseRacks_Side", "[Side] IN (1, 2)");
                    table.CheckConstraint("CK_WarehouseRacks_TotalDistance", "[TotalDistanceFromDockMeters] >= 0");
                    table.ForeignKey(
                        name: "FK_WarehouseRacks_WarehouseAisles_WarehouseAisleId",
                        column: x => x.WarehouseAisleId,
                        principalTable: "WarehouseAisles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StorageBins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseRackId = table.Column<int>(type: "int", nullable: false),
                    LevelNumber = table.Column<int>(type: "int", nullable: false),
                    BinNumber = table.Column<int>(type: "int", nullable: false),
                    BinCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    LocationBarcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BinRole = table.Column<int>(type: "int", nullable: false),
                    LengthCm = table.Column<int>(type: "int", nullable: false),
                    WidthCm = table.Column<int>(type: "int", nullable: false),
                    HeightCm = table.Column<int>(type: "int", nullable: false),
                    MaxWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    OccupiedWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    OccupiedVolumeCm3 = table.Column<long>(type: "bigint", nullable: false),
                    ReservedWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    ReservedVolumeCm3 = table.Column<long>(type: "bigint", nullable: false),
                    AllowMixedSkus = table.Column<bool>(type: "bit", nullable: false),
                    AllowMixedBatches = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageBins", x => x.Id);
                    table.CheckConstraint("CK_StorageBins_BinRole", "[BinRole] IN (1, 2, 3, 4, 5)");
                    table.CheckConstraint("CK_StorageBins_Dimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");
                    table.CheckConstraint("CK_StorageBins_LevelAndBin", "[LevelNumber] >= 1 AND [BinNumber] >= 1");
                    table.CheckConstraint("CK_StorageBins_MaxWeight", "[MaxWeightGrams] > 0");
                    table.CheckConstraint("CK_StorageBins_Status", "[Status] IN (1, 2, 3, 4)");
                    table.CheckConstraint("CK_StorageBins_VolumeCapacity", "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");
                    table.CheckConstraint("CK_StorageBins_WeightCapacity", "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");
                    table.ForeignKey(
                        name: "FK_StorageBins_WarehouseRacks_WarehouseRackId",
                        column: x => x.WarehouseRackId,
                        principalTable: "WarehouseRacks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BinStockItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StorageBinId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    SsccBarcodeId = table.Column<int>(type: "int", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AllocatedQuantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BinStockItems", x => x.Id);
                    table.CheckConstraint("CK_BinStockItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
                    table.CheckConstraint("CK_BinStockItems_Quantities", "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");
                    table.ForeignKey(
                        name: "FK_BinStockItems_ProducedLineSsccBarcodes_SsccBarcodeId",
                        column: x => x.SsccBarcodeId,
                        principalTable: "ProducedLineSsccBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BinStockItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BinStockItems_StorageBins_StorageBinId",
                        column: x => x.StorageBinId,
                        principalTable: "StorageBins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockTransferItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StockTransferOrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    SsccBarcodeId = table.Column<int>(type: "int", nullable: true),
                    SourceBinId = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    DispatchedQuantity = table.Column<int>(type: "int", nullable: false),
                    ReceivedQuantity = table.Column<int>(type: "int", nullable: false),
                    DamagedOrMissingQuantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransferItems", x => x.Id);
                    table.CheckConstraint("CK_StockTransferItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
                    table.CheckConstraint("CK_StockTransferItems_Quantities", "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");
                    table.ForeignKey(
                        name: "FK_StockTransferItems_ProducedLineSsccBarcodes_SsccBarcodeId",
                        column: x => x.SsccBarcodeId,
                        principalTable: "ProducedLineSsccBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferItems_StockTransferOrders_StockTransferOrderId",
                        column: x => x.StockTransferOrderId,
                        principalTable: "StockTransferOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferItems_StorageBins_SourceBinId",
                        column: x => x.SourceBinId,
                        principalTable: "StorageBins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BinStockItems_ProductId_ExpiryDate",
                table: "BinStockItems",
                columns: new[] { "ProductId", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_BinStockItems_SsccBarcodeId",
                table: "BinStockItems",
                column: "SsccBarcodeId",
                unique: true,
                filter: "[SsccBarcodeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BinStockItems_StorageBinId_ProductId",
                table: "BinStockItems",
                columns: new[] { "StorageBinId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_ProductId",
                table: "StockTransferItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_SourceBinId",
                table: "StockTransferItems",
                column: "SourceBinId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_SsccBarcodeId",
                table: "StockTransferItems",
                column: "SsccBarcodeId",
                filter: "[SsccBarcodeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_StockTransferOrderId_ProductId",
                table: "StockTransferItems",
                columns: new[] { "StockTransferOrderId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_DestinationWarehouseId_Status",
                table: "StockTransferOrders",
                columns: new[] { "DestinationWarehouseId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_SourceWarehouseId_Status",
                table: "StockTransferOrders",
                columns: new[] { "SourceWarehouseId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_TransferNumber",
                table: "StockTransferOrders",
                column: "TransferNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_TripId",
                table: "StockTransferOrders",
                column: "TripId",
                filter: "[TripId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StorageBins_BinRole_Status",
                table: "StorageBins",
                columns: new[] { "BinRole", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_StorageBins_LocationBarcode",
                table: "StorageBins",
                column: "LocationBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StorageBins_WarehouseRackId_LevelNumber_BinNumber",
                table: "StorageBins",
                columns: new[] { "WarehouseRackId", "LevelNumber", "BinNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseAisles_WarehouseZoneId_Code",
                table: "WarehouseAisles",
                columns: new[] { "WarehouseZoneId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseRacks_WarehouseAisleId_Code",
                table: "WarehouseRacks",
                columns: new[] { "WarehouseAisleId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Governorate_Status",
                table: "Warehouses",
                columns: new[] { "Governorate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_PlantCode",
                table: "Warehouses",
                column: "PlantCode",
                unique: true,
                filter: "[PlantCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseZones_WarehouseId_Code",
                table: "WarehouseZones",
                columns: new[] { "WarehouseId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseZones_WarehouseId_ZoneType_VelocityClass",
                table: "WarehouseZones",
                columns: new[] { "WarehouseId", "ZoneType", "VelocityClass" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BinStockItems");

            migrationBuilder.DropTable(
                name: "StockTransferItems");

            migrationBuilder.DropTable(
                name: "StockTransferOrders");

            migrationBuilder.DropTable(
                name: "StorageBins");

            migrationBuilder.DropTable(
                name: "WarehouseRacks");

            migrationBuilder.DropTable(
                name: "WarehouseAisles");

            migrationBuilder.DropTable(
                name: "WarehouseZones");

            migrationBuilder.DropTable(
                name: "Warehouses");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261208125710_AddWarehouseAndStockTransferSchema.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261208125710_AddWarehouseAndStockTransferSchema")]
    partial class AddWarehouseAndStockTransferSchema
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("AttributeSchema")
                        .HasColumnType("json");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int?>("ParentSsccId")
                        .HasColumnType("int");

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("UnitType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int>("UnitsQuantity")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId")
                        .HasFilter("[ParentSsccId] IS NOT NULL");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.HasIndex("ProducedLineId", "ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");

                    b.ToTable("ProducedLineSsccBarcodes", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_NoSelfParent", "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_PalletIsRoot", "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_ValidUnitsQuantity", "[UnitsQuantity] >= 1");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Products.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CartonBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<int?>("MaxStackLayers")
                        .HasColumnType("int");

                    b.Property<int?>("MinStockLevel")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int?>("ShelfLifeDays")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TechnicalSpecs")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("TrackingMode")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("UnitBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("CartonBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_CartonBarcode")
                        .HasFilter("[CartonBarcode] IS NOT NULL");

                    b.HasIndex("CategoryId");

                    b.HasIndex("Sku")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_Sku");

                    b.HasIndex("UnitBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_UnitBarcode")
                        .HasFilter("[UnitBarcode] IS NOT NULL");

                    b.HasIndex("Name", "Id")
                        .HasDatabaseName("IX_Products_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Name", "Id"), new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.HasIndex("Status", "CategoryId", "Name", "Id")
                        .HasDatabaseName("IX_Products_Status_Category_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Status", "CategoryId", "Name", "Id"), new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.ToTable("Products", null, t =>
                        {
                            t.HasCheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

                            t.HasCheckConstraint("CK_Products_ValidCartonsPerPallet", "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

                            t.HasCheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

                            t.HasCheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.BinStockItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AllocatedQuantity")
                        .HasColumnType("int");

                    b.Property<string>("BatchNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateOnly?>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int?>("SsccBarcodeId")
                        .HasColumnType("int");

                    b.Property<int>("StorageBinId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("SsccBarcodeId")
                        .IsUnique()
                        .HasFilter("[SsccBarcodeId] IS NOT NULL");

                    b.HasIndex("ProductId", "ExpiryDate");

                    b.HasIndex("StorageBinId", "ProductId");

                    b.ToTable("BinStockItems", null, t =>
                        {
                            t.HasCheckConstraint("CK_BinStockItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");

                            t.HasCheckConstraint("CK_BinStockItems_Quantities", "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("BatchNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("DamagedOrMissingQuantity")
                        .HasColumnType("int");

                    b.Property<int>("DispatchedQuantity")
                        .HasColumnType("int");

                    b.Property<DateOnly?>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("ReceivedQuantity")
                        .HasColumnType("int");

                    b.Property<int>("SourceBinId")
                        .HasColumnType("int");

                    b.Property<int?>("SsccBarcodeId")
                        .HasColumnType("int");

                    b.Property<int>("StockTransferOrderId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ProductId");

                    b.HasIndex("SourceBinId");

                    b.HasIndex("SsccBarcodeId")
                        .HasFilter("[SsccBarcodeId] IS NOT NULL");

                    b.HasIndex("StockTransferOrderId", "ProductId");

                    b.ToTable("StockTransferItems", null, t =>
                        {
                            t.HasCheckConstraint("CK_StockTransferItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");

                            t.HasCheckConstraint("CK_StockTransferItems_Quantities", "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTimeOffset?>("ActualArrivalUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("DestinationWarehouseId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("DispatchedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("DispatchedByUserId")
                        .HasMaxLength(450)
                        .HasColumnType("nvarchar(450)");

                    b.Property<DateTimeOffset?>("EstimatedArrivalUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReceivedByUserId")
                        .HasMaxLength(450)
                        .HasColumnType("nvarchar(450)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("SourceWarehouseId")
                        .HasColumnType("int");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("TransferNumber")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int?>("TripId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("TransferNumber")
                        .IsUnique();

                    b.HasIndex("TripId")
                        .HasFilter("[TripId] IS NOT NULL");

                    b.HasIndex("DestinationWarehouseId", "Status");

                    b.HasIndex("SourceWarehouseId", "Status");

                    b.ToTable("StockTransferOrders", null, t =>
                        {
                            t.HasCheckConstraint("CK_StockTransferOrders_ArrivalSequence", "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");

                            t.HasCheckConstraint("CK_StockTransferOrders_DifferentWarehouses", "[SourceWarehouseId] <> [DestinationWarehouseId]");

                            t.HasCheckConstraint("CK_StockTransferOrders_Status", "[Status] IN (1, 2, 3, 4, 5, 6)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("AllowMixedBatches")
                        .HasColumnType("bit");

                    b.Property<bool>("AllowMixedSkus")
                        .HasColumnType("bit");

                    b.Property<string>("BinCode")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<int>("BinNumber")
                        .HasColumnType("int");

                    b.Property<int>("BinRole")
                        .HasColumnType("int");

                    b.Property<int>("HeightCm")
                        .HasColumnType("int");

                    b.Property<int>("LengthCm")
                        .HasColumnType("int");

                    b.Property<int>("LevelNumber")
                        .HasColumnType("int");

                    b.Property<string>("LocationBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<long>("MaxWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<long>("OccupiedVolumeCm3")
                        .HasColumnType("bigint");

                    b.Property<long>("OccupiedWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<long>("ReservedVolumeCm3")
                        .HasColumnType("bigint");

                    b.Property<long>("ReservedWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<int>("WarehouseRackId")
                        .HasColumnType("int");

                    b.Property<int>("WidthCm")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("LocationBarcode")
                        .IsUnique();

                    b.HasIndex("BinRole", "Status");

                    b.HasIndex("WarehouseRackId", "LevelNumber", "BinNumber")
                        .IsUnique();

                    b.ToTable("StorageBins", null, t =>
                        {
                            t.HasCheckConstraint("CK_StorageBins_BinRole", "[BinRole] IN (1, 2, 3, 4, 5)");

                            t.HasCheckConstraint("CK_StorageBins_Dimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_StorageBins_LevelAndBin", "[LevelNumber] >= 1 AND [BinNumber] >= 1");

                            t.HasCheckConstraint("CK_StorageBins_MaxWeight", "[MaxWeightGrams] > 0");

                            t.HasCheckConstraint("CK_StorageBins_Status", "[Status] IN (1, 2, 3, 4)");

                            t.HasCheckConstraint("CK_StorageBins_VolumeCapacity", "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");

                            t.HasCheckConstraint("CK_StorageBins_WeightCapacity", "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.Warehouse", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Address")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<string>("City")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("nvarchar(15)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Governorate")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<decimal>("Latitude")
                        .HasPrecision(10, 8)
                        .HasColumnType("decimal(10,8)");

                    b.Property<decimal>("Longitude")
                        .HasPrecision(11, 8)
                        .HasColumnType("decimal(11,8)");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<TimeOnly>("OperatingEndTime")
                        .HasColumnType("time");

                    b.Property<TimeOnly>("OperatingStartTime")
                        .HasColumnType("time");

                    b.Property<string>("PlantCode")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("WarehouseType")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique();

                    b.HasIndex("PlantCode")
                        .IsUnique()
                        .HasFilter("[PlantCode] IS NOT NULL");

                    b.HasIndex("Governorate", "Status");

                    b.ToTable("Warehouses", null, t =>
                        {
                            t.HasCheckConstraint("CK_Warehouses_Latitude", "[Latitude] >= -90 AND [Latitude] <= 90");

                            t.HasCheckConstraint("CK_Warehouses_Longitude", "[Longitude] >= -180 AND [Longitude] <= 180");

                            t.HasCheckConstraint("CK_Warehouses_OperatingHours", "[OperatingEndTime] <> [OperatingStartTime]");

                            t.HasCheckConstraint("CK_Warehouses_PlantBufferLinkage", "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

                            t.HasCheckConstraint("CK_Warehouses_Status", "[Status] IN (1, 2, 3)");

                            t.HasCheckConstraint("CK_Warehouses_WarehouseType", "[WarehouseType] IN (1, 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AisleWidthCm")
                        .HasColumnType("int");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<decimal>("EntranceDistanceFromDockMeters")
                        .HasPrecision(8, 2)
                        .HasColumnType("decimal(8,2)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("WarehouseZoneId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseZoneId", "Code")
                        .IsUnique();

                    b.ToTable("WarehouseAisles", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseAisles_EntranceDistance", "[EntranceDistanceFromDockMeters] >= 0");

                            t.HasCheckConstraint("CK_WarehouseAisles_Width", "[AisleWidthCm] > 0");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<long>("MaxLoadWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<int>("Side")
                        .HasColumnType("int");

                    b.Property<decimal>("TotalDistanceFromDockMeters")
                        .HasPrecision(8, 2)
                        .HasColumnType("decimal(8,2)");

                    b.Property<int>("WarehouseAisleId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseAisleId", "Code")
                        .IsUnique();

                    b.ToTable("WarehouseRacks", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseRacks_MaxLoadWeight", "[MaxLoadWeightGrams] > 0");

                            t.HasCheckConstraint("CK_WarehouseRacks_Side", "[Side] IN (1, 2)");

                            t.HasCheckConstraint("CK_WarehouseRacks_TotalDistance", "[TotalDistanceFromDockMeters] >= 0");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<int>("VelocityClass")
                        .HasColumnType("int");

                    b.Property<int>("WarehouseId")
                        .HasColumnType("int");

                    b.Property<int>("ZoneType")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseId", "Code")
                        .IsUnique();

                    b.HasIndex("WarehouseId", "ZoneType", "VelocityClass");

                    b.ToTable("WarehouseZones", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseZones_VelocityClass", "[VelocityClass] IN (1, 2, 3)");

                            t.HasCheckConstraint("CK_WarehouseZones_ZoneType", "[ZoneType] IN (1, 2, 3, 4, 5, 6)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Catalog.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "ParentSscc")
                        .WithMany("ChildContainers")
                        .HasForeignKey("ParentSsccId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Production.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ParentSscc");

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Production.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Production.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Products.Product", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Catalog.ProductCategory", "Category")
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.OwnsOne("Finex.Domain.ValueObjects.Products.PhysicalProperties", "PhysicalProperties", b1 =>
                        {
                            b1.Property<int>("ProductId")
                                .HasColumnType("int");

                            b1.Property<int?>("CartonsPerPallet")
                                .HasColumnType("int")
                                .HasColumnName("CartonsPerPallet");

                            b1.Property<decimal>("GrossWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("GrossWeightGrams");

                            b1.Property<decimal>("HeightCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("HeightCm");

                            b1.Property<decimal>("LengthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("LengthCm");

                            b1.Property<decimal>("NetWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("NetWeightGrams");

                            b1.Property<int>("PackCapacity")
                                .HasColumnType("int")
                                .HasColumnName("PackCapacity");

                            b1.Property<string>("PackagingType")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("PackagingType");

                            b1.Property<string>("StorageZone")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("StorageZone");

                            b1.Property<decimal>("VolumeCm3")
                                .ValueGeneratedOnAddOrUpdate()
                                .HasPrecision(18, 2)
                                .HasColumnType("decimal(18,2)")
                                .HasColumnName("VolumeCm3")
                                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", true);

                            b1.Property<decimal>("WidthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("WidthCm");

                            b1.HasKey("ProductId");

                            b1.ToTable("Products");

                            b1.WithOwner()
                                .HasForeignKey("ProductId");
                        });

                    b.Navigation("Category");

                    b.Navigation("PhysicalProperties")
                        .IsRequired();
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.BinStockItem", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Products.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "SsccBarcode")
                        .WithMany()
                        .HasForeignKey("SsccBarcodeId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Warehouses.StorageBin", "StorageBin")
                        .WithMany("StockItems")
                        .HasForeignKey("StorageBinId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("SsccBarcode");

                    b.Navigation("StorageBin");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferItem", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Products.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.Warehouses.StorageBin", "SourceBin")
                        .WithMany()
                        .HasForeignKey("SourceBinId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "SsccBarcode")
                        .WithMany()
                        .HasForeignKey("SsccBarcodeId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Warehouses.StockTransferOrder", "StockTransferOrder")
                        .WithMany("Items")
                        .HasForeignKey("StockTransferOrderId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("SourceBin");

                    b.Navigation("SsccBarcode");

                    b.Navigation("StockTransferOrder");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "DestinationWarehouse")
                        .WithMany()
                        .HasForeignKey("DestinationWarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "SourceWarehouse")
                        .WithMany()
                        .HasForeignKey("SourceWarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("DestinationWarehouse");

                    b.Navigation("SourceWarehouse");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseRack", "WarehouseRack")
                        .WithMany("Bins")
                        .HasForeignKey("WarehouseRackId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseRack");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseZone", "WarehouseZone")
                        .WithMany("Aisles")
                        .HasForeignKey("WarehouseZoneId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseZone");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseAisle", "WarehouseAisle")
                        .WithMany("Racks")
                        .HasForeignKey("WarehouseAisleId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseAisle");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "Warehouse")
                        .WithMany("Zones")
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Warehouse");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Navigation("ChildContainers");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.Navigation("Items");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.Navigation("StockItems");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.Warehouse", b =>
                {
                    b.Navigation("Zones");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.Navigation("Racks");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.Navigation("Bins");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.Navigation("Aisles");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261210181353_RenameWarehouseUniqueIndexes.cs
```csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameWarehouseUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_Warehouses_PlantCode",
                table: "Warehouses",
                newName: "UX_Warehouses_PlantCode");

            migrationBuilder.RenameIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                newName: "UX_Warehouses_Code");

            migrationBuilder.RenameIndex(
                name: "IX_StorageBins_LocationBarcode",
                table: "StorageBins",
                newName: "UX_StorageBins_LocationBarcode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "UX_Warehouses_PlantCode",
                table: "Warehouses",
                newName: "IX_Warehouses_PlantCode");

            migrationBuilder.RenameIndex(
                name: "UX_Warehouses_Code",
                table: "Warehouses",
                newName: "IX_Warehouses_Code");

            migrationBuilder.RenameIndex(
                name: "UX_StorageBins_LocationBarcode",
                table: "StorageBins",
                newName: "IX_StorageBins_LocationBarcode");
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/20261210181353_RenameWarehouseUniqueIndexes.Designer.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    [Migration("20261210181353_RenameWarehouseUniqueIndexes")]
    partial class RenameWarehouseUniqueIndexes
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("AttributeSchema")
                        .HasColumnType("json");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int?>("ParentSsccId")
                        .HasColumnType("int");

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("UnitType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int>("UnitsQuantity")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId")
                        .HasFilter("[ParentSsccId] IS NOT NULL");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.HasIndex("ProducedLineId", "ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");

                    b.ToTable("ProducedLineSsccBarcodes", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_NoSelfParent", "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_PalletIsRoot", "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_ValidUnitsQuantity", "[UnitsQuantity] >= 1");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Products.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CartonBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<int?>("MaxStackLayers")
                        .HasColumnType("int");

                    b.Property<int?>("MinStockLevel")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int?>("ShelfLifeDays")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TechnicalSpecs")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("TrackingMode")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("UnitBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("CartonBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_CartonBarcode")
                        .HasFilter("[CartonBarcode] IS NOT NULL");

                    b.HasIndex("CategoryId");

                    b.HasIndex("Sku")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_Sku");

                    b.HasIndex("UnitBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_UnitBarcode")
                        .HasFilter("[UnitBarcode] IS NOT NULL");

                    b.HasIndex("Name", "Id")
                        .HasDatabaseName("IX_Products_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Name", "Id"), new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.HasIndex("Status", "CategoryId", "Name", "Id")
                        .HasDatabaseName("IX_Products_Status_Category_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Status", "CategoryId", "Name", "Id"), new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.ToTable("Products", null, t =>
                        {
                            t.HasCheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

                            t.HasCheckConstraint("CK_Products_ValidCartonsPerPallet", "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

                            t.HasCheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

                            t.HasCheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.BinStockItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AllocatedQuantity")
                        .HasColumnType("int");

                    b.Property<string>("BatchNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateOnly?>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int?>("SsccBarcodeId")
                        .HasColumnType("int");

                    b.Property<int>("StorageBinId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("SsccBarcodeId")
                        .IsUnique()
                        .HasFilter("[SsccBarcodeId] IS NOT NULL");

                    b.HasIndex("ProductId", "ExpiryDate");

                    b.HasIndex("StorageBinId", "ProductId");

                    b.ToTable("BinStockItems", null, t =>
                        {
                            t.HasCheckConstraint("CK_BinStockItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");

                            t.HasCheckConstraint("CK_BinStockItems_Quantities", "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("BatchNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("DamagedOrMissingQuantity")
                        .HasColumnType("int");

                    b.Property<int>("DispatchedQuantity")
                        .HasColumnType("int");

                    b.Property<DateOnly?>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("ReceivedQuantity")
                        .HasColumnType("int");

                    b.Property<int>("SourceBinId")
                        .HasColumnType("int");

                    b.Property<int?>("SsccBarcodeId")
                        .HasColumnType("int");

                    b.Property<int>("StockTransferOrderId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ProductId");

                    b.HasIndex("SourceBinId");

                    b.HasIndex("SsccBarcodeId")
                        .HasFilter("[SsccBarcodeId] IS NOT NULL");

                    b.HasIndex("StockTransferOrderId", "ProductId");

                    b.ToTable("StockTransferItems", null, t =>
                        {
                            t.HasCheckConstraint("CK_StockTransferItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");

                            t.HasCheckConstraint("CK_StockTransferItems_Quantities", "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTimeOffset?>("ActualArrivalUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("DestinationWarehouseId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("DispatchedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("DispatchedByUserId")
                        .HasMaxLength(450)
                        .HasColumnType("nvarchar(450)");

                    b.Property<DateTimeOffset?>("EstimatedArrivalUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReceivedByUserId")
                        .HasMaxLength(450)
                        .HasColumnType("nvarchar(450)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("SourceWarehouseId")
                        .HasColumnType("int");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("TransferNumber")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int?>("TripId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("TransferNumber")
                        .IsUnique();

                    b.HasIndex("TripId")
                        .HasFilter("[TripId] IS NOT NULL");

                    b.HasIndex("DestinationWarehouseId", "Status");

                    b.HasIndex("SourceWarehouseId", "Status");

                    b.ToTable("StockTransferOrders", null, t =>
                        {
                            t.HasCheckConstraint("CK_StockTransferOrders_ArrivalSequence", "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");

                            t.HasCheckConstraint("CK_StockTransferOrders_DifferentWarehouses", "[SourceWarehouseId] <> [DestinationWarehouseId]");

                            t.HasCheckConstraint("CK_StockTransferOrders_Status", "[Status] IN (1, 2, 3, 4, 5, 6)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("AllowMixedBatches")
                        .HasColumnType("bit");

                    b.Property<bool>("AllowMixedSkus")
                        .HasColumnType("bit");

                    b.Property<string>("BinCode")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<int>("BinNumber")
                        .HasColumnType("int");

                    b.Property<int>("BinRole")
                        .HasColumnType("int");

                    b.Property<int>("HeightCm")
                        .HasColumnType("int");

                    b.Property<int>("LengthCm")
                        .HasColumnType("int");

                    b.Property<int>("LevelNumber")
                        .HasColumnType("int");

                    b.Property<string>("LocationBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<long>("MaxWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<long>("OccupiedVolumeCm3")
                        .HasColumnType("bigint");

                    b.Property<long>("OccupiedWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<long>("ReservedVolumeCm3")
                        .HasColumnType("bigint");

                    b.Property<long>("ReservedWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<int>("WarehouseRackId")
                        .HasColumnType("int");

                    b.Property<int>("WidthCm")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("LocationBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_StorageBins_LocationBarcode");

                    b.HasIndex("BinRole", "Status");

                    b.HasIndex("WarehouseRackId", "LevelNumber", "BinNumber")
                        .IsUnique();

                    b.ToTable("StorageBins", null, t =>
                        {
                            t.HasCheckConstraint("CK_StorageBins_BinRole", "[BinRole] IN (1, 2, 3, 4, 5)");

                            t.HasCheckConstraint("CK_StorageBins_Dimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_StorageBins_LevelAndBin", "[LevelNumber] >= 1 AND [BinNumber] >= 1");

                            t.HasCheckConstraint("CK_StorageBins_MaxWeight", "[MaxWeightGrams] > 0");

                            t.HasCheckConstraint("CK_StorageBins_Status", "[Status] IN (1, 2, 3, 4)");

                            t.HasCheckConstraint("CK_StorageBins_VolumeCapacity", "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");

                            t.HasCheckConstraint("CK_StorageBins_WeightCapacity", "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.Warehouse", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Address")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<string>("City")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("nvarchar(15)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Governorate")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<decimal>("Latitude")
                        .HasPrecision(10, 8)
                        .HasColumnType("decimal(10,8)");

                    b.Property<decimal>("Longitude")
                        .HasPrecision(11, 8)
                        .HasColumnType("decimal(11,8)");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<TimeOnly>("OperatingEndTime")
                        .HasColumnType("time");

                    b.Property<TimeOnly>("OperatingStartTime")
                        .HasColumnType("time");

                    b.Property<string>("PlantCode")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("WarehouseType")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_Warehouses_Code");

                    b.HasIndex("PlantCode")
                        .IsUnique()
                        .HasDatabaseName("UX_Warehouses_PlantCode")
                        .HasFilter("[PlantCode] IS NOT NULL");

                    b.HasIndex("Governorate", "Status");

                    b.ToTable("Warehouses", null, t =>
                        {
                            t.HasCheckConstraint("CK_Warehouses_Latitude", "[Latitude] >= -90 AND [Latitude] <= 90");

                            t.HasCheckConstraint("CK_Warehouses_Longitude", "[Longitude] >= -180 AND [Longitude] <= 180");

                            t.HasCheckConstraint("CK_Warehouses_OperatingHours", "[OperatingEndTime] <> [OperatingStartTime]");

                            t.HasCheckConstraint("CK_Warehouses_PlantBufferLinkage", "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

                            t.HasCheckConstraint("CK_Warehouses_Status", "[Status] IN (1, 2, 3)");

                            t.HasCheckConstraint("CK_Warehouses_WarehouseType", "[WarehouseType] IN (1, 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AisleWidthCm")
                        .HasColumnType("int");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<decimal>("EntranceDistanceFromDockMeters")
                        .HasPrecision(8, 2)
                        .HasColumnType("decimal(8,2)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("WarehouseZoneId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseZoneId", "Code")
                        .IsUnique();

                    b.ToTable("WarehouseAisles", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseAisles_EntranceDistance", "[EntranceDistanceFromDockMeters] >= 0");

                            t.HasCheckConstraint("CK_WarehouseAisles_Width", "[AisleWidthCm] > 0");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<long>("MaxLoadWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<int>("Side")
                        .HasColumnType("int");

                    b.Property<decimal>("TotalDistanceFromDockMeters")
                        .HasPrecision(8, 2)
                        .HasColumnType("decimal(8,2)");

                    b.Property<int>("WarehouseAisleId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseAisleId", "Code")
                        .IsUnique();

                    b.ToTable("WarehouseRacks", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseRacks_MaxLoadWeight", "[MaxLoadWeightGrams] > 0");

                            t.HasCheckConstraint("CK_WarehouseRacks_Side", "[Side] IN (1, 2)");

                            t.HasCheckConstraint("CK_WarehouseRacks_TotalDistance", "[TotalDistanceFromDockMeters] >= 0");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<int>("VelocityClass")
                        .HasColumnType("int");

                    b.Property<int>("WarehouseId")
                        .HasColumnType("int");

                    b.Property<int>("ZoneType")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseId", "Code")
                        .IsUnique();

                    b.HasIndex("WarehouseId", "ZoneType", "VelocityClass");

                    b.ToTable("WarehouseZones", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseZones_VelocityClass", "[VelocityClass] IN (1, 2, 3)");

                            t.HasCheckConstraint("CK_WarehouseZones_ZoneType", "[ZoneType] IN (1, 2, 3, 4, 5, 6)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Catalog.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "ParentSscc")
                        .WithMany("ChildContainers")
                        .HasForeignKey("ParentSsccId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Production.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ParentSscc");

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Production.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Production.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Products.Product", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Catalog.ProductCategory", "Category")
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.OwnsOne("Finex.Domain.ValueObjects.Products.PhysicalProperties", "PhysicalProperties", b1 =>
                        {
                            b1.Property<int>("ProductId")
                                .HasColumnType("int");

                            b1.Property<int?>("CartonsPerPallet")
                                .HasColumnType("int")
                                .HasColumnName("CartonsPerPallet");

                            b1.Property<decimal>("GrossWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("GrossWeightGrams");

                            b1.Property<decimal>("HeightCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("HeightCm");

                            b1.Property<decimal>("LengthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("LengthCm");

                            b1.Property<decimal>("NetWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("NetWeightGrams");

                            b1.Property<int>("PackCapacity")
                                .HasColumnType("int")
                                .HasColumnName("PackCapacity");

                            b1.Property<string>("PackagingType")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("PackagingType");

                            b1.Property<string>("StorageZone")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("StorageZone");

                            b1.Property<decimal>("VolumeCm3")
                                .ValueGeneratedOnAddOrUpdate()
                                .HasPrecision(18, 2)
                                .HasColumnType("decimal(18,2)")
                                .HasColumnName("VolumeCm3")
                                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", true);

                            b1.Property<decimal>("WidthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("WidthCm");

                            b1.HasKey("ProductId");

                            b1.ToTable("Products");

                            b1.WithOwner()
                                .HasForeignKey("ProductId");
                        });

                    b.Navigation("Category");

                    b.Navigation("PhysicalProperties")
                        .IsRequired();
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.BinStockItem", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Products.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "SsccBarcode")
                        .WithMany()
                        .HasForeignKey("SsccBarcodeId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Warehouses.StorageBin", "StorageBin")
                        .WithMany("StockItems")
                        .HasForeignKey("StorageBinId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("SsccBarcode");

                    b.Navigation("StorageBin");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferItem", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Products.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.Warehouses.StorageBin", "SourceBin")
                        .WithMany()
                        .HasForeignKey("SourceBinId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "SsccBarcode")
                        .WithMany()
                        .HasForeignKey("SsccBarcodeId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Warehouses.StockTransferOrder", "StockTransferOrder")
                        .WithMany("Items")
                        .HasForeignKey("StockTransferOrderId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("SourceBin");

                    b.Navigation("SsccBarcode");

                    b.Navigation("StockTransferOrder");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "DestinationWarehouse")
                        .WithMany()
                        .HasForeignKey("DestinationWarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "SourceWarehouse")
                        .WithMany()
                        .HasForeignKey("SourceWarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("DestinationWarehouse");

                    b.Navigation("SourceWarehouse");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseRack", "WarehouseRack")
                        .WithMany("Bins")
                        .HasForeignKey("WarehouseRackId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseRack");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseZone", "WarehouseZone")
                        .WithMany("Aisles")
                        .HasForeignKey("WarehouseZoneId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseZone");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseAisle", "WarehouseAisle")
                        .WithMany("Racks")
                        .HasForeignKey("WarehouseAisleId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseAisle");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "Warehouse")
                        .WithMany("Zones")
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Warehouse");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Navigation("ChildContainers");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.Navigation("Items");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.Navigation("StockItems");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.Warehouse", b =>
                {
                    b.Navigation("Zones");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.Navigation("Racks");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.Navigation("Bins");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.Navigation("Aisles");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/Migrations/FinexDbContextModelSnapshot.cs
```csharp
// <auto-generated />
using System;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(FinexDbContext))]
    partial class FinexDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("AttributeSchema")
                        .HasColumnType("json");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("Level")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int?>("ParentCategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_Code");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_RootName")
                        .HasFilter("[ParentCategoryId] IS NULL");

                    b.HasIndex("ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ParentCategoryId");

                    b.HasIndex("ParentCategoryId", "Name")
                        .IsUnique()
                        .HasDatabaseName("UX_ProductCategories_ParentId_Name")
                        .HasFilter("[ParentCategoryId] IS NOT NULL");

                    b.HasIndex("IsActive", "Level", "ParentCategoryId")
                        .HasDatabaseName("IX_ProductCategories_ActiveHierarchy")
                        .HasFilter("[IsActive] = 1");

                    b.ToTable("ProductCategories", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProductCategories_NoSelfParent", "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");

                            t.HasCheckConstraint("CK_ProductCategories_ValidLevel", "([ParentCategoryId] IS NULL AND [Level] = 1) OR ([ParentCategoryId] IS NOT NULL AND [Level] >= 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("IsActive")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<int?>("ParentSsccId")
                        .HasColumnType("int");

                    b.Property<int>("ProducedLineId")
                        .HasColumnType("int");

                    b.Property<string>("SsccBarcode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnType("varchar(20)");

                    b.Property<string>("UnitType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int>("UnitsQuantity")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId")
                        .HasFilter("[ParentSsccId] IS NOT NULL");

                    b.HasIndex("SsccBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc")
                        .HasFilter("[IsActive] = 1");

                    b.HasIndex("ProducedLineId", "ParentSsccId")
                        .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");

                    b.ToTable("ProducedLineSsccBarcodes", null, t =>
                        {
                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_NoSelfParent", "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_PalletIsRoot", "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

                            t.HasCheckConstraint("CK_ProducedLineSsccBarcodes_ValidUnitsQuantity", "[UnitsQuantity] >= 1");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateOnly>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("ShiftProductionReportId")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("UnitName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("ShiftProductionReportId");

                    b.ToTable("ProducedLines", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("LineCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<string>("PlantCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<string>("RejectionReason")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTimeOffset?>("ReviewedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReviewedBy")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("RevisionNumber")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<string>("ShiftCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<DateTimeOffset>("ShiftEndedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("ShiftStartedAt")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ShiftSupervisorCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false)
                        .HasColumnType("varchar(50)");

                    b.Property<int>("Status")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(1);

                    b.Property<int?>("SupersededByReportId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("SupersededByReportId");

                    b.HasIndex("PlantCode", "LineCode", "ProductionDate", "ShiftCode")
                        .IsUnique()
                        .HasDatabaseName("UX_ShiftProductionReports_ActiveShift")
                        .HasFilter("[Status] <> 3");

                    b.ToTable("ShiftProductionReports", (string)null);
                });

            modelBuilder.Entity("Finex.Domain.Entities.Products.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CartonBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<int?>("MaxStackLayers")
                        .HasColumnType("int");

                    b.Property<int?>("MinStockLevel")
                        .HasColumnType("int");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int?>("ShelfLifeDays")
                        .HasColumnType("int");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("TechnicalSpecs")
                        .IsRequired()
                        .HasColumnType("json");

                    b.Property<string>("TrackingMode")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("UnitBarcode")
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("CartonBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_CartonBarcode")
                        .HasFilter("[CartonBarcode] IS NOT NULL");

                    b.HasIndex("CategoryId");

                    b.HasIndex("Sku")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_Sku");

                    b.HasIndex("UnitBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_Products_UnitBarcode")
                        .HasFilter("[UnitBarcode] IS NOT NULL");

                    b.HasIndex("Name", "Id")
                        .HasDatabaseName("IX_Products_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Name", "Id"), new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.HasIndex("Status", "CategoryId", "Name", "Id")
                        .HasDatabaseName("IX_Products_Status_Category_Name_Id");

                    SqlServerIndexBuilderExtensions.IncludeProperties(b.HasIndex("Status", "CategoryId", "Name", "Id"), new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

                    b.ToTable("Products", null, t =>
                        {
                            t.HasCheckConstraint("CK_Products_DistinctBarcodes", "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

                            t.HasCheckConstraint("CK_Products_ValidCartonsPerPallet", "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidDimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_Products_ValidMaxStackLayers", "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidMinStockLevel", "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

                            t.HasCheckConstraint("CK_Products_ValidPackCapacity", "[PackCapacity] >= 1");

                            t.HasCheckConstraint("CK_Products_ValidShelfLife", "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

                            t.HasCheckConstraint("CK_Products_ValidWeights", "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.BinStockItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AllocatedQuantity")
                        .HasColumnType("int");

                    b.Property<string>("BatchNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateOnly?>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int?>("SsccBarcodeId")
                        .HasColumnType("int");

                    b.Property<int>("StorageBinId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("SsccBarcodeId")
                        .IsUnique()
                        .HasFilter("[SsccBarcodeId] IS NOT NULL");

                    b.HasIndex("ProductId", "ExpiryDate");

                    b.HasIndex("StorageBinId", "ProductId");

                    b.ToTable("BinStockItems", null, t =>
                        {
                            t.HasCheckConstraint("CK_BinStockItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");

                            t.HasCheckConstraint("CK_BinStockItems_Quantities", "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("BatchNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("DamagedOrMissingQuantity")
                        .HasColumnType("int");

                    b.Property<int>("DispatchedQuantity")
                        .HasColumnType("int");

                    b.Property<DateOnly?>("ExpiryDate")
                        .HasColumnType("date");

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("ProductionDate")
                        .HasColumnType("date");

                    b.Property<int>("ReceivedQuantity")
                        .HasColumnType("int");

                    b.Property<int>("SourceBinId")
                        .HasColumnType("int");

                    b.Property<int?>("SsccBarcodeId")
                        .HasColumnType("int");

                    b.Property<int>("StockTransferOrderId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("ProductId");

                    b.HasIndex("SourceBinId");

                    b.HasIndex("SsccBarcodeId")
                        .HasFilter("[SsccBarcodeId] IS NOT NULL");

                    b.HasIndex("StockTransferOrderId", "ProductId");

                    b.ToTable("StockTransferItems", null, t =>
                        {
                            t.HasCheckConstraint("CK_StockTransferItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");

                            t.HasCheckConstraint("CK_StockTransferItems_Quantities", "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTimeOffset?>("ActualArrivalUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("DestinationWarehouseId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("DispatchedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("DispatchedByUserId")
                        .HasMaxLength(450)
                        .HasColumnType("nvarchar(450)");

                    b.Property<DateTimeOffset?>("EstimatedArrivalUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("ReceivedByUserId")
                        .HasMaxLength(450)
                        .HasColumnType("nvarchar(450)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("SourceWarehouseId")
                        .HasColumnType("int");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("TransferNumber")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int?>("TripId")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.HasKey("Id");

                    b.HasIndex("TransferNumber")
                        .IsUnique();

                    b.HasIndex("TripId")
                        .HasFilter("[TripId] IS NOT NULL");

                    b.HasIndex("DestinationWarehouseId", "Status");

                    b.HasIndex("SourceWarehouseId", "Status");

                    b.ToTable("StockTransferOrders", null, t =>
                        {
                            t.HasCheckConstraint("CK_StockTransferOrders_ArrivalSequence", "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");

                            t.HasCheckConstraint("CK_StockTransferOrders_DifferentWarehouses", "[SourceWarehouseId] <> [DestinationWarehouseId]");

                            t.HasCheckConstraint("CK_StockTransferOrders_Status", "[Status] IN (1, 2, 3, 4, 5, 6)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("AllowMixedBatches")
                        .HasColumnType("bit");

                    b.Property<bool>("AllowMixedSkus")
                        .HasColumnType("bit");

                    b.Property<string>("BinCode")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<int>("BinNumber")
                        .HasColumnType("int");

                    b.Property<int>("BinRole")
                        .HasColumnType("int");

                    b.Property<int>("HeightCm")
                        .HasColumnType("int");

                    b.Property<int>("LengthCm")
                        .HasColumnType("int");

                    b.Property<int>("LevelNumber")
                        .HasColumnType("int");

                    b.Property<string>("LocationBarcode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<long>("MaxWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<long>("OccupiedVolumeCm3")
                        .HasColumnType("bigint");

                    b.Property<long>("OccupiedWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<long>("ReservedVolumeCm3")
                        .HasColumnType("bigint");

                    b.Property<long>("ReservedWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<int>("WarehouseRackId")
                        .HasColumnType("int");

                    b.Property<int>("WidthCm")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("LocationBarcode")
                        .IsUnique()
                        .HasDatabaseName("UX_StorageBins_LocationBarcode");

                    b.HasIndex("BinRole", "Status");

                    b.HasIndex("WarehouseRackId", "LevelNumber", "BinNumber")
                        .IsUnique();

                    b.ToTable("StorageBins", null, t =>
                        {
                            t.HasCheckConstraint("CK_StorageBins_BinRole", "[BinRole] IN (1, 2, 3, 4, 5)");

                            t.HasCheckConstraint("CK_StorageBins_Dimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                            t.HasCheckConstraint("CK_StorageBins_LevelAndBin", "[LevelNumber] >= 1 AND [BinNumber] >= 1");

                            t.HasCheckConstraint("CK_StorageBins_MaxWeight", "[MaxWeightGrams] > 0");

                            t.HasCheckConstraint("CK_StorageBins_Status", "[Status] IN (1, 2, 3, 4)");

                            t.HasCheckConstraint("CK_StorageBins_VolumeCapacity", "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");

                            t.HasCheckConstraint("CK_StorageBins_WeightCapacity", "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.Warehouse", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Address")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<string>("City")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("nvarchar(15)");

                    b.Property<DateTimeOffset>("CreatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("Governorate")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<decimal>("Latitude")
                        .HasPrecision(10, 8)
                        .HasColumnType("decimal(10,8)");

                    b.Property<decimal>("Longitude")
                        .HasPrecision(11, 8)
                        .HasColumnType("decimal(11,8)");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<TimeOnly>("OperatingEndTime")
                        .HasColumnType("time");

                    b.Property<TimeOnly>("OperatingStartTime")
                        .HasColumnType("time");

                    b.Property<string>("PlantCode")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<byte[]>("RowVersion")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<DateTimeOffset?>("UpdatedAtUtc")
                        .HasColumnType("datetimeoffset");

                    b.Property<int>("WarehouseType")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("Code")
                        .IsUnique()
                        .HasDatabaseName("UX_Warehouses_Code");

                    b.HasIndex("PlantCode")
                        .IsUnique()
                        .HasDatabaseName("UX_Warehouses_PlantCode")
                        .HasFilter("[PlantCode] IS NOT NULL");

                    b.HasIndex("Governorate", "Status");

                    b.ToTable("Warehouses", null, t =>
                        {
                            t.HasCheckConstraint("CK_Warehouses_Latitude", "[Latitude] >= -90 AND [Latitude] <= 90");

                            t.HasCheckConstraint("CK_Warehouses_Longitude", "[Longitude] >= -180 AND [Longitude] <= 180");

                            t.HasCheckConstraint("CK_Warehouses_OperatingHours", "[OperatingEndTime] <> [OperatingStartTime]");

                            t.HasCheckConstraint("CK_Warehouses_PlantBufferLinkage", "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

                            t.HasCheckConstraint("CK_Warehouses_Status", "[Status] IN (1, 2, 3)");

                            t.HasCheckConstraint("CK_Warehouses_WarehouseType", "[WarehouseType] IN (1, 2)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AisleWidthCm")
                        .HasColumnType("int");

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<decimal>("EntranceDistanceFromDockMeters")
                        .HasPrecision(8, 2)
                        .HasColumnType("decimal(8,2)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<int>("WarehouseZoneId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseZoneId", "Code")
                        .IsUnique();

                    b.ToTable("WarehouseAisles", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseAisles_EntranceDistance", "[EntranceDistanceFromDockMeters] >= 0");

                            t.HasCheckConstraint("CK_WarehouseAisles_Width", "[AisleWidthCm] > 0");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<long>("MaxLoadWeightGrams")
                        .HasColumnType("bigint");

                    b.Property<int>("Side")
                        .HasColumnType("int");

                    b.Property<decimal>("TotalDistanceFromDockMeters")
                        .HasPrecision(8, 2)
                        .HasColumnType("decimal(8,2)");

                    b.Property<int>("WarehouseAisleId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseAisleId", "Code")
                        .IsUnique();

                    b.ToTable("WarehouseRacks", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseRacks_MaxLoadWeight", "[MaxLoadWeightGrams] > 0");

                            t.HasCheckConstraint("CK_WarehouseRacks_Side", "[Side] IN (1, 2)");

                            t.HasCheckConstraint("CK_WarehouseRacks_TotalDistance", "[TotalDistanceFromDockMeters] >= 0");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Code")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<int>("VelocityClass")
                        .HasColumnType("int");

                    b.Property<int>("WarehouseId")
                        .HasColumnType("int");

                    b.Property<int>("ZoneType")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("WarehouseId", "Code")
                        .IsUnique();

                    b.HasIndex("WarehouseId", "ZoneType", "VelocityClass");

                    b.ToTable("WarehouseZones", null, t =>
                        {
                            t.HasCheckConstraint("CK_WarehouseZones_VelocityClass", "[VelocityClass] IN (1, 2, 3)");

                            t.HasCheckConstraint("CK_WarehouseZones_ZoneType", "[ZoneType] IN (1, 2, 3, 4, 5, 6)");
                        });
                });

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Catalog.ProductCategory", "ParentCategory")
                        .WithMany("SubCategories")
                        .HasForeignKey("ParentCategoryId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ParentCategory");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "ParentSscc")
                        .WithMany("ChildContainers")
                        .HasForeignKey("ParentSsccId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Production.ProducedLine", "ProducedLine")
                        .WithMany("SsccBarcodes")
                        .HasForeignKey("ProducedLineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ParentSscc");

                    b.Navigation("ProducedLine");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Production.ShiftProductionReport", "ShiftProductionReport")
                        .WithMany("ProducedLines")
                        .HasForeignKey("ShiftProductionReportId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ShiftProductionReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Production.ShiftProductionReport", "SupersededByReport")
                        .WithMany()
                        .HasForeignKey("SupersededByReportId")
                        .OnDelete(DeleteBehavior.NoAction);

                    b.Navigation("SupersededByReport");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Products.Product", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Catalog.ProductCategory", "Category")
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.OwnsOne("Finex.Domain.ValueObjects.Products.PhysicalProperties", "PhysicalProperties", b1 =>
                        {
                            b1.Property<int>("ProductId")
                                .HasColumnType("int");

                            b1.Property<int?>("CartonsPerPallet")
                                .HasColumnType("int")
                                .HasColumnName("CartonsPerPallet");

                            b1.Property<decimal>("GrossWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("GrossWeightGrams");

                            b1.Property<decimal>("HeightCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("HeightCm");

                            b1.Property<decimal>("LengthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("LengthCm");

                            b1.Property<decimal>("NetWeightGrams")
                                .HasPrecision(12, 2)
                                .HasColumnType("decimal(12,2)")
                                .HasColumnName("NetWeightGrams");

                            b1.Property<int>("PackCapacity")
                                .HasColumnType("int")
                                .HasColumnName("PackCapacity");

                            b1.Property<string>("PackagingType")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("PackagingType");

                            b1.Property<string>("StorageZone")
                                .IsRequired()
                                .HasMaxLength(30)
                                .HasColumnType("nvarchar(30)")
                                .HasColumnName("StorageZone");

                            b1.Property<decimal>("VolumeCm3")
                                .ValueGeneratedOnAddOrUpdate()
                                .HasPrecision(18, 2)
                                .HasColumnType("decimal(18,2)")
                                .HasColumnName("VolumeCm3")
                                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", true);

                            b1.Property<decimal>("WidthCm")
                                .HasPrecision(10, 2)
                                .HasColumnType("decimal(10,2)")
                                .HasColumnName("WidthCm");

                            b1.HasKey("ProductId");

                            b1.ToTable("Products");

                            b1.WithOwner()
                                .HasForeignKey("ProductId");
                        });

                    b.Navigation("Category");

                    b.Navigation("PhysicalProperties")
                        .IsRequired();
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.BinStockItem", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Products.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "SsccBarcode")
                        .WithMany()
                        .HasForeignKey("SsccBarcodeId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Warehouses.StorageBin", "StorageBin")
                        .WithMany("StockItems")
                        .HasForeignKey("StorageBinId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("SsccBarcode");

                    b.Navigation("StorageBin");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferItem", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Products.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.Warehouses.StorageBin", "SourceBin")
                        .WithMany()
                        .HasForeignKey("SourceBinId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.ProducedLineSsccBarcode", "SsccBarcode")
                        .WithMany()
                        .HasForeignKey("SsccBarcodeId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Finex.Domain.Entities.Warehouses.StockTransferOrder", "StockTransferOrder")
                        .WithMany("Items")
                        .HasForeignKey("StockTransferOrderId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("SourceBin");

                    b.Navigation("SsccBarcode");

                    b.Navigation("StockTransferOrder");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "DestinationWarehouse")
                        .WithMany()
                        .HasForeignKey("DestinationWarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "SourceWarehouse")
                        .WithMany()
                        .HasForeignKey("SourceWarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("DestinationWarehouse");

                    b.Navigation("SourceWarehouse");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseRack", "WarehouseRack")
                        .WithMany("Bins")
                        .HasForeignKey("WarehouseRackId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseRack");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseZone", "WarehouseZone")
                        .WithMany("Aisles")
                        .HasForeignKey("WarehouseZoneId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseZone");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.WarehouseAisle", "WarehouseAisle")
                        .WithMany("Racks")
                        .HasForeignKey("WarehouseAisleId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("WarehouseAisle");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.HasOne("Finex.Domain.Entities.Warehouses.Warehouse", "Warehouse")
                        .WithMany("Zones")
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Warehouse");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Catalog.ProductCategory", b =>
                {
                    b.Navigation("SubCategories");
                });

            modelBuilder.Entity("Finex.Domain.Entities.ProducedLineSsccBarcode", b =>
                {
                    b.Navigation("ChildContainers");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ProducedLine", b =>
                {
                    b.Navigation("SsccBarcodes");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Production.ShiftProductionReport", b =>
                {
                    b.Navigation("ProducedLines");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StockTransferOrder", b =>
                {
                    b.Navigation("Items");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.StorageBin", b =>
                {
                    b.Navigation("StockItems");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.Warehouse", b =>
                {
                    b.Navigation("Zones");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseAisle", b =>
                {
                    b.Navigation("Racks");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseRack", b =>
                {
                    b.Navigation("Bins");
                });

            modelBuilder.Entity("Finex.Domain.Entities.Warehouses.WarehouseZone", b =>
                {
                    b.Navigation("Aisles");
                });
#pragma warning restore 612, 618
        }
    }
}
```

## File: Finex.Infrastructure/Persistence/FinexDbContext.cs
```csharp
using Finex.Application.Interfaces;
using Finex.Domain.Entities;
using Finex.Domain.Entities.Catalog;
using Finex.Domain.Entities.Production;
using Finex.Domain.Entities.Products;
using Finex.Domain.Entities.Warehouses;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Finex.Infrastructure.Persistence;

public class FinexDbContext(DbContextOptions<FinexDbContext> options)
    : DbContext(options), IFinexDbContext
{
    public DbSet<ShiftProductionReport> ShiftProductionReports => Set<ShiftProductionReport>();
    public DbSet<ProducedLine> ProducedLines => Set<ProducedLine>();
    public DbSet<ProducedLineSsccBarcode> ProducedLineSsccBarcodes => Set<ProducedLineSsccBarcode>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WarehouseZone> WarehouseZones => Set<WarehouseZone>();
    public DbSet<WarehouseAisle> WarehouseAisles => Set<WarehouseAisle>();
    public DbSet<WarehouseRack> WarehouseRacks => Set<WarehouseRack>();
    public DbSet<StorageBin> StorageBins => Set<StorageBin>();
    public DbSet<BinStockItem> BinStockItems => Set<BinStockItem>();
    public DbSet<StockTransferOrder> StockTransferOrders => Set<StockTransferOrder>();
    public DbSet<StockTransferItem> StockTransferItems => Set<StockTransferItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinexDbContext).Assembly);
    }

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        var strategy = Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            ChangeTracker.Clear();
            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            await action(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        });
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default)
    {
        var strategy = Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            ChangeTracker.Clear();

            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            var result = await action(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return result;
        });
    }

    public Task<List<ProductCategory>> GetCategoryAncestorsAsync(
     int categoryId,
     int maxDepth,
     CancellationToken ct = default)
    {
        return ProductCategories
            .FromSqlInterpolated($"""
            WITH Ancestors AS (
                SELECT Id, ParentCategoryId, 1 AS Depth
                FROM ProductCategories
                WHERE Id = {categoryId}
                UNION ALL
                SELECT p.Id, p.ParentCategoryId, a.Depth + 1
                FROM ProductCategories p
                INNER JOIN Ancestors a ON p.Id = a.ParentCategoryId
                WHERE a.Depth < {maxDepth}
            )
            SELECT p.*
            FROM ProductCategories p
            INNER JOIN Ancestors a ON p.Id = a.Id
            """)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<List<ProductCategory>> GetCategorySubtreeAsync(
        int rootCategoryId,
        int maxDepth,
        CancellationToken ct = default)
    {
        return ProductCategories
            .FromSqlInterpolated($"""
            WITH Subtree AS (
                SELECT Id, ParentCategoryId, 1 AS Depth
                FROM ProductCategories
                WHERE Id = {rootCategoryId}
                UNION ALL
                SELECT c.Id, c.ParentCategoryId, s.Depth + 1
                FROM ProductCategories c
                INNER JOIN Subtree s ON c.ParentCategoryId = s.Id
                WHERE s.Depth < {maxDepth}
            )
            SELECT c.*
            FROM ProductCategories c
            INNER JOIN Subtree s ON c.Id = s.Id
            """)
            .ToListAsync(ct);
    }

    public async Task<int> CountProductsWithAttributeKeyAsync(
    IReadOnlyCollection<int> categoryIds,
    string attributeKey,
    CancellationToken ct = default)
    {
        if (categoryIds.Count == 0)
            return 0;

        var categoryIdsJson = JsonSerializer.Serialize(categoryIds);
        var jsonPath = $"$.{attributeKey}";

        var sql = """
        SELECT COUNT(*) AS [Value]
        FROM [Products] AS p
        WHERE p.[CategoryId] IN (
            SELECT CAST([value] AS int) FROM OPENJSON(@categoryIdsJson)
        )
        AND JSON_PATH_EXISTS(p.[TechnicalSpecs], @jsonPath) = 1
        """;

        return await Database
            .SqlQueryRaw<int>(
                sql,
                new SqlParameter("@categoryIdsJson", categoryIdsJson),
                new SqlParameter("@jsonPath", jsonPath))
            .SingleAsync(ct);
    }

    public async Task<int> CountProductsWithAttributeValueAsync(
        IReadOnlyCollection<int> categoryIds,
        string attributeKey,
        string attributeValue,
        CancellationToken ct = default)
    {
        if (categoryIds.Count == 0)
            return 0;

        var categoryIdsJson = JsonSerializer.Serialize(categoryIds);
        var jsonPath = $"$.{attributeKey}";

        var sql = """
        SELECT COUNT(*) AS [Value]
        FROM [Products] AS p
        WHERE p.[CategoryId] IN (
            SELECT CAST([value] AS int) FROM OPENJSON(@categoryIdsJson)
        )
        AND JSON_VALUE(p.[TechnicalSpecs], @jsonPath) = @attributeValue
        """;

        return await Database
            .SqlQueryRaw<int>(
                sql,
                new SqlParameter("@categoryIdsJson", categoryIdsJson),
                new SqlParameter("@jsonPath", jsonPath),
                new SqlParameter("@attributeValue", attributeValue))
            .SingleAsync(ct);
    }
}
```

## File: Finex.Infrastructure/Persistence/SqlServerDbExceptionClassifier.cs
```csharp
using Finex.Application.Interfaces.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Finex.Infrastructure.Persistence;

public sealed class SqlServerDbExceptionClassifier : IDbExceptionClassifier
{
    public bool IsUniqueConstraintViolation(Exception exception, out UniqueConstraintTarget target)
    {
        target = UniqueConstraintTarget.Unknown;

        var sqlEx = ExtractSqlException(exception);
        if (sqlEx is not { Number: 2601 or 2627 })
            return false;

        var message = sqlEx.Message;

        if (message.Contains("UX_Products_Sku", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.Sku;
        else if (message.Contains("UX_Products_UnitBarcode", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.UnitBarcode;
        else if (message.Contains("UX_Products_CartonBarcode", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.CartonBarcode;
        else if (message.Contains("UX_Warehouses_Code", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.WarehouseCode;
        else if (message.Contains("UX_Warehouses_PlantCode", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.WarehousePlantCode;

        return true;
    }

    public bool IsForeignKeyViolation(Exception exception, out string? constraintName)
    {
        constraintName = null;

        var sqlEx = ExtractSqlException(exception);
        if (sqlEx is not { Number: 547 })
            return false;

        constraintName = sqlEx.Message;
        return true;
    }

    private static SqlException? ExtractSqlException(Exception exception)
        => exception as SqlException
           ?? (exception as DbUpdateException)?.InnerException as SqlException;
}
```

## File: Finex.Infrastructure/Security/ApiSecurityOptions.cs
```csharp
using System.ComponentModel.DataAnnotations;

namespace Finex.Infrastructure.Security
{
    public sealed class ApiSecurityOptions
    {
        public const string SectionName = "ApiSecurity";

        [Required]
        [MinLength(32)]
        public string CurrentSecret { get; set; } = string.Empty;

        public string? PreviousSecret { get; set; }

        [Range(10, 600)]
        public int AllowedClockSkewSeconds { get; set; } = 180;

        [Range(1024, 104_857_600)]
        public int MaxPayloadBytes { get; set; } = 5 * 1024 * 1024;

        [Range(1024, 52_428_800)]
        public int MaxResponseBytes { get; set; } = 5 * 1024 * 1024;
    }
}
```

## File: Finex.Infrastructure/Security/ApiSecurityOptionsValidator.cs
```csharp
using Microsoft.Extensions.Options;

namespace Finex.Infrastructure.Security
{
    public sealed class ApiSecurityOptionsValidator : IValidateOptions<ApiSecurityOptions>
    {
        public ValidateOptionsResult Validate(string? name, ApiSecurityOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.CurrentSecret) || options.CurrentSecret.Length < 32)
            {
                return ValidateOptionsResult.Fail(
                    $"{ApiSecurityOptions.SectionName}:CurrentSecret must be configured and at least 32 characters long.");
            }

            if (!string.IsNullOrEmpty(options.PreviousSecret) && options.PreviousSecret.Length < 32)
            {
                return ValidateOptionsResult.Fail(
                    $"{ApiSecurityOptions.SectionName}:PreviousSecret must be at least 32 characters long when configured.");
            }

            return ValidateOptionsResult.Success;
        }
    }
}
```

## File: Finex.Infrastructure/Security/FusionCacheReplayProtectionStore.cs
```csharp
using Finex.Application.Interfaces.Production;
using ZiggyCreatures.Caching.Fusion;

namespace Finex.Infrastructure.Security
{
    public sealed class FusionCacheReplayProtectionStore : IReplayProtectionStore
    {
        private readonly IFusionCache _fusionCache;

        public FusionCacheReplayProtectionStore(IFusionCache fusionCache)
        {
            _fusionCache = fusionCache ?? throw new ArgumentNullException(nameof(fusionCache));
        }

        public async Task<bool> TryConsumeNonceAsync(
            string nonceKey,
            TimeSpan ttl,
            CancellationToken cancellationToken = default)
        {
            string cacheKey = $"hmac_nonce:{nonceKey}";
            bool isFirstRequest = false;

            await _fusionCache.GetOrSetAsync<byte>(
                key: cacheKey,
                factory: _ =>
                {
                    isFirstRequest = true;
                    return Task.FromResult((byte)1);
                },
                options => options
                    .SetDuration(ttl)
                    .SetFailSafe(false),
                token: cancellationToken);

            return isFirstRequest;
        }
    }
}
```

## File: Finex.Infrastructure/Security/HmacSignatureUtility.cs
```csharp
using System.Buffers;
using System.Security.Cryptography;
using System.Text;

namespace Finex.Infrastructure.Security
{
    public static class HmacSignatureUtility
    {
        private const int Sha256HashLengthBytes = 32;

        public static byte[] ComputeCanonicalHmacBytes(
            string method,
            string pathAndQuery,
            string timestamp,
            string idempotencyKey,
            ReadOnlySpan<byte> bodyBytes,
            string secret)
        {
            string prefix = $"{method}\n{pathAndQuery}\n{timestamp}\n{idempotencyKey}\n";
            return ComputeHmacCore(prefix, bodyBytes, secret);
        }

        public static byte[] ComputeResponseHmacBytes(
            string timestamp,
            string idempotencyKey,
            int statusCode,
            ReadOnlySpan<byte> responseBodyBytes,
            string secret)
        {
            string prefix = $"{timestamp}\n{idempotencyKey}\n{statusCode}\n";
            return ComputeHmacCore(prefix, responseBodyBytes, secret);
        }

        private static byte[] ComputeHmacCore(string prefix, ReadOnlySpan<byte> payloadBytes, string secret)
        {
            int prefixByteCount = Encoding.UTF8.GetByteCount(prefix);
            int totalLength = prefixByteCount + payloadBytes.Length;
            int maxKeyBytes = Encoding.UTF8.GetMaxByteCount(secret.Length);

            byte[] rentedDataBuffer = ArrayPool<byte>.Shared.Rent(totalLength);
            byte[] rentedKeyBuffer = ArrayPool<byte>.Shared.Rent(maxKeyBytes);
            try
            {
                int written = Encoding.UTF8.GetBytes(prefix, rentedDataBuffer.AsSpan(0, prefixByteCount));
                payloadBytes.CopyTo(rentedDataBuffer.AsSpan(written, payloadBytes.Length));

                int keyWritten = Encoding.UTF8.GetBytes(secret, rentedKeyBuffer);

                return HMACSHA256.HashData(
                    rentedKeyBuffer.AsSpan(0, keyWritten),
                    rentedDataBuffer.AsSpan(0, totalLength));
            }
            finally
            {
                CryptographicOperations.ZeroMemory(rentedDataBuffer.AsSpan(0, totalLength));
                CryptographicOperations.ZeroMemory(rentedKeyBuffer.AsSpan(0, maxKeyBytes));
                ArrayPool<byte>.Shared.Return(rentedDataBuffer);
                ArrayPool<byte>.Shared.Return(rentedKeyBuffer);
            }
        }

        public static bool TryVerifyDualKey(
            string providedHexSignature,
            Func<string, byte[]> expectedHashFactory,
            string currentSecret,
            string? previousSecret,
            out string? matchedSecret)
        {
            matchedSecret = null;

            if (string.IsNullOrWhiteSpace(providedHexSignature) ||
                providedHexSignature.Length != Sha256HashLengthBytes * 2)
            {
                return false;
            }

            Span<byte> providedBytes = stackalloc byte[Sha256HashLengthBytes];
            if (!TryDecodeHex(providedHexSignature.AsSpan(), providedBytes))
            {
                return false;
            }

            byte[] currentExpected = expectedHashFactory(currentSecret);
            bool matchesCurrent = CryptographicOperations.FixedTimeEquals(providedBytes, currentExpected);

            bool matchesPrevious = false;
            if (!string.IsNullOrWhiteSpace(previousSecret))
            {
                byte[] previousExpected = expectedHashFactory(previousSecret);
                matchesPrevious = CryptographicOperations.FixedTimeEquals(providedBytes, previousExpected);
            }

            if (matchesCurrent)
            {
                matchedSecret = currentSecret;
                return true;
            }

            if (matchesPrevious)
            {
                matchedSecret = previousSecret;
                return true;
            }

            return false;
        }

        private static bool TryDecodeHex(ReadOnlySpan<char> hex, Span<byte> destination)
        {
            if (hex.Length != destination.Length * 2) return false;

            for (int i = 0; i < destination.Length; i++)
            {
                int high = ParseHexNibble(hex[i * 2]);
                int low = ParseHexNibble(hex[i * 2 + 1]);
                if (high < 0 || low < 0) return false;

                destination[i] = (byte)((high << 4) | low);
            }

            return true;
        }

        private static int ParseHexNibble(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            if (c >= 'A' && c <= 'F') return c - 'A' + 10;
            return -1;
        }
    }
}
```

## File: Finex.Infrastructure/DependencyInjection.cs
```csharp
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Persistence;
using Finex.Application.Interfaces.Products;
using Finex.Application.Services.Products;
using Finex.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finex.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddFinexInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString, nameof(connectionString));

            services.AddDbContext<FinexDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(FinexDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);
                });
            });
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IFinexDbContext>(sp => sp.GetRequiredService<FinexDbContext>());

            services.AddSingleton<IProductSpecValidator, ProductSpecValidator>();
            services.AddSingleton<IProductFingerprintService, ProductFingerprintService>();
            services.AddSingleton<IDbExceptionClassifier, SqlServerDbExceptionClassifier>();
            return services;
        }
    }
}
```

## File: Finex.Infrastructure/Finex.Infrastructure.csproj
```
<Project Sdk="Microsoft.NET.Sdk">
	<PropertyGroup>
		<TargetFramework>net10.0</TargetFramework>
		<ImplicitUsings>enable</ImplicitUsings>
		<Nullable>enable</Nullable>
	</PropertyGroup>
	<ItemGroup>
		<Folder Include="ExternalServices\" />
	</ItemGroup>
	<ItemGroup>
		<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.15" />
		<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.15">
			<PrivateAssets>all</PrivateAssets>
			<IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
		</PackageReference>
		<PackageReference Include="Microsoft.Extensions.Hosting.Abstractions" Version="11.0.0" />
		<PackageReference Include="ZiggyCreatures.FusionCache" Version="2.9.0" />
	</ItemGroup>
	<ItemGroup>
		<ProjectReference Include="..\Finex.Application\Finex.Application.csproj" />
	</ItemGroup>
</Project>
```

## File: tests/Finex.UnitTests/Catalog/AsyncQueryableTestHelper.cs
```csharp
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Finex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using NSubstitute;

namespace Finex.UnitTests.Catalog;

internal static class AsyncQueryableTestHelper
{
    public static DbSet<T> CreateMockDbSet<T>(List<T> data) where T : class
    {
        IQueryable<T> queryable = new TestAsyncEnumerable<T>(data);
        var dbSet = Substitute.For<DbSet<T>, IQueryable<T>, IAsyncEnumerable<T>>();

        ((IQueryable<T>)dbSet).Provider.Returns(queryable.Provider);
        ((IQueryable<T>)dbSet).Expression.Returns(queryable.Expression);
        ((IQueryable<T>)dbSet).ElementType.Returns(queryable.ElementType);
        ((IQueryable<T>)dbSet).GetEnumerator().Returns(_ => data.GetEnumerator());
        ((IAsyncEnumerable<T>)dbSet).GetAsyncEnumerator(Arg.Any<CancellationToken>())
            .Returns(_ => new TestAsyncEnumerator<T>(data.GetEnumerator()));

        dbSet.When(d => d.Add(Arg.Any<T>())).Do(info => data.Add(info.Arg<T>()));
        dbSet.When(d => d.Remove(Arg.Any<T>())).Do(info => data.Remove(info.Arg<T>()));

        return dbSet;
    }

    public static Product CreateProductWithCategory(int categoryId)
    {
        var product = (Product)RuntimeHelpers.GetUninitializedObject(typeof(Product));
        product.CategoryId = categoryId;
        return product;
    }

    private sealed class TestAsyncQueryProvider<TEntity>(IQueryProvider inner) : IAsyncQueryProvider
    {
        public IQueryable CreateQuery(Expression expression) => new TestAsyncEnumerable<TEntity>(expression);
        public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new TestAsyncEnumerable<TElement>(expression);
        public object? Execute(Expression expression) => inner.Execute(expression);
        public TResult Execute<TResult>(Expression expression) => inner.Execute<TResult>(expression);

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            var expectedResultType = typeof(TResult).GetGenericArguments()[0];
            var executionResult = typeof(IQueryProvider)
                .GetMethod(nameof(IQueryProvider.Execute), 1, [typeof(Expression)])!
                .MakeGenericMethod(expectedResultType)
                .Invoke(this, [expression]);

            return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))!
                .MakeGenericMethod(expectedResultType)
                .Invoke(null, [executionResult])!;
        }
    }

    private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
        public TestAsyncEnumerable(Expression expression) : base(expression) { }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
            => new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }

    private sealed class TestAsyncEnumerator<T>(IEnumerator<T> inner) : IAsyncEnumerator<T>
    {
        public T Current => inner.Current;
        public ValueTask<bool> MoveNextAsync() => ValueTask.FromResult(inner.MoveNext());
        public ValueTask DisposeAsync()
        {
            inner.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
```

## File: tests/Finex.UnitTests/Catalog/CatalogServiceTests.cs
```csharp
using Finex.Application.DTOs.Catalog;
using Finex.Application.Interfaces;
using Finex.Application.Interfaces.Catalog;
using Finex.Application.Services.Catalog;
using Finex.Domain.Entities;
using Finex.Domain.Enums.Catalog;
using Finex.Domain.ValueObjects.Catalog;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Finex.UnitTests.Catalog;

public sealed class CatalogServiceTests
{
    private readonly List<ProductCategory> _categories = [];
    private readonly List<Product> _products = [];
    private readonly IFinexDbContext _dbContext;
    private readonly ICategoryCatalogCache _cache;
    private readonly CatalogService _sut;

    public CatalogServiceTests()
    {
        var categoriesDbSet = AsyncQueryableTestHelper.CreateMockDbSet(_categories);
        var productsDbSet = AsyncQueryableTestHelper.CreateMockDbSet(_products);

        _dbContext = Substitute.For<IFinexDbContext>();
        _dbContext.ProductCategories.Returns(categoriesDbSet);
        _dbContext.Products.Returns(productsDbSet);

        _dbContext.ExecuteInTransactionAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Func<CancellationToken, Task>>()(call.Arg<CancellationToken>()));

        _cache = Substitute.For<ICategoryCatalogCache>();
        _cache.GetSnapshotAsync(Arg.Any<CancellationToken>())
            .Returns(_ => CategoryCatalogSnapshot.Create(
                _categories.Select(c => new CategorySnapshotNode(
                    c.Id, c.Code, c.Name, c.Description, c.Level, c.IsActive, c.ParentCategoryId, c.AttributeSchema))
                .ToList()));

        _sut = new CatalogService(_dbContext, _cache, NullLogger<CatalogService>.Instance);
    }

    [Fact]
    public async Task CreateCategory_ShouldFail_WhenRootCategoryHasNoAttributes()
    {
        var dto = new CreateCategoryDto("TISSUE", "مناديل", Attributes: []);

        var result = await _sut.CreateCategoryAsync(dto);

        Assert.True(result.IsFailure);
        Assert.Equal("Catalog.RootSchemaRequired", result.Error.Code);
    }

    [Fact]
    public async Task CreateCategory_ShouldFail_WhenSubcategoryDefinesOwnAttributes()
    {
        _categories.Add(new ProductCategory { Id = 1, Code = "TISSUE", Name = "مناديل", Level = 1, IsActive = true });

        var dto = new CreateCategoryDto(
            "FACIAL",
            "مناديل وجه",
            ParentCategoryId: 1,
            Attributes: [new AttributeDefinitionDto("extra", "إضافي", AttributeDataType.String, false)]);

        var result = await _sut.CreateCategoryAsync(dto);

        Assert.True(result.IsFailure);
        Assert.Equal("Catalog.SubCategorySchemaForbidden", result.Error.Code);
    }

    [Fact]
    public async Task UpdateCategory_ShouldReject_WhenCategoryIsInactive()
    {
        _categories.Add(new ProductCategory
        {
            Id = 1,
            Code = "TISSUE",
            Name = "مناديل",
            Level = 1,
            IsActive = false,
            AttributeSchema = new CategoryAttributeSchema([
                new CategoryAttributeDefinition("ply", "طبقات", AttributeDataType.String, true)
            ])
        });

        var dto = new UpdateCategoryDto(
            "اسم جديد",
            Attributes: [new AttributeDefinitionDto("ply", "طبقات", AttributeDataType.String, true)]);

        var result = await _sut.UpdateCategoryAsync(1, dto);

        Assert.True(result.IsFailure);
        Assert.Equal("Catalog.InactiveCategoryLocked", result.Error.Code);
    }

    [Fact]
    public async Task UpdateCategory_ShouldAllowDeletingUnusedAttribute_WithoutForceFlag()
    {
        var schema = new CategoryAttributeSchema([
            new CategoryAttributeDefinition("ply", "طبقات", AttributeDataType.String, true),
            new CategoryAttributeDefinition("unusedAttr", "صفة غير مستخدمة", AttributeDataType.String, false)
        ]);

        var root = new ProductCategory
        {
            Id = 1,
            Code = "TISSUE",
            Name = "مناديل",
            Level = 1,
            IsActive = true,
            AttributeSchema = schema
        };
        _categories.Add(root);
        _products.Add(AsyncQueryableTestHelper.CreateProductWithCategory(1));

        _dbContext.GetCategorySubtreeAsync(1, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([root]);

        // SQL يؤكد إن 0 منتجات استخدمت unusedAttr
        _dbContext.CountProductsWithAttributeKeyAsync(Arg.Any<IReadOnlyCollection<int>>(), "unusedAttr", Arg.Any<CancellationToken>())
            .Returns(0);

        var dto = new UpdateCategoryDto(
            "مناديل",
            Attributes: [new AttributeDefinitionDto("ply", "طبقات", AttributeDataType.String, true)])
        {
            ForceBreakingChanges = false
        };

        var result = await _sut.UpdateCategoryAsync(1, dto);

        Assert.True(result.IsSuccess);
        await _cache.Received(1).RefreshProactivelyAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateCategory_ShouldBlockDeletingPopulatedAttribute_UnlessForceBreakingChangesIsTrue()
    {
        var schema = new CategoryAttributeSchema([
            new CategoryAttributeDefinition("ply", "طبقات", AttributeDataType.String, true),
            new CategoryAttributeDefinition("foldType", "نوع الطي", AttributeDataType.String, true)
        ]);

        var root = new ProductCategory
        {
            Id = 1,
            Code = "TISSUE",
            Name = "مناديل",
            Level = 1,
            IsActive = true,
            AttributeSchema = schema
        };
        _categories.Add(root);
        _products.Add(AsyncQueryableTestHelper.CreateProductWithCategory(1));

        _dbContext.GetCategorySubtreeAsync(1, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([root]);

        // SQL يؤكد إن 15 منتج مسجلين بـ foldType
        _dbContext.CountProductsWithAttributeKeyAsync(Arg.Any<IReadOnlyCollection<int>>(), "foldType", Arg.Any<CancellationToken>())
            .Returns(15);

        // المحاولة الأولى بدون تأكيد -> مرفوضة
        var blockedDto = new UpdateCategoryDto(
            "مناديل",
            Attributes: [new AttributeDefinitionDto("ply", "طبقات", AttributeDataType.String, true)])
        {
            ForceBreakingChanges = false
        };

        var blockedResult = await _sut.UpdateCategoryAsync(1, blockedDto);
        Assert.True(blockedResult.IsFailure);
        Assert.Equal("Catalog.SchemaBreakingChange", blockedResult.Error.Code);
        Assert.Contains("15 product(s)", blockedResult.Error.Description);

        // المحاولة التانية بتأكيد صريح -> مقبولة
        var forcedDto = blockedDto with { ForceBreakingChanges = true };
        var forcedResult = await _sut.UpdateCategoryAsync(1, forcedDto);
        Assert.True(forcedResult.IsSuccess);
    }

    [Fact]
    public async Task DeleteCategory_ShouldHardDelete_WhenCategoryHasNoChildrenOrProducts()
    {
        _categories.Add(new ProductCategory { Id = 10, Code = "TEMP", Name = "مؤقتة", Level = 1, IsActive = true });

        var result = await _sut.DeleteCategoryAsync(10);

        Assert.True(result.IsSuccess);
        Assert.Empty(_categories);
        await _cache.Received(1).RefreshProactivelyAsync(Arg.Any<CancellationToken>());
    }
}
```

## File: tests/Finex.UnitTests/Catalog/CategoryCatalogSnapshotTests.cs
```csharp
using Finex.Application.Services.Catalog;
using Finex.Domain.Enums.Catalog;
using Finex.Domain.ValueObjects.Catalog;
using Xunit;

namespace Finex.UnitTests.Catalog;

public sealed class CategoryCatalogSnapshotTests
{
    [Fact]
    public void Create_ShouldResolveInheritedSchemaAcrossThreeLevels_InO1()
    {
        var rootSchema = new CategoryAttributeSchema([
            new CategoryAttributeDefinition("plyCount", "عدد الطبقات", AttributeDataType.String, true)
        ]);

        var nodes = new List<CategorySnapshotNode>
        {
            new(1, "TISSUE", "مناديل", null, 1, true, null, rootSchema),
            new(2, "FACIAL", "مناديل وجه", null, 2, true, 1, null),
            new(3, "FACIAL-LUX", "مناديل وجه فاخرة", null, 3, true, 2, null)
        };

        var snapshot = CategoryCatalogSnapshot.Create(nodes);

        Assert.True(snapshot.IdByCode.TryGetValue("facial-lux", out var resolvedId));
        Assert.Equal(3, resolvedId);

        var effective = snapshot.EffectiveSchemaById[3];
        Assert.NotNull(effective);
        Assert.Equal(1, effective.SourceRootCategoryId);
        Assert.Equal("TISSUE", effective.SourceRootCategoryCode);
        Assert.Single(effective.Attributes);
        Assert.Equal("plyCount", effective.Attributes[0].Key);
    }

    [Fact]
    public void Create_ShouldExcludeInactiveSubtreeFromActiveTree_WhileKeepingItInAllTree()
    {
        var rootSchema = new CategoryAttributeSchema([
            new CategoryAttributeDefinition("grade", "الدرجة", AttributeDataType.String, true)
        ]);

        var nodes = new List<CategorySnapshotNode>
        {
            new(1, "ROOT", "رئيسي", null, 1, true, null, rootSchema),
            new(2, "INACTIVE-PARENT", "فرع معطل", null, 2, false, 1, null),
            new(3, "ORPHAN-CHILD", "حفيد تحت معطل", null, 3, true, 2, null)
        };

        var snapshot = CategoryCatalogSnapshot.Create(nodes);

        Assert.Single(snapshot.ActiveTree);
        Assert.Empty(snapshot.ActiveTree[0].SubCategories);

        Assert.Single(snapshot.AllTree);
        Assert.Single(snapshot.AllTree[0].SubCategories);
        Assert.Single(snapshot.AllTree[0].SubCategories[0].SubCategories);
    }
}
```

## File: tests/Finex.UnitTests/Catalog/CategorySchemaDomainTests.cs
```csharp
using Finex.Domain.Enums.Catalog;
using Finex.Domain.ValueObjects.Catalog;
using Xunit;

namespace Finex.UnitTests.Catalog;

public sealed class CategorySchemaDomainTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a")] // أقل من حرفين
    [InlineData("1plyCount")] // يبدأ برقم
    [InlineData("ply.count")] // نقطة تكسر SQL JSON path
    [InlineData("ply-count")] // شرطة غير مسموحة
    [InlineData("ply$count")] // رمز غير مسموح
    [InlineData("عدد_الطبقات")] // حروف غير إنجليزية
    public void AttributeDefinition_ShouldThrow_WhenKeyIsInvalidOrUnsafeForSqlJson(string invalidKey)
    {
        var act = () => new CategoryAttributeDefinition(
            invalidKey,
            "Valid Label",
            AttributeDataType.String,
            isRequired: true);

        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AttributeDefinition_ShouldRejectAllowedValues_WhenDataTypeIsNotString()
    {
        var nonStringType = Enum.GetValues<AttributeDataType>()
            .First(t => t != AttributeDataType.String);

        var act = () => new CategoryAttributeDefinition(
            "plyCount",
            "عدد الطبقات",
            nonStringType,
            isRequired: true,
            allowedValues: ["1", "2"]);

        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AttributeDefinition_ShouldNormalizeAndDeduplicateAllowedValues()
    {
        var def = new CategoryAttributeDefinition(
            "  foldType  ",
            "  نوع الطي  ",
            AttributeDataType.String,
            isRequired: true,
            unit: "  نوع  ",
            allowedValues: ["Z-Fold", " z-fold ", "C-Fold", "  "]);

        Assert.Equal("foldType", def.Key);
        Assert.Equal("نوع الطي", def.Label);
        Assert.Equal("نوع", def.Unit);
        Assert.Equal(["Z-Fold", "C-Fold"], def.AllowedValues);
    }

    [Fact]
    public void AttributeSchema_ShouldThrow_WhenDuplicateKeysExistCaseInsensitively()
    {
        var attr1 = new CategoryAttributeDefinition("plyCount", "Label 1", AttributeDataType.String, true);
        var attr2 = new CategoryAttributeDefinition("PLYCOUNT", "Label 2", AttributeDataType.String, false);

        var act = () => new CategoryAttributeSchema([attr1, attr2]);

        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AttributeSchema_ShouldThrow_WhenExceedingMax30Attributes()
    {
        var tooMany = Enumerable.Range(1, 31)
            .Select(i => new CategoryAttributeDefinition($"attr_{i}", $"Label {i}", AttributeDataType.String, false))
            .ToList();

        var act = () => new CategoryAttributeSchema(tooMany);

        Assert.Throws<ArgumentException>(act);
    }
}
```

## File: burn-5m-test.js
```javascript
import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5169';
const CATEGORY_ID = Number(__ENV.CATEGORY_ID || 6);
const VUS = Number(__ENV.VUS || 100);

const ALLOWED_PACK_TYPES = [
  'Pull-Out Carton Box',
  'Flexible Nylon Pack',
  'Pocket Pack',
  'Individual Wrapped Roll',
  'Bulk Shrink Pack',
];

const ALLOWED_COLORS = [
  'White',
  'Off-White',
  'Natural Kraft',
  'Printed / Colored',
];

const createdIds = [];

export const options = {
  scenarios: {
    burn_5m_mixed: {
      executor: 'ramping-vus',
      startVUs: 20,
      stages: [
        { duration: '30s', target: VUS },
        { duration: '4m', target: VUS },
        { duration: '30s', target: 0 },
      ],
      gracefulRampDown: '10s',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.05'],
    'http_req_duration{kind:get_list}': ['p(95)<800', 'p(99)<1500'],
    'http_req_duration{kind:get_by_id}': ['p(95)<800', 'p(99)<1500'],
    'http_req_duration{kind:post_create}': ['p(95)<1500', 'p(99)<3000'],
  },
};

function buildProductPayload(suffix, categoryId = CATEGORY_ID) {
  const chosenPack = ALLOWED_PACK_TYPES[Math.abs(suffix.length) % ALLOWED_PACK_TYPES.length];
  const chosenColor = ALLOWED_COLORS[Math.abs(suffix.charCodeAt(suffix.length - 1)) % ALLOWED_COLORS.length];

  return JSON.stringify({
    sku: `SKU-BURN5M-${suffix}`,
    name: `Burn Tissue ${suffix}`,
    description: '5-minute burn stress test payload',
    categoryId,
    trackingMode: 1,
    shelfLifeDays: 365,
    maxStackLayers: 8,
    minStockLevel: 50,
    activateImmediately: true,
    physicalProperties: {
      grossWeightGrams: 520,
      netWeightGrams: 460,
      lengthCm: 22,
      widthCm: 16,
      heightCm: 12,
      packagingType: 1,
      packCapacity: 24,
      storageZone: 1,
    },
    technicalSpecs: {
      plyCount: 2,
      baseWeightGsm: 16,
      individualPackType: chosenPack,
      color: chosenColor,
    },
  });
}

export default function () {
  const iter = __ITER;
  const vu = __VU;
  const suffix = `${vu}-${iter}-${Date.now()}-${Math.floor(Math.random() * 10000)}`;
  const bucket = iter % 10;

  if (bucket === 0 || bucket === 5) {
    const res = http.post(
      `${BASE_URL}/api/catalog/products`,
      buildProductPayload(suffix),
      {
        headers: { 'Content-Type': 'application/json' },
        tags: { kind: 'post_create' },
      }
    );

    const ok = check(res, {
      'POST create 200 or 201': (r) => r.status === 200 || r.status === 201,
    });

    if (ok && createdIds.length < 3000) {
      try {
        const body = res.json();
        const id = body?.data?.id ?? body?.id;
        if (id) {
          createdIds.push(id);
        }
      } catch (_) {}
    }
  } else if (bucket === 6 && createdIds.length > 0) {
    const id = createdIds[Math.floor(Math.random() * createdIds.length)];
    const res = http.get(`${BASE_URL}/api/catalog/products/${id}`, {
      tags: { kind: 'get_by_id' },
    });

    check(res, {
      'GET by id 200 or 404': (r) => r.status === 200 || r.status === 404,
    });
  } else if (bucket === 9) {
    const badPayload = buildProductPayload(suffix, 999999);
    const res = http.post(`${BASE_URL}/api/catalog/products`, badPayload, {
      headers: { 'Content-Type': 'application/json' },
      tags: { kind: 'post_invalid' },
    });

    check(res, {
      'POST invalid returns 400 or 404': (r) => r.status === 400 || r.status === 404,
    });
  } else {
    const page = (iter % 20) + 1;
    const pageSize = iter % 2 === 0 ? 20 : 50;
    const res = http.get(`${BASE_URL}/api/catalog/products?page=${page}&pageSize=${pageSize}`, {
      tags: { kind: 'get_list' },
    });

    check(res, {
      'GET list 200': (r) => r.status === 200,
    });
  }

  sleep(0.01);
}
```

## File: docker-compose.yml
```yaml
services:
  seq:
    image: datalust/seq:2024.3
    container_name: finex-seq
    restart: unless-stopped
    init: true
    security_opt:
      - no-new-privileges:true
    environment:
      - "ACCEPT_EULA=Y"
      - "SEQ_FIRSTRUN_ADMINUSERNAME=${SEQ_ADMIN_USER:?Set SEQ_ADMIN_USER}"
      - "SEQ_FIRSTRUN_ADMINPASSWORD=${SEQ_ADMIN_PASSWORD:?Set SEQ_ADMIN_PASSWORD}"
      - "SEQ_API_CANONICALURI=${SEQ_API_CANONICALURI:-http://127.0.0.1:5341}"
    ports:
      - "${SEQ_HOST_BIND_IP:-127.0.0.1}:${SEQ_HOST_PORT:-5341}:80"
    volumes:
      - type: volume
        source: seq_data
        target: /data
    deploy:
      resources:
        limits:
          cpus: "1.0"
          memory: 1G
        reservations:
          cpus: "0.25"
          memory: 256M
    logging:
      driver: json-file
      options:
        max-size: "10m"
        max-file: "3"

volumes:
  seq_data:
    name: finex-seq-data
```

## File: Finex.slnx
```
<Solution>
  <Project Path="Finex.API/Finex.API.csproj" />
  <Project Path="Finex.Application/Finex.Application.csproj" />
  <Project Path="Finex.Domain/Finex.Domain.csproj" />
  <Project Path="Finex.Infrastructure/Finex.Infrastructure.csproj" />
</Solution>
```

## File: get-by-id-loadtest.js
```javascript
import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = 'https://localhost:7046/api/catalog/products';

export const options = {
  vus: 150,
  duration: '20s',
  insecureSkipTLSVerify: true,
};

export function setup() {
  const createdIds = [];
  const seedCount = 50;

  for (let i = 0; i < seedCount; i++) {
    const tag = `GET-SEED-${Date.now()}-${i}-${Math.floor(Math.random() * 100000)}`;
    const payload = JSON.stringify({
      sku: tag,
      name: `Seed Product ${tag}`,
      categoryId: 1,
      storageZone: 1,
      trackingMode: 1,
      status: 1,
      physicalProperties: {
        widthCm: 10,
        heightCm: 10,
        lengthCm: 10,
        storageZone: 1,
        packCapacity: 1,
        packagingType: 1,
        netWeightGrams: 500,
        grossWeightGrams: 550,
      },
    });

    const res = http.post(BASE_URL, payload, {
      headers: { 'Content-Type': 'application/json' },
      timeout: '5s',
    });

    if (res.status === 200 || res.status === 201) {
      const body = res.json();
      const id = body?.data?.id ?? body?.id;
      if (id) {
        createdIds.push(id);
      }
    }
  }

  if (createdIds.length === 0) {
    throw new Error('لم يتم إنشاء أي منتجات تجريبية في setup؛ تأكد أن الـ API شغال و categoryId=1 موجود.');
  }

  return { ids: createdIds };
}

export default function (data) {
  const randomIndex = Math.floor(Math.random() * data.ids.length);
  const id = data.ids[randomIndex];

  const res = http.get(`${BASE_URL}/${id}`, {
    timeout: '5s',
  });

  check(res, {
    'status is 200': (r) => r.status === 200,
  });
}
```

## File: get-list-30s-loadtest.js
```javascript
import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5169';
const CATEGORY_ID = Number(__ENV.CATEGORY_ID || 6);

export const options = {
  scenarios: {
    get_list_30s_mixed: {
      executor: 'constant-vus',
      vus: 20,
      duration: '30s',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    'http_req_duration{kind:get}': ['p(95)<500', 'p(99)<1000'],
    'http_req_duration{kind:post}': ['p(95)<1000', 'p(99)<2000'],
  },
};

export default function () {
  const iter = __ITER;
  const isPost = iter % 5 === 0;

  if (isPost) {
    const suffix = `${__VU}-${iter}-${Date.now()}`;
    const payload = JSON.stringify({
      sku: `SKU-30S-${suffix}`,
      name: `Tissue Roll 30S ${suffix}`,
      description: null,
      categoryId: CATEGORY_ID,
      trackingMode: 1,
      shelfLifeDays: 365,
      maxStackLayers: null,
      minStockLevel: null,
      activateImmediately: true,
      physicalProperties: {
        grossWeightGrams: 500,
        netWeightGrams: 450,
        lengthCm: 20,
        widthCm: 15,
        heightCm: 12,
        packagingType: 1,
        packCapacity: 24,
        storageZone: 1,
      },
      technicalSpecs: {
        plyCount: 2,
        baseWeightGsm: 16,
        individualPackType: 'Pull-Out Carton Box',
        color: 'White',
      },
    });

    const res = http.post(`${BASE_URL}/api/catalog/products`, payload, {
      headers: { 'Content-Type': 'application/json' },
      tags: { kind: 'post' },
    });

    check(res, {
      'POST status is 200 or 201': (r) => r.status === 200 || r.status === 201,
    });
  } else {
    const page = (iter % 10) + 1;
    const res = http.get(`${BASE_URL}/api/catalog/products?page=${page}&pageSize=20`, {
      tags: { kind: 'get' },
    });

    check(res, {
      'GET status is 200': (r) => r.status === 200,
    });
  }

  sleep(0.1);
}
```

## File: loadtest.js
```javascript
import http from 'k6/http';
import { check } from 'k6';

export const options = {
  vus: 50,
  duration: '15s',
  insecureSkipTLSVerify: true,
};

export default function () {
  const uniqueId = `${__VU}-${__ITER}-${Date.now()}-${Math.floor(Math.random() * 100000)}`;

  const payload = JSON.stringify({
    sku: `LOAD-TEST-SKU-${uniqueId}`,
    name: `Load Test Product ${uniqueId}`,
    categoryId: 1,
    storageZone: 1,
    trackingMode: 1,
    status: 1,
    physicalProperties: {
      widthCm: 10,
      heightCm: 10,
      lengthCm: 10,
      storageZone: 1,
      packCapacity: 1,
      packagingType: 1,
      netWeightGrams: 500,
      grossWeightGrams: 550,
    },
  });

  const params = {
    headers: {
      'Content-Type': 'application/json',
    },
    timeout: '5s',
  };

  const res = http.post('https://localhost:7046/api/catalog/products', payload, params);

  check(res, {
    'status is 200 or 201': (r) => r.status === 200 || r.status === 201,
  });
}
```

## File: mixed-3m-loadtest.js
```javascript
import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = 'https://localhost:7046/api/catalog/products';

export const options = {
  vus: 200,
  duration: '3m',
  insecureSkipTLSVerify: true,
};

export function setup() {
  const createdIds = [];
  const seedCount = 50;

  for (let i = 0; i < seedCount; i++) {
    const tag = `MIX-SEED-${Date.now()}-${i}-${Math.floor(Math.random() * 100000)}`;
    const payload = JSON.stringify({
      sku: tag,
      name: `Mix Seed Product ${tag}`,
      categoryId: 1,
      storageZone: 1,
      trackingMode: 1,
      status: 1,
      physicalProperties: {
        widthCm: 10,
        heightCm: 10,
        lengthCm: 10,
        storageZone: 1,
        packCapacity: 1,
        packagingType: 1,
        netWeightGrams: 500,
        grossWeightGrams: 550,
      },
    });

    const res = http.post(BASE_URL, payload, {
      headers: { 'Content-Type': 'application/json' },
      timeout: '10s',
    });

    if (res.status === 200 || res.status === 201) {
      const body = res.json();
      const id = body?.data?.id ?? body?.id;
      if (id) {
        createdIds.push(id);
      }
    }
  }

  if (createdIds.length === 0) {
    throw new Error('لم يتم إنشاء منتجات البداية في setup؛ تأكد أن الـ API شغال وأن categoryId=1 موجود.');
  }

  return { ids: createdIds };
}

export default function (data) {
  const roll = Math.random();

  if (roll < 0.7) {
    // 70%: GET by ID
    const id = data.ids[Math.floor(Math.random() * data.ids.length)];
    const res = http.get(`${BASE_URL}/${id}`, { timeout: '10s' });
    check(res, { 'GET by id is 200': (r) => r.status === 200 });
  } else if (roll < 0.9) {
    // 20%: GET list with pagination
    const page = Math.floor(Math.random() * 3) + 1;
    const res = http.get(`${BASE_URL}?page=${page}&pageSize=20`, { timeout: '10s' });
    check(res, { 'GET list is 200': (r) => r.status === 200 });
  } else {
    // 10%: POST new product
    const uniqueId = `${__VU}-${__ITER}-${Date.now()}-${Math.floor(Math.random() * 100000)}`;
    const payload = JSON.stringify({
      sku: `MIX-POST-${uniqueId}`,
      name: `Mix Post Product ${uniqueId}`,
      categoryId: 1,
      storageZone: 1,
      trackingMode: 1,
      status: 1,
      physicalProperties: {
        widthCm: 10,
        heightCm: 10,
        lengthCm: 10,
        storageZone: 1,
        packCapacity: 1,
        packagingType: 1,
        netWeightGrams: 500,
        grossWeightGrams: 550,
      },
    });

    const res = http.post(BASE_URL, payload, {
      headers: { 'Content-Type': 'application/json' },
      timeout: '10s',
    });

    check(res, { 'POST is 200 or 201': (r) => r.status === 200 || r.status === 201 });
  }
}
```

## File: product-payload.json
```json
{
  "sku": "LOAD-TEST-SKU-001",
  "barcode": "622000000001",
  "name": "Load Test Product",
  "categoryId": 1,
  "storageZone": 1,
  "trackingMode": 1,
  "status": 1,
  "physicalProperties": {
    "widthCm": 10,
    "heightCm": 10,
    "lengthCm": 10,
    "storageZone": 1,
    "packCapacity": 1,
    "packagingType": 1,
    "netWeightGrams": 500,
    "grossWeightGrams": 550
  }
}
```
