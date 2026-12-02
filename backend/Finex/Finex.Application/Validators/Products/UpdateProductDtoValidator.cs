using System.Buffers.Binary;
using Finex.Application.DTOs.Products;
using FluentValidation;

namespace Finex.Application.Validators.Products;

public sealed class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductDtoValidator()
    {
        ProductValidationRules.ApplyCommonRules(
            this,
            x => x.Sku,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.UnitBarcode,
            x => x.CartonBarcode,
            x => x.Name,
            x => x.Description,
            x => x.Description,
            x => x.CategoryId,
            x => x.PhysicalProperties,
            x => x.TechnicalSpecs,
            x => x.TechnicalSpecs,
            x => x.TrackingMode,
            x => x.TrackingMode,
            x => x.ShelfLifeDays,
            x => x.ShelfLifeDays,
            x => x.MaxStackLayers,
            x => x.MaxStackLayers,
            x => x.MinStockLevel,
            x => x.MinStockLevel);

        RuleFor(x => x.RowVersion)
            .NotEmpty().WithMessage("RowVersion is required for optimistic concurrency.")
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