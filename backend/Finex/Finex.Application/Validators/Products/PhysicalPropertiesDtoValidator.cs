using Finex.Application.DTOs.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Products
{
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
                .IsInEnum().WithMessage("Invalid packaging type.");

            RuleFor(x => x.StorageZone)
                .IsInEnum().WithMessage("Invalid storage zone.");

            RuleFor(x => x.PackCapacity)
                .GreaterThanOrEqualTo(1).WithMessage("Pack capacity must be at least 1.");

            RuleFor(x => x.CartonsPerPallet)
                .GreaterThanOrEqualTo(1).WithMessage("Cartons per pallet must be at least 1.")
                .When(x => x.CartonsPerPallet.HasValue);
        }
    }
}
