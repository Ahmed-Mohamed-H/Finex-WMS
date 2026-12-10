using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record WarehouseZoneRowDTO(
      int Id,
      int WarehouseId,
      string Code,
      string Name,
      StorageZoneType ZoneType,
      StorageVelocityClass VelocityClass,
      bool IsActive,
      int AislesCount);
}
