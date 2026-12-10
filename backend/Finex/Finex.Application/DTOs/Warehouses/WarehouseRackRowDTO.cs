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
