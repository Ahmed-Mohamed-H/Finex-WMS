using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseAisleDtoValidator : AbstractValidator<CreateWarehouseAisleDto>
    {
        public CreateWarehouseAisleDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(5)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Aisle code must be alphanumeric.");

            RuleFor(x => x.EntranceDistanceFromDockMeters)
                .GreaterThanOrEqualTo(0m);

            RuleFor(x => x.AisleWidthCm)
                .GreaterThan(0);
        }
    }
}
