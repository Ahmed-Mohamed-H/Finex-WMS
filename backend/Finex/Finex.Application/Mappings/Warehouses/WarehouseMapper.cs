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
