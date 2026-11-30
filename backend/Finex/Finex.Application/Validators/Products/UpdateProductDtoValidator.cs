using Finex.Application.DTOs.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Catalog;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Products
{
    public sealed class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductDtoValidator()
        {
            RuleFor(x => x.Sku)
                .NotEmpty().WithMessage("SKU is required.")
                .MaximumLength(64).WithMessage("SKU cannot exceed 64 characters.")
                .Matches("^[A-Za-z0-9._-]+$").WithMessage("SKU can only contain English letters, numbers, dots, hyphens, and underscores.");

            RuleFor(x => x.UnitBarcode)
                .MaximumLength(64).WithMessage("Unit barcode cannot exceed 64 characters.")
                .Matches("^[A-Za-z0-9._-]+$").WithMessage("Unit barcode contains invalid characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.UnitBarcode));

            RuleFor(x => x.CartonBarcode)
                .MaximumLength(64).WithMessage("Carton barcode cannot exceed 64 characters.")
                .Matches("^[A-Za-z0-9._-]+$").WithMessage("Carton barcode contains invalid characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.CartonBarcode));

            RuleFor(x => x)
                .Must(x => string.IsNullOrWhiteSpace(x.UnitBarcode)
                        || string.IsNullOrWhiteSpace(x.CartonBarcode)
                        || !string.Equals(x.UnitBarcode.Trim(), x.CartonBarcode.Trim(), StringComparison.OrdinalIgnoreCase))
                .WithMessage("UnitBarcode and CartonBarcode must be distinct.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(200).WithMessage("Product name cannot exceed 200 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
                .When(x => x.Description is not null);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId must be a positive integer.");

            RuleFor(x => x.PhysicalProperties)
                .NotNull().WithMessage("Physical properties are required.")
                .SetValidator(new PhysicalPropertiesDtoValidator());

            RuleFor(x => x.TechnicalSpecs)
                .Must(specs => specs!.Count <= CategoryAttributeSchema.MaxAttributesPerCategory)
                .WithMessage($"TechnicalSpecs cannot exceed {CategoryAttributeSchema.MaxAttributesPerCategory} attributes.")
                .When(x => x.TechnicalSpecs is not null);

            RuleForEach(x => x.TechnicalSpecs)
                .ChildRules(pair =>
                {
                    pair.RuleFor(kvp => kvp.Key)
                        .NotEmpty().WithMessage("Specification key cannot be empty.")
                        .MaximumLength(CategoryAttributeDefinition.MaxKeyLength);
                })
                .When(x => x.TechnicalSpecs is not null);

            RuleFor(x => x.TrackingMode)
                .IsInEnum().WithMessage("Invalid tracking mode.");

            RuleFor(x => x.ShelfLifeDays)
                .NotNull().GreaterThan(0)
                .When(x => x.TrackingMode == TrackingMode.BatchAndExpiry)
                .WithMessage("ShelfLifeDays is required and must be greater than 0 when TrackingMode is BatchAndExpiry.");

            RuleFor(x => x.ShelfLifeDays)
                .GreaterThan(0).WithMessage("ShelfLifeDays must be greater than 0.")
                .When(x => x.TrackingMode != TrackingMode.BatchAndExpiry && x.ShelfLifeDays.HasValue);

            RuleFor(x => x.MaxStackLayers)
                .GreaterThanOrEqualTo(1).WithMessage("MaxStackLayers must be at least 1.")
                .When(x => x.MaxStackLayers.HasValue);

            RuleFor(x => x.MinStockLevel)
                .GreaterThanOrEqualTo(0).WithMessage("MinStockLevel cannot be negative.")
                .When(x => x.MinStockLevel.HasValue);

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion is required for optimistic concurrency.")
                .Must(rv =>
                {
                    Span<byte> buffer = stackalloc byte[16];
                    return Convert.TryFromBase64String(rv, buffer, out var bytesWritten) && bytesWritten == 8;
                })
                .WithMessage("RowVersion must be a valid 8-byte Base64 concurrency token.");
        }
    }
}
