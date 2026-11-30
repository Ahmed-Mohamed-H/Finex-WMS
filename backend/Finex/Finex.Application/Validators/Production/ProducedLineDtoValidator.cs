using Finex.Application.DTOs.Production;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Production
{
    public sealed class ProducedLineDtoValidator : AbstractValidator<ProducedLineDto>
    {
        public ProducedLineDtoValidator()
        {
            RuleFor(x => x.Sku)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.UnitName)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.UnitBarcode)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Quantity)
                .GreaterThan(0);

            RuleFor(x => x.ProductionDate)
                .NotEqual(default(DateOnly));

            RuleFor(x => x.ExpiryDate)
                .NotEqual(default(DateOnly))
                .GreaterThanOrEqualTo(x => x.ProductionDate)
                .WithMessage("Expiry date cannot be earlier than production date.");

            RuleFor(x => x.Containers)
                .NotNull()
                .Must(x => x.Count <= 500)
                .WithMessage("A single produced line cannot exceed 500 root containers.");

            RuleFor(x => x)
                .Must(x => x.Containers.Count == 0 || x.Containers.Sum(c => c.UnitsQuantity) == x.Quantity)
                .WithMessage("The sum of root containers' UnitsQuantity must equal the produced line Quantity.");

            RuleFor(x => x.Containers)
                .Must(HaveUniqueSsccBarcodes)
                .WithMessage("Duplicate SSCC barcodes found within the same produced line.");

            RuleForEach(x => x.Containers)
                .SetValidator(new ProducedContainerDtoValidator());
        }

        private static bool HaveUniqueSsccBarcodes(IReadOnlyList<ProducedContainerDto> containers)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var container in containers)
            {
                if (!seen.Add(container.SsccBarcode.Trim()))
                    return false;

                foreach (var child in container.ChildContainers)
                {
                    if (!seen.Add(child.SsccBarcode.Trim()))
                        return false;
                }
            }

            return true;
        }
    }
}
