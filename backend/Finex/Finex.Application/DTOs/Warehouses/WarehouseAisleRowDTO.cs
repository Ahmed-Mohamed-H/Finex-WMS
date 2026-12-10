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
