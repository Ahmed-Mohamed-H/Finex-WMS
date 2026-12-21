using System.Buffers.Binary;
using Finex.Application.DTOs.Warehouses;
using FluentValidation;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class UpdateWarehouseDtoValidator : AbstractValidator<UpdateWarehouseDto>
    {
        public UpdateWarehouseDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().MaximumLength(150);

            RuleFor(x => x.Governorate)
                .NotEmpty().MaximumLength(100);

            RuleFor(x => x.City)
                .NotEmpty().MaximumLength(100);

            RuleFor(x => x.Address)
                .NotEmpty().MaximumLength(300);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m);

            RuleFor(x => x.Status)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid warehouse status.");

            RuleFor(x => x)
                .Must(x => x.OperatingEndTime != x.OperatingStartTime)
                .WithMessage("Operating end time must differ from operating start time.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion concurrency token is required.")
                .Must(IsValidRowVersionToken)
                .WithMessage("RowVersion must be a valid non-zero 8-byte Base64 concurrency token.");
        }

        private static bool IsValidRowVersionToken(string? rv)
        {
            if (string.IsNullOrWhiteSpace(rv))
                return false;

            Span<byte> buffer = stackalloc byte[16];
            return Convert.TryFromBase64String(rv.Trim(), buffer, out var bytesWritten)
                   && bytesWritten == 8
                   && BinaryPrimitives.ReadUInt64BigEndian(buffer[..8]) != 0;
        }
    }
}