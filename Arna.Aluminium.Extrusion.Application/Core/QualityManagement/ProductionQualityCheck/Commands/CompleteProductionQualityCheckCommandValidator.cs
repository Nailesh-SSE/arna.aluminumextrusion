using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;

public class CompleteProductionQualityCheckCommandValidator : AbstractValidator<CompleteProductionQualityCheckCommand>
{
    private static readonly string[] AllowedResults = ["PASS", "FAIL", "HOLD", "CONDITIONAL"];

    public CompleteProductionQualityCheckCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("Completion payload is required.");
        RuleFor(x => x.Dto.QualityCheckId).GreaterThan(0).WithMessage("Valid QualityCheckId is required.");
        RuleFor(x => x.Dto.OverallResult)
            .NotEmpty().WithMessage("OverallResult is required.")
            .Must(r => AllowedResults.Contains((r ?? string.Empty).Trim().ToUpperInvariant()))
            .WithMessage("OverallResult must be PASS, FAIL, HOLD, or CONDITIONAL.");
    }
}
