using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Products
{
    public sealed record CreateProductDto(
     string Sku,
     string? UnitBarcode,
     string? CartonBarcode,
     string Name,
     string? Description,
     int CategoryId,
     PhysicalPropertiesDto PhysicalProperties,
     Dictionary<string, object?>? TechnicalSpecs,
     TrackingMode TrackingMode = TrackingMode.BatchOnly,
     int? ShelfLifeDays = null,
     int? MaxStackLayers = null,
     int? MinStockLevel = null,
     bool ActivateImmediately = false);
}
