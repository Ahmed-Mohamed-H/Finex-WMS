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