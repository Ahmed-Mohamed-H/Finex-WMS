using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseDetailsDto(
     int Id,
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
     WarehouseStatus Status,
     DateTimeOffset CreatedAtUtc,
     DateTimeOffset? UpdatedAtUtc,
     string RowVersion,
     IReadOnlyList<WarehouseZoneDto> Zones);
}
