using Finex.Application.DTOs.Production;
using Finex.Domain.Enums.Products;
using FluentValidation;

namespace Finex.Application.Validators.Production;

public sealed class ProducedContainerDtoValidator : AbstractValidator<ProducedContainerDto>
{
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
            .NotNull()
            .Must(c => c.Count <= 200)
            .WithMessage("A single pallet cannot contain more than 200 child cartons.");

        RuleFor(x => x.ChildContainers)
            .Empty()
            .When(x => x.UnitType != PackagingType.Pallet)
            .WithMessage("Only Pallet containers can have child containers.");

        RuleFor(x => x)
            .Must(x => x.ChildContainers.Count == 0 || x.ChildContainers.Sum(c => c.UnitsQuantity) == x.UnitsQuantity)
            .WithMessage("The sum of child cartons' UnitsQuantity must equal the parent pallet's UnitsQuantity.");

        RuleForEach(x => x.ChildContainers)
            .SetValidator(new ProducedChildContainerDtoValidator());
    }
}