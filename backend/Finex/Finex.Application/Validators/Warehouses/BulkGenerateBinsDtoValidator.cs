using Finex.Application.DTOs.Warehouses;
using FluentValidation;

namespace Finex.Application.Validators.Warehouses;

public sealed class BulkGenerateBinsDtoValidator : AbstractValidator<BulkGenerateBinsDto>
{
    private const int MaxRackLevel = 50;
    private const int MaxBinsPerLevel = 50; // Note: WarehouseService currently allows 100 — align in step 4
    private const int MaxBinsPerBatch = 500;
    private const int MaxBinDimensionCm = 10_000;
    private const long MaxBinWeightGrams = 100_000_000L;

    public BulkGenerateBinsDtoValidator()
    {
        RuleFor(x => x.StartLevel)
            .InclusiveBetween(1, MaxRackLevel)
            .WithMessage($"StartLevel must be between 1 and {MaxRackLevel}.");

        RuleFor(x => x.EndLevel)
            .GreaterThanOrEqualTo(x => x.StartLevel)
            .WithMessage("EndLevel must be greater than or equal to StartLevel.")
            .LessThanOrEqualTo(MaxRackLevel)
            .WithMessage($"EndLevel cannot exceed {MaxRackLevel}.");

        RuleFor(x => x.BinsPerLevel)
            .InclusiveBetween(1, MaxBinsPerLevel)
            .WithMessage($"BinsPerLevel must be between 1 and {MaxBinsPerLevel}.");

        RuleFor(x => x)
            .Must(x => ((long)x.EndLevel - x.StartLevel + 1L) * x.BinsPerLevel <= MaxBinsPerBatch)
            .When(x => x.StartLevel is >= 1 and <= MaxRackLevel
                       && x.EndLevel >= x.StartLevel
                       && x.EndLevel <= MaxRackLevel
                       && x.BinsPerLevel is >= 1 and <= MaxBinsPerLevel)
            .WithMessage($"Cannot generate more than {MaxBinsPerBatch} bins in a single batch.");

        RuleFor(x => x.BinRole)
            .Must(x => (int)x > 0 && Enum.IsDefined(x))
            .WithMessage("Invalid bin role.");

        RuleFor(x => x.LengthCm)
            .InclusiveBetween(1, MaxBinDimensionCm)
            .WithMessage($"LengthCm must be between 1 and {MaxBinDimensionCm}.");

        RuleFor(x => x.WidthCm)
            .InclusiveBetween(1, MaxBinDimensionCm)
            .WithMessage($"WidthCm must be between 1 and {MaxBinDimensionCm}.");

        RuleFor(x => x.HeightCm)
            .InclusiveBetween(1, MaxBinDimensionCm)
            .WithMessage($"HeightCm must be between 1 and {MaxBinDimensionCm}.");

        RuleFor(x => x.MaxWeightGrams)
            .InclusiveBetween(1L, MaxBinWeightGrams)
            .WithMessage($"MaxWeightGrams must be between 1 and {MaxBinWeightGrams:N0}.");
    }
}