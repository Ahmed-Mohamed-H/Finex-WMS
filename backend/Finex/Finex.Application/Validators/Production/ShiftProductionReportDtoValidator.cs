using Finex.Application.DTOs.Production;
using FluentValidation;

namespace Finex.Application.Validators.Production;

public sealed class ShiftProductionReportDtoValidator : AbstractValidator<ShiftProductionReportDto>
{
    private const int MaxProducedLinesPerReport = 1000;

    public ShiftProductionReportDtoValidator()
    {
        RuleFor(x => x.PlantCode)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.LineCode)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.ShiftCode)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.ShiftSupervisorCode)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.ProductionDate)
            .NotEqual(default(DateOnly));

        RuleFor(x => x.ShiftStartedAt)
            .NotEqual(default(DateTimeOffset));

        RuleFor(x => x.ShiftEndedAt)
            .NotEqual(default(DateTimeOffset))
            .GreaterThan(x => x.ShiftStartedAt)
            .WithMessage("Shift end time must be after shift start time.");

        RuleFor(x => x.ProducedLines)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(x => x.Count is > 0 and <= MaxProducedLinesPerReport)
            .WithMessage($"ProducedLines must contain between 1 and {MaxProducedLinesPerReport} items.");

        RuleForEach(x => x.ProducedLines)
            .NotNull()
            .WithMessage("Produced line entries cannot be null.");

        RuleForEach(x => x.ProducedLines)
            .Where(line => line is not null)
            .SetValidator(new ProducedLineDtoValidator());
    }
}