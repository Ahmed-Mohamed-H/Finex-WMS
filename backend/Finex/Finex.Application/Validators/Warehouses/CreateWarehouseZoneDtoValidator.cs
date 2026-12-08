using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseZoneDtoValidator : AbstractValidator<CreateWarehouseZoneDto>
    {
        public CreateWarehouseZoneDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(5)
                .Matches("^[A-Za-z0-9]+$").WithMessage("Zone code must be alphanumeric.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(120);

            RuleFor(x => x.ZoneType)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid storage zone type.");

            RuleFor(x => x.VelocityClass)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid velocity class.");
        }
    }
}
