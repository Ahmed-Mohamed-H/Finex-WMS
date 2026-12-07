using Finex.Application.DTOs.Products;
using Finex.Domain.Entities.Products;
using Finex.Domain.ValueObjects.Products;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings.Products;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class ProductMapper
{
    public static partial PhysicalPropertiesResponseDto ToResponseDto(this PhysicalProperties vo);

    [MapProperty([nameof(Product.Category), nameof(Product.Category.Code)], nameof(ProductDetailsDto.CategoryCode))]
    [MapProperty([nameof(Product.Category), nameof(Product.Category.Name)], nameof(ProductDetailsDto.CategoryName))]
    [MapProperty(nameof(Product.TechnicalSpecs), nameof(ProductDetailsDto.TechnicalSpecs), Use = nameof(MapSpecs))]
    [MapProperty(nameof(Product.RowVersion), nameof(ProductDetailsDto.RowVersion), Use = nameof(MapRowVersion))]
    public static partial ProductDetailsDto ToDetailsDto(this Product entity);

    public static ProductDetailsDto ToDetailsDtoWithCategory(
        this Product entity,
        string categoryCode,
        string categoryName)
    {
        return new ProductDetailsDto(
            entity.Id,
            entity.Sku,
            entity.UnitBarcode,
            entity.CartonBarcode,
            entity.Name,
            entity.Description,
            entity.CategoryId,
            categoryCode,
            categoryName,
            entity.PhysicalProperties.ToResponseDto(),
            MapSpecs(entity.TechnicalSpecs),
            entity.TrackingMode,
            entity.ShelfLifeDays,
            entity.MaxStackLayers,
            entity.MinStockLevel,
            entity.Status,
            entity.CanReceiveFromProduction,
            entity.CanDispatchFromWarehouse,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc,
            MapRowVersion(entity.RowVersion));
    }

    private static IReadOnlyDictionary<string, object?> MapSpecs(Dictionary<string, object?>? specs)
    {
        if (specs is null || specs.Count == 0)
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        return new Dictionary<string, object?>(specs, StringComparer.OrdinalIgnoreCase);
    }

    private static string MapRowVersion(byte[]? rowVersion)
        => rowVersion is { Length: > 0 } ? Convert.ToBase64String(rowVersion) : string.Empty;
}