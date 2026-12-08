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
