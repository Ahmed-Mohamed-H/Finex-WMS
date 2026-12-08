using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseRackDtoValidator : AbstractValidator<CreateWarehouseRackDto>
    {
        public CreateWarehouseRackDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(5)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Rack code must be alphanumeric.");

            RuleFor(x => x.Side)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid rack side.");

            RuleFor(x => x.TotalDistanceFromDockMeters)
                .GreaterThanOrEqualTo(0m);

            RuleFor(x => x.MaxLoadWeightGrams)
                .GreaterThan(0);
        }
    }
}
