using Finex.Application.DTOs.Warehouses;
using Finex.Domain.Enums.Warehouses;
using FluentValidation;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class CreateWarehouseDtoValidator : AbstractValidator<CreateWarehouseDto>
    {
        public CreateWarehouseDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Warehouse code is required.")
                .MaximumLength(15).WithMessage("Warehouse code cannot exceed 15 characters.")
                .Matches("^[A-Za-z0-9-]+$").WithMessage("Warehouse code can only contain letters, numbers, and hyphens.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Warehouse name is required.")
                .MaximumLength(150).WithMessage("Warehouse name cannot exceed 150 characters.");

            RuleFor(x => x.WarehouseType)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid warehouse type.");

            RuleFor(x => x.PlantCode)
                .NotEmpty().WithMessage("PlantCode is required for a PlantBuffer warehouse.")
                .MaximumLength(30).WithMessage("PlantCode cannot exceed 30 characters.")
                .Matches("^[A-Za-z0-9_-]+$").WithMessage("PlantCode can only contain letters, numbers, hyphens, and underscores.")
                .When(x => x.WarehouseType == WarehouseType.PlantBuffer);

            RuleFor(x => x.PlantCode)
                .Empty().WithMessage("PlantCode must be empty for a DistributionCenter warehouse.")
                .When(x => x.WarehouseType == WarehouseType.DistributionCenter);

            RuleFor(x => x.Governorate)
                .NotEmpty().WithMessage("Governorate is required.")
                .MaximumLength(100);

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(100);

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(300);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m).WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m).WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x)
                .Must(x => x.OperatingEndTime != x.OperatingStartTime)
                .WithMessage("Operating end time must differ from operating start time.");
        }
    }
}