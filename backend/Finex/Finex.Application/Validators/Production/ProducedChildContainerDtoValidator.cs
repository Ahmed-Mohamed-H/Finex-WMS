using Finex.Application.DTOs.Production;
using Finex.Domain.Enums.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Production
{
    public sealed class ProducedChildContainerDtoValidator : AbstractValidator<ProducedChildContainerDto>
    {
        public ProducedChildContainerDtoValidator()
        {
            RuleFor(x => x.SsccBarcode)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.UnitType)
                .Equal(PackagingType.Carton)
                .WithMessage("Child containers inside a pallet must be of type Carton.");

            RuleFor(x => x.UnitsQuantity)
                .GreaterThan(0);
        }
    }
}
