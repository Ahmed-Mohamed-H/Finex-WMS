using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record CreateWarehouseDto(
     string Code,
     string Name,
     WarehouseType WarehouseType,
     string? PlantCode,
     string Governorate,
     string City,
     string Address,
     decimal Latitude,
     decimal Longitude,
     TimeOnly OperatingStartTime,
     TimeOnly OperatingEndTime,
     bool ActivateImmediately = true);
}
