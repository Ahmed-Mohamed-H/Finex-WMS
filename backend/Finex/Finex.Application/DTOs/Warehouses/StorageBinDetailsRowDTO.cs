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
