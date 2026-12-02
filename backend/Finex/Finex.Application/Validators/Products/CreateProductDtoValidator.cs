using Finex.Application.DTOs.Products;
using FluentValidation;

namespace Finex.Application.Validators.Products;

public sealed class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        ProductValidationRules.ApplyCommonRules(
            this,
            x => x.Sku,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.Name,
            x => x.Description,
            x => x.Description,
            x => x.CategoryId,
            x => x.PhysicalProperties,
            x => x.TechnicalSpecs,
            x => x.TechnicalSpecs,
            x => x.TrackingMode,
            x => x.TrackingMode,
            x => x.ShelfLifeDays,
            x => x.ShelfLifeDays,
            x => x.MaxStackLayers,
            x => x.MaxStackLayers,
            x => x.MinStockLevel,
            x => x.MinStockLevel);
    }
}