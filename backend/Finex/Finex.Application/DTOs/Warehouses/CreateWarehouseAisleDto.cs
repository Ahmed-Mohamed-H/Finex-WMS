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
