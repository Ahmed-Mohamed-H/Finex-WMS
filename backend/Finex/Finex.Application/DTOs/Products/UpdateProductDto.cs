using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record UpdateProductDto(
     string Sku,
     string? UnitBarcode,
     string? CartonBarcode,
     string Name,
     string? Description,
     int CategoryId,
     PhysicalPropertiesDto PhysicalProperties,
     Dictionary<string, object?>? TechnicalSpecs,
     TrackingMode TrackingMode,
     int? ShelfLifeDays,
     int? MaxStackLayers,
     int? MinStockLevel,
     string RowVersion);
}
