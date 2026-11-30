using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record ProductDetailsDto(
     int Id,
     string Sku,
     string? UnitBarcode,
     string? CartonBarcode,
     string Name,
     string? Description,
     int CategoryId,
     string CategoryCode,
     string CategoryName,
     PhysicalPropertiesResponseDto PhysicalProperties,
     IReadOnlyDictionary<string, object?> TechnicalSpecs,
     TrackingMode TrackingMode,
     int? ShelfLifeDays,
     int? MaxStackLayers,
     int? MinStockLevel,
     ProductStatus Status,
     bool CanReceiveFromProduction,
     bool CanDispatchFromWarehouse,
     DateTimeOffset CreatedAtUtc,
     DateTimeOffset? UpdatedAtUtc,
     string RowVersion);
}
