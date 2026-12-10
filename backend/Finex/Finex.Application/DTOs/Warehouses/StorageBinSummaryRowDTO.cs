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
