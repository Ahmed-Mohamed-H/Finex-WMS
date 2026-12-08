using Finex.Application.DTOs.Warehouses;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Validators.Warehouses
{
    public sealed class BulkGenerateBinsDtoValidator : AbstractValidator<BulkGenerateBinsDto>
    {
        public BulkGenerateBinsDtoValidator()
        {
            RuleFor(x => x.StartLevel)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.EndLevel)
                .GreaterThanOrEqualTo(x => x.StartLevel)
                .WithMessage("EndLevel must be greater than or equal to StartLevel.");

            RuleFor(x => x.BinsPerLevel)
                .InclusiveBetween(1, 50)
                .WithMessage("BinsPerLevel must be between 1 and 50.");

            RuleFor(x => x)
                .Must(x => (x.EndLevel - x.StartLevel + 1) * x.BinsPerLevel <= 500)
                .WithMessage("Cannot generate more than 500 bins in a single batch.");

            RuleFor(x => x.BinRole)
                .Must(x => (int)x > 0 && Enum.IsDefined(x))
                .WithMessage("Invalid bin role.");

            RuleFor(x => x.LengthCm).GreaterThan(0);
            RuleFor(x => x.WidthCm).GreaterThan(0);
            RuleFor(x => x.HeightCm).GreaterThan(0);
            RuleFor(x => x.MaxWeightGrams).GreaterThan(0);
        }
    }
}
