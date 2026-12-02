using System.Linq.Expressions;
using Finex.Application.DTOs.Products;
using Finex.Application.Services.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Catalog;
using FluentValidation;

namespace Finex.Application.Validators.Products;

internal static class ProductValidationRules
{
    internal static readonly PhysicalPropertiesDtoValidator SharedPhysicalValidator = new();

    public static bool IsValidCodeToken(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var span = value.AsSpan().Trim();
        return span.Length is >= 1 and <= 64
               && span.IndexOfAnyExcept(CatalogReferenceMetadata.AllowedCodeChars) < 0;
    }

    public static void ApplyCommonRules<TDto>(
        AbstractValidator<TDto> validator,
        Expression<Func<TDto, string>> skuSelector,
        Expression<Func<TDto, string?>> unitBarcodeSelector,
        Expression<Func<TDto, string?>> cartonBarcodeSelector,
        Func<TDto, string?> getUnitBarcode,
        Func<TDto, string?> getCartonBarcode,
        Expression<Func<TDto, string>> nameSelector,
        Expression<Func<TDto, string?>> descriptionSelector,
        Func<TDto, string?> getDescription,
        Expression<Func<TDto, int>> categoryIdSelector,
        Expression<Func<TDto, PhysicalPropertiesDto>> physicalPropsSelector,
        Expression<Func<TDto, IEnumerable<KeyValuePair<string, object?>>?>> specsSelector,
        Func<TDto, Dictionary<string, object?>?> getSpecs,
        Expression<Func<TDto, TrackingMode>> trackingModeSelector,
        Func<TDto, TrackingMode> getTrackingMode,
        Expression<Func<TDto, int?>> shelfLifeSelector,
        Func<TDto, int?> getShelfLife,
        Expression<Func<TDto, int?>> maxStackLayersSelector,
        Func<TDto, int?> getMaxStackLayers,
        Expression<Func<TDto, int?>> minStockLevelSelector,
        Func<TDto, int?> getMinStockLevel)
    {
        validator.RuleFor(skuSelector)
            .NotEmpty().WithMessage("SKU is required.")
            .MaximumLength(64).WithMessage("SKU cannot exceed 64 characters.")
            .Must(IsValidCodeToken).WithMessage("SKU can only contain English letters, numbers, dots, hyphens, and underscores.");

        validator.RuleFor(unitBarcodeSelector)
            .MaximumLength(64).WithMessage("Unit barcode cannot exceed 64 characters.")
            .Must(IsValidCodeToken).WithMessage("Unit barcode contains invalid characters.")
            .When(x => !string.IsNullOrWhiteSpace(getUnitBarcode(x)));

        validator.RuleFor(cartonBarcodeSelector)
            .MaximumLength(64).WithMessage("Carton barcode cannot exceed 64 characters.")
            .Must(IsValidCodeToken).WithMessage("Carton barcode contains invalid characters.")
            .When(x => !string.IsNullOrWhiteSpace(getCartonBarcode(x)));

        validator.RuleFor(x => x)
            .Must(x =>
            {
                var unit = getUnitBarcode(x);
                var carton = getCartonBarcode(x);
                return string.IsNullOrWhiteSpace(unit)
                       || string.IsNullOrWhiteSpace(carton)
                       || !string.Equals(unit.Trim(), carton.Trim(), StringComparison.OrdinalIgnoreCase);
            })
            .WithMessage("UnitBarcode and CartonBarcode must be distinct.");

        validator.RuleFor(nameSelector)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name cannot exceed 200 characters.");

        validator.RuleFor(descriptionSelector)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => getDescription(x) is not null);

        validator.RuleFor(categoryIdSelector)
            .GreaterThan(0).WithMessage("CategoryId must be a positive integer.");

        validator.RuleFor(physicalPropsSelector)
            .NotNull().WithMessage("Physical properties are required.")
            .SetValidator(SharedPhysicalValidator);

        validator.RuleFor(x => getSpecs(x))
            .Must(specs => specs!.Count <= CategoryAttributeSchema.MaxAttributesPerCategory)
            .WithMessage($"TechnicalSpecs cannot exceed {CategoryAttributeSchema.MaxAttributesPerCategory} attributes.")
            .When(x => getSpecs(x) is not null);

        validator.RuleForEach(specsSelector)
            .ChildRules(pair =>
            {
                pair.RuleFor(kvp => kvp.Key)
                    .NotEmpty().WithMessage("Specification key cannot be empty.")
                    .MaximumLength(CategoryAttributeDefinition.MaxKeyLength);
            })
            .When(x => getSpecs(x) is not null);

        validator.RuleFor(trackingModeSelector)
            .Must(CatalogReferenceMetadata.IsValidTrackingMode)
            .WithMessage("Invalid tracking mode.");

        validator.RuleFor(shelfLifeSelector)
            .NotNull().GreaterThan(0)
            .When(x => getTrackingMode(x) == TrackingMode.BatchAndExpiry)
            .WithMessage("ShelfLifeDays is required and must be greater than 0 when TrackingMode is BatchAndExpiry.");

        validator.RuleFor(shelfLifeSelector)
            .GreaterThan(0).WithMessage("ShelfLifeDays must be greater than 0.")
            .When(x => getTrackingMode(x) != TrackingMode.BatchAndExpiry && getShelfLife(x).HasValue);

        validator.RuleFor(maxStackLayersSelector)
            .GreaterThanOrEqualTo(1).WithMessage("MaxStackLayers must be at least 1.")
            .When(x => getMaxStackLayers(x).HasValue);

        validator.RuleFor(minStockLevelSelector)
            .GreaterThanOrEqualTo(0).WithMessage("MinStockLevel cannot be negative.")
            .When(x => getMinStockLevel(x).HasValue);
    }
}