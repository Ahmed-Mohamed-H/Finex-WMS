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
        var result = await warehouseService.CreateRackAsync(aisleId, request, idempotencyKey, actorId, ct);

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