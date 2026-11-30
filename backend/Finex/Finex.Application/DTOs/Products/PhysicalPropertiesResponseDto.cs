using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record PhysicalPropertiesResponseDto(
      decimal GrossWeightGrams,
      decimal NetWeightGrams,
      decimal LengthCm,
      decimal WidthCm,
      decimal HeightCm,
      decimal VolumeCm3,
      PackagingType PackagingType,
      int PackCapacity,
      StorageZoneType StorageZone,
      int? CartonsPerPallet);
}
