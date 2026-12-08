using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record UpdateWarehouseDto(
     string Name,
     string Governorate,
     string City,
     string Address,
     decimal Latitude,
     decimal Longitude,
     TimeOnly OperatingStartTime,
     TimeOnly OperatingEndTime,
     WarehouseStatus Status,
     string RowVersion);
}
