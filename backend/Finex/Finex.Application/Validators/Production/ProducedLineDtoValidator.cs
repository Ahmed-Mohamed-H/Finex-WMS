using Finex.Application.DTOs.Production;
using FluentValidation;

namespace Finex.Application.Validators.Production;

public sealed class ProducedLineDtoValidator : AbstractValidator<ProducedLineDto>
{
    private const int MaxRootContainersPerLine = 500;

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
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(x => x.Count <= MaxRootContainersPerLine)
            .WithMessage($"A single produced line cannot exceed {MaxRootContainersPerLine} root containers.")
            .Must(HaveUniqueSsccBarcodes)
            .WithMessage("Duplicate SSCC barcodes found within the same produced line.");

        RuleFor(x => x)
            .Must(x => x.Containers.Sum(c => (long)c.UnitsQuantity) == x.Quantity)
            .When(x => x.Containers is { Count: > 0 and <= MaxRootContainersPerLine }
                       && x.Containers.All(c => c is not null))
            .WithMessage("The sum of root containers' UnitsQuantity must equal the produced line Quantity.");

        RuleForEach(x => x.Containers)
            .NotNull()
            .WithMessage("Produced container entries cannot be null.");

        RuleForEach(x => x.Containers)
            .Where(c => c is not null)
            .SetValidator(new ProducedContainerDtoValidator());
    }

    private static bool HaveUniqueSsccBarcodes(IReadOnlyList<ProducedContainerDto>? containers)
    {
        if (containers is null)
            return true;

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var container in containers)
        {
            if (container is null)
                continue;

            if (!string.IsNullOrWhiteSpace(container.SsccBarcode) &&
                !seen.Add(container.SsccBarcode.Trim()))
            {
                return false;
            }

            if (container.ChildContainers is null ||
                container.ChildContainers.Count > ProducedContainerDtoValidator.MaxChildContainersPerPallet)
            {
                continue;
            }

            foreach (var child in container.ChildContainers)
            {
                if (child is null || string.IsNullOrWhiteSpace(child.SsccBarcode))
                    continue;

                if (!seen.Add(child.SsccBarcode.Trim()))
                    return false;
            }
        }

        return true;
    }
}