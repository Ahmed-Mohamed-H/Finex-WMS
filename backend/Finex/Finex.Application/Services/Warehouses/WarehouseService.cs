using System.Buffers.Binary;
using System.Diagnostics;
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
using Microsoft.Extensions.Logging;

namespace Finex.Application.Services.Warehouses;

public sealed class WarehouseService(
    IFinexDbContext dbContext,
    IDbExceptionClassifier dbExceptionClassifier,
    ILogger<WarehouseService> logger) : IWarehouseService
{
    public async Task<Result<PagedData<WarehouseSummaryDto>>> GetWarehousesAsync(
        WarehouseType? warehouseType = null,
        WarehouseStatus? status = null,
        string? governorate = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.GetWarehouses");
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        if (page < 1)
            return Error.Validation("Warehouse.InvalidPage", "Page number must be greater than or equal to 1.");

        if (pageSize is < 1 or > 100)
            return Error.Validation("Warehouse.InvalidPageSize", "Page size must be between 1 and 100.");

        var query = dbContext.Warehouses.AsNoTracking();

        if (warehouseType.HasValue)
            query = query.Where(w => w.WarehouseType == warehouseType.Value);

        if (status.HasValue)
            query = query.Where(w => w.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(governorate))
        {
            var gov = governorate.Trim();
            query = query.Where(w => w.Governorate == gov);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var upperTerm = term.ToUpperInvariant();
            query = query.Where(w =>
                w.Code.StartsWith(upperTerm) ||
                (w.PlantCode != null && w.PlantCode.StartsWith(upperTerm)) ||
                w.Name.Contains(term) ||
                w.City.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);

        List<WarehouseSummaryDto> items;
        if (totalCount == 0)
        {
            items = [];
        }
        else
        {
            var warehouses = await query
                .OrderBy(w => w.Code)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(w => w.Zones)
                    .ThenInclude(z => z.Aisles)
                        .ThenInclude(a => a.Racks)
                            .ThenInclude(r => r.Bins)
                .ToListAsync(ct);

            items = warehouses.Select(w => w.ToSummaryDto()).ToList();
        }

        return new PagedData<WarehouseSummaryDto>(items, page, pageSize, totalCount);
    }

    public async Task<Result<WarehouseDetailsDto>> GetWarehouseByIdAsync(int id, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.GetWarehouseById");
        activity?.SetTag("warehouse.id", id);

        if (id < 1)
            return Error.Validation("Warehouse.InvalidId", "Warehouse ID must be a positive integer.");

        var warehouse = await dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.Zones.OrderBy(z => z.Code))
                .ThenInclude(z => z.Aisles)
            .FirstOrDefaultAsync(w => w.Id == id, ct);

        if (warehouse is null)
            return Error.NotFound("Warehouse.NotFound", $"Warehouse with ID '{id}' was not found.");

        return warehouse.ToDetailsDto();
    }

    public async Task<Result<IReadOnlyList<WarehouseAisleDto>>> GetAislesByZoneAsync(
        int zoneId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.GetAislesByZone");
        activity?.SetTag("zone.id", zoneId);

        if (zoneId < 1)
            return Error.Validation("WarehouseZone.InvalidId", "Zone ID must be a positive integer.");

        var zoneExists = await dbContext.WarehouseZones
            .AsNoTracking()
            .AnyAsync(z => z.Id == zoneId, ct);

        if (!zoneExists)
            return Error.NotFound("WarehouseZone.NotFound", $"Warehouse zone with ID '{zoneId}' was not found.");

        var aisles = await dbContext.WarehouseAisles
            .AsNoTracking()
            .Where(a => a.WarehouseZoneId == zoneId)
            .OrderBy(a => a.Code)
            .Include(a => a.Racks)
            .ToListAsync(ct);

        return aisles.Select(a => a.ToDto()).ToList();
    }

    public async Task<Result<IReadOnlyList<WarehouseRackDto>>> GetRacksByAisleAsync(
        int aisleId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.GetRacksByAisle");
        activity?.SetTag("aisle.id", aisleId);

        if (aisleId < 1)
            return Error.Validation("WarehouseAisle.InvalidId", "Aisle ID must be a positive integer.");

        var aisleExists = await dbContext.WarehouseAisles
            .AsNoTracking()
            .AnyAsync(a => a.Id == aisleId, ct);

        if (!aisleExists)
            return Error.NotFound("WarehouseAisle.NotFound", $"Warehouse aisle with ID '{aisleId}' was not found.");

        var racks = await dbContext.WarehouseRacks
            .AsNoTracking()
            .Where(r => r.WarehouseAisleId == aisleId)
            .OrderBy(r => r.Code)
            .Include(r => r.Bins)
            .ToListAsync(ct);

        return racks.Select(r => r.ToDto()).ToList();
    }

    public async Task<Result<IReadOnlyList<StorageBinSummaryDto>>> GetBinsByRackAsync(
        int rackId,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.GetBinsByRack");
        activity?.SetTag("rack.id", rackId);

        if (rackId < 1)
            return Error.Validation("WarehouseRack.InvalidId", "Rack ID must be a positive integer.");

        var rackExists = await dbContext.WarehouseRacks
            .AsNoTracking()
            .AnyAsync(r => r.Id == rackId, ct);

        if (!rackExists)
            return Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found.");

        var bins = await dbContext.StorageBins
            .AsNoTracking()
            .Where(b => b.WarehouseRackId == rackId)
            .OrderBy(b => b.LevelNumber)
            .ThenBy(b => b.BinNumber)
            .ToListAsync(ct);

        return bins.Select(b => b.ToSummaryDto()).ToList();
    }

    public async Task<Result<WarehouseDetailsDto>> CreateWarehouseAsync(CreateWarehouseDto dto, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.CreateWarehouse");

        var normalizedCode = dto.Code.Trim().ToUpperInvariant();
        var normalizedPlantCode = dto.WarehouseType == WarehouseType.PlantBuffer && !string.IsNullOrWhiteSpace(dto.PlantCode)
            ? dto.PlantCode.Trim().ToUpperInvariant()
            : null;

        activity?.SetTag("warehouse.code", normalizedCode);
        activity?.SetTag("warehouse.type", dto.WarehouseType.ToString());

        var codeExists = await dbContext.Warehouses
            .AsNoTracking()
            .AnyAsync(w => w.Code == normalizedCode, ct);

        if (codeExists)
            return Error.Conflict("Warehouse.DuplicateCode", $"A warehouse with code '{normalizedCode}' already exists.");

        if (normalizedPlantCode is not null)
        {
            var plantExists = await dbContext.Warehouses
                .AsNoTracking()
                .AnyAsync(w => w.PlantCode == normalizedPlantCode, ct);

            if (plantExists)
                return Error.Conflict("Warehouse.DuplicatePlantCode", $"PlantCode '{normalizedPlantCode}' is already linked to another PlantBuffer warehouse.");
        }

        var defaultReceivingBin = new StorageBin
        {
            LevelNumber = 1,
            BinNumber = 1,
            BinCode = "L1-B01",
            LocationBarcode = WarehouseMapper.BuildLocationBarcode(normalizedCode, "Z0", "A00", "R00", 1, 1),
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
            Code = "R00",
            Side = RackSide.Left,
            TotalDistanceFromDockMeters = 0m,
            MaxLoadWeightGrams = 100_000_000L,
            IsActive = true,
            Bins = [defaultReceivingBin]
        };

        var defaultDockAisle = new WarehouseAisle
        {
            Code = "A00",
            EntranceDistanceFromDockMeters = 0m,
            AisleWidthCm = 400,
            IsActive = true,
            Racks = [defaultDockRack]
        };

        var defaultDockZone = new WarehouseZone
        {
            Code = "Z0",
            Name = "Default Receiving Dock",
            ZoneType = StorageZoneType.AmbientDry,
            VelocityClass = StorageVelocityClass.FastA,
            IsActive = true,
            Aisles = [defaultDockAisle]
        };

        var warehouse = dto.ToEntity();
        warehouse.Code = normalizedCode;
        warehouse.Name = dto.Name.Trim();
        warehouse.PlantCode = normalizedPlantCode;
        warehouse.Governorate = dto.Governorate.Trim();
        warehouse.City = dto.City.Trim();
        warehouse.Address = dto.Address.Trim();
        warehouse.CreatedAtUtc = DateTimeOffset.UtcNow;
        warehouse.Zones = [defaultDockZone];

        try
        {
            dbContext.Warehouses.Add(warehouse);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.DuplicateConflict");
            return Error.Conflict("Warehouse.DuplicateConflict", "A warehouse with the same Code or PlantCode already exists.");
        }

        logger.LogInformation(
            "Created warehouse {WarehouseId} ({Code}, Type: {Type}) with default receiving dock {DockBarcode}.",
            warehouse.Id, warehouse.Code, warehouse.WarehouseType, defaultReceivingBin.LocationBarcode);

        return warehouse.ToDetailsDto();
    }

    public async Task<Result<WarehouseDetailsDto>> UpdateWarehouseAsync(
        int id,
        UpdateWarehouseDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.UpdateWarehouse");
        activity?.SetTag("warehouse.id", id);

        if (id < 1)
            return Error.Validation("Warehouse.InvalidId", "Warehouse ID must be a positive integer.");

        if (!TryDecodeRowVersion(dto.RowVersion, out var clientRowVersion))
            return Error.Validation("Warehouse.InvalidRowVersion", "RowVersion must be a valid non-zero concurrency token.");

        var warehouse = await dbContext.Warehouses
            .Include(w => w.Zones.OrderBy(z => z.Code))
                .ThenInclude(z => z.Aisles)
            .FirstOrDefaultAsync(w => w.Id == id, ct);

        if (warehouse is null)
            return Error.NotFound("Warehouse.NotFound", $"Warehouse with ID '{id}' was not found.");

        dbContext.Warehouses.Entry(warehouse).Property(w => w.RowVersion).OriginalValue = clientRowVersion;

        dto.ApplyTo(warehouse);
        warehouse.Name = dto.Name.Trim();
        warehouse.Governorate = dto.Governorate.Trim();
        warehouse.City = dto.City.Trim();
        warehouse.Address = dto.Address.Trim();
        warehouse.UpdatedAtUtc = DateTimeOffset.UtcNow;

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Warehouse.ConcurrencyConflict");
            return Error.Conflict("Warehouse.ConcurrencyConflict", "The warehouse was modified by another user. Reload and retry.");
        }

        logger.LogInformation("Updated warehouse {WarehouseId} ({Code}) to status {Status}.", id, warehouse.Code, warehouse.Status);

        return warehouse.ToDetailsDto();
    }

    public async Task<Result<WarehouseZoneDto>> CreateZoneAsync(
        int warehouseId,
        CreateWarehouseZoneDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.CreateZone");
        activity?.SetTag("warehouse.id", warehouseId);

        if (warehouseId < 1)
            return Error.Validation("Warehouse.InvalidId", "Warehouse ID must be a positive integer.");

        var warehouseExists = await dbContext.Warehouses
            .AsNoTracking()
            .AnyAsync(w => w.Id == warehouseId, ct);

        if (!warehouseExists)
            return Error.NotFound("Warehouse.NotFound", $"Warehouse with ID '{warehouseId}' was not found.");

        var normalizedCode = dto.Code.Trim().ToUpperInvariant();

        var codeExists = await dbContext.WarehouseZones
            .AsNoTracking()
            .AnyAsync(z => z.WarehouseId == warehouseId && z.Code == normalizedCode, ct);

        if (codeExists)
            return Error.Conflict("WarehouseZone.DuplicateCode", $"Zone code '{normalizedCode}' already exists in this warehouse.");

        var zone = dto.ToEntity();
        zone.WarehouseId = warehouseId;
        zone.Code = normalizedCode;
        zone.Name = dto.Name.Trim();

        try
        {
            dbContext.WarehouseZones.Add(zone);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            return Error.Conflict("WarehouseZone.DuplicateCode", $"Zone code '{normalizedCode}' already exists in this warehouse.");
        }

        return zone.ToDto();
    }

    public async Task<Result<WarehouseAisleDto>> CreateAisleAsync(
        int zoneId,
        CreateWarehouseAisleDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.CreateAisle");
        activity?.SetTag("zone.id", zoneId);

        if (zoneId < 1)
            return Error.Validation("WarehouseZone.InvalidId", "Zone ID must be a positive integer.");

        var zoneExists = await dbContext.WarehouseZones
            .AsNoTracking()
            .AnyAsync(z => z.Id == zoneId, ct);

        if (!zoneExists)
            return Error.NotFound("WarehouseZone.NotFound", $"Warehouse zone with ID '{zoneId}' was not found.");

        var normalizedCode = dto.Code.Trim().ToUpperInvariant();

        var codeExists = await dbContext.WarehouseAisles
            .AsNoTracking()
            .AnyAsync(a => a.WarehouseZoneId == zoneId && a.Code == normalizedCode, ct);

        if (codeExists)
            return Error.Conflict("WarehouseAisle.DuplicateCode", $"Aisle code '{normalizedCode}' already exists in this zone.");

        var aisle = dto.ToEntity();
        aisle.WarehouseZoneId = zoneId;
        aisle.Code = normalizedCode;

        try
        {
            dbContext.WarehouseAisles.Add(aisle);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            return Error.Conflict("WarehouseAisle.DuplicateCode", $"Aisle code '{normalizedCode}' already exists in this zone.");
        }

        return aisle.ToDto();
    }

    public async Task<Result<WarehouseRackDto>> CreateRackAsync(
        int aisleId,
        CreateWarehouseRackDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.CreateRack");
        activity?.SetTag("aisle.id", aisleId);

        if (aisleId < 1)
            return Error.Validation("WarehouseAisle.InvalidId", "Aisle ID must be a positive integer.");

        var aisleExists = await dbContext.WarehouseAisles
            .AsNoTracking()
            .AnyAsync(a => a.Id == aisleId, ct);

        if (!aisleExists)
            return Error.NotFound("WarehouseAisle.NotFound", $"Warehouse aisle with ID '{aisleId}' was not found.");

        var normalizedCode = dto.Code.Trim().ToUpperInvariant();

        var codeExists = await dbContext.WarehouseRacks
            .AsNoTracking()
            .AnyAsync(r => r.WarehouseAisleId == aisleId && r.Code == normalizedCode, ct);

        if (codeExists)
            return Error.Conflict("WarehouseRack.DuplicateCode", $"Rack code '{normalizedCode}' already exists in this aisle.");

        var rack = dto.ToEntity();
        rack.WarehouseAisleId = aisleId;
        rack.Code = normalizedCode;

        try
        {
            dbContext.WarehouseRacks.Add(rack);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            return Error.Conflict("WarehouseRack.DuplicateCode", $"Rack code '{normalizedCode}' already exists in this aisle.");
        }

        return rack.ToDto();
    }

    public async Task<Result<BulkGenerateBinsResultDto>> BulkGenerateBinsAsync(
        int rackId,
        BulkGenerateBinsDto dto,
        CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.BulkGenerateBins");
        activity?.SetTag("rack.id", rackId);

        if (rackId < 1)
            return Error.Validation("WarehouseRack.InvalidId", "Rack ID must be a positive integer.");

        var rackInfo = await dbContext.WarehouseRacks
            .AsNoTracking()
            .Where(r => r.Id == rackId)
            .Select(r => new
            {
                r.Id,
                r.MaxLoadWeightGrams,
                RackCode = r.Code,
                AisleCode = r.WarehouseAisle.Code,
                ZoneCode = r.WarehouseAisle.WarehouseZone.Code,
                WarehouseCode = r.WarehouseAisle.WarehouseZone.Warehouse.Code,
                ExistingBins = r.Bins.Select(b => new { b.LevelNumber, b.BinNumber, b.MaxWeightGrams }).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (rackInfo is null)
            return Error.NotFound("WarehouseRack.NotFound", $"Warehouse rack with ID '{rackId}' was not found.");

        var levelsCount = dto.EndLevel - dto.StartLevel + 1;
        var totalNewBins = levelsCount * dto.BinsPerLevel;

        var existingAllocatedWeight = rackInfo.ExistingBins.Sum(b => b.MaxWeightGrams);
        var addedAllocatedWeight = totalNewBins * dto.MaxWeightGrams;
        if (existingAllocatedWeight + addedAllocatedWeight > rackInfo.MaxLoadWeightGrams)
        {
            return Error.Validation(
                "StorageBin.ExceedsRackLoadLimit",
                $"Total bin weight capacity ({existingAllocatedWeight + addedAllocatedWeight:N0} g) exceeds rack structural limit ({rackInfo.MaxLoadWeightGrams:N0} g).");
        }

        var existingCoords = rackInfo.ExistingBins
            .Select(b => (b.LevelNumber, b.BinNumber))
            .ToHashSet();

        var newBins = new List<StorageBin>(totalNewBins);
        for (int level = dto.StartLevel; level <= dto.EndLevel; level++)
        {
            for (int binNum = 1; binNum <= dto.BinsPerLevel; binNum++)
            {
                if (existingCoords.Contains((level, binNum)))
                {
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

        try
        {
            dbContext.StorageBins.AddRange(newBins);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (dbExceptionClassifier.IsUniqueConstraintViolation(ex, out _))
        {
            return Error.Conflict("StorageBin.DuplicateConflict", "One or more generated bin barcodes or positions already exist.");
        }

        logger.LogInformation(
            "Generated {Count} storage bins on rack {RackId} ({WarehouseCode}-{ZoneCode}-{AisleCode}-{RackCode}).",
            newBins.Count, rackId, rackInfo.WarehouseCode, rackInfo.ZoneCode, rackInfo.AisleCode, rackInfo.RackCode);

        var summaries = newBins.Select(b => b.ToSummaryDto()).ToList();
        return new BulkGenerateBinsResultDto(rackId, summaries.Count, summaries);
    }

    public async Task<Result<StorageBinDetailsDto>> GetBinByBarcodeAsync(string locationBarcode, CancellationToken ct = default)
    {
        using var activity = FinexTelemetry.ActivitySource.StartActivity("WarehouseService.GetBinByBarcode");

        if (string.IsNullOrWhiteSpace(locationBarcode))
            return Error.Validation("StorageBin.InvalidBarcode", "Location barcode is required.");

        var normalizedBarcode = locationBarcode.Trim().ToUpperInvariant();
        activity?.SetTag("bin.barcode", normalizedBarcode);

        var bin = await dbContext.StorageBins
            .AsNoTracking()
            .Include(b => b.WarehouseRack)
                .ThenInclude(r => r.WarehouseAisle)
                    .ThenInclude(a => a.WarehouseZone)
                        .ThenInclude(z => z.Warehouse)
            .Include(b => b.StockItems.OrderBy(s => s.ExpiryDate).ThenBy(s => s.Id))
                .ThenInclude(s => s.Product)
            .Include(b => b.StockItems)
                .ThenInclude(s => s.SsccBarcode)
            .FirstOrDefaultAsync(b => b.LocationBarcode == normalizedBarcode, ct);

        if (bin is null)
            return Error.NotFound("StorageBin.NotFound", $"Storage bin with barcode '{normalizedBarcode}' was not found.");

        return bin.ToDetailsDto();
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
}