using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record PhysicalPropertiesDto(
     decimal GrossWeightGrams,
     decimal NetWeightGrams,
     decimal LengthCm,
     decimal WidthCm,
     decimal HeightCm,
     PackagingType PackagingType,
     int PackCapacity,
     StorageZoneType StorageZone,
     int? CartonsPerPallet = null);
}
