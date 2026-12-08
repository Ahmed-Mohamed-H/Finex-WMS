using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record CreateWarehouseRackDto(
     string Code,
     RackSide Side,
     decimal TotalDistanceFromDockMeters,
     long MaxLoadWeightGrams,
     bool IsActive = true);
}
