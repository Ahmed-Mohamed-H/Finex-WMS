using Finex.Application.DTOs.Products;
using Finex.Application.Services.Products;
using FluentValidation;

namespace Finex.Application.Validators.Products;

public sealed class PhysicalPropertiesDtoValidator : AbstractValidator<PhysicalPropertiesDto>
{
    public PhysicalPropertiesDtoValidator()
    {
        RuleFor(x => x.NetWeightGrams)
            .GreaterThan(0).WithMessage("Net weight must be greater than 0.");

        RuleFor(x => x.GrossWeightGrams)
            .GreaterThanOrEqualTo(x => x.NetWeightGrams)
            .WithMessage("Gross weight must be greater than or equal to net weight.");

        RuleFor(x => x.LengthCm)
            .GreaterThan(0).WithMessage("Length must be greater than 0.");

        RuleFor(x => x.WidthCm)
            .GreaterThan(0).WithMessage("Width must be greater than 0.");

        RuleFor(x => x.HeightCm)
            .GreaterThan(0).WithMessage("Height must be greater than 0.");

        RuleFor(x => x.PackagingType)
            .Must(CatalogReferenceMetadata.IsValidPackagingType)
            .WithMessage("Invalid packaging type.");

        RuleFor(x => x.StorageZone)
            .Must(CatalogReferenceMetadata.IsValidStorageZone)
            .WithMessage("Invalid storage zone.");

        RuleFor(x => x.PackCapacity)
            .GreaterThanOrEqualTo(1).WithMessage("Pack capacity must be at least 1.");

        RuleFor(x => x.CartonsPerPallet)
            .GreaterThanOrEqualTo(1).WithMessage("Cartons per pallet must be at least 1.")
            .When(x => x.CartonsPerPallet.HasValue);
    }
}