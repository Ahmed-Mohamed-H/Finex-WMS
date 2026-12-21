using Finex.Application.DTOs.Production;
using Finex.Domain.Enums.Products;
using FluentValidation;

namespace Finex.Application.Validators.Production;

public sealed class ProducedContainerDtoValidator : AbstractValidator<ProducedContainerDto>
{
    internal const int MaxChildContainersPerPallet = 200;

    public ProducedContainerDtoValidator()
    {
        RuleFor(x => x.SsccBarcode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.UnitType)
            .Must(t => t is PackagingType.Pallet or PackagingType.Carton)
            .WithMessage("Root container UnitType must be either Pallet or Carton.");

        RuleFor(x => x.UnitsQuantity)
            .GreaterThan(0);

        RuleFor(x => x.ChildContainers)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(c => c.Count <= MaxChildContainersPerPallet)
            .WithMessage($"A single pallet cannot contain more than {MaxChildContainersPerPallet} child cartons.");

        RuleFor(x => x.ChildContainers)
            .Empty()
            .When(x => x.UnitType != PackagingType.Pallet && x.ChildContainers is not null)
            .WithMessage("Only Pallet containers can have child containers.");

        RuleFor(x => x)
            .Must(x => x.ChildContainers.Sum(c => (long)c.UnitsQuantity) == x.UnitsQuantity)
            .When(x => x.ChildContainers is { Count: > 0 and <= MaxChildContainersPerPallet }
                       && x.ChildContainers.All(c => c is not null))
            .WithMessage("The sum of child cartons' UnitsQuantity must equal the parent pallet's UnitsQuantity.");

        RuleForEach(x => x.ChildContainers)
            .NotNull()
            .WithMessage("Child container entries cannot be null.");

        RuleForEach(x => x.ChildContainers)
            .Where(c => c is not null)
            .SetValidator(new ProducedChildContainerDtoValidator());
    }
}