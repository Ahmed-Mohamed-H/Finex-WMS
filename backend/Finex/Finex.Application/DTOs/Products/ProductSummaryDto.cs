using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record ProductSummaryDto(
     int Id,
     string Sku,
     string? UnitBarcode,
     string? CartonBarcode,
     string Name,
     int CategoryId,
     string CategoryCode,
     string CategoryName,
     PackagingType PackagingType,
     int PackCapacity,
     StorageZoneType StorageZone,
     TrackingMode TrackingMode,
     ProductStatus Status);
}
