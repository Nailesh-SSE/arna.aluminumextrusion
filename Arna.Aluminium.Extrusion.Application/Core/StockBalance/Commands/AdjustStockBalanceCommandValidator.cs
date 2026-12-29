using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;

public class AdjustStockBalanceCommandValidator : AbstractValidator<AdjustStockBalanceCommand>
{
    public AdjustStockBalanceCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Stock record Id is required.");

        RuleFor(x => x.Dto.AdjustedQuantity)
            .GreaterThanOrEqualTo(0m).WithMessage("Adjusted quantity cannot be negative.");

        RuleFor(x => x.Dto.AdjustedWeightKg)
            .GreaterThanOrEqualTo(0m).When(x => x.Dto.AdjustedWeightKg.HasValue)
            .WithMessage("Adjusted weight cannot be negative.");

        RuleFor(x => x.Dto.Reason)
            .NotEmpty().WithMessage("Adjustment reason is required.")
            .MaximumLength(250).WithMessage("Reason cannot exceed 250 characters.");

        RuleFor(x => x.Dto.UpdatedBy)
            .GreaterThan(0).WithMessage("User Id is required.");
    }
}

