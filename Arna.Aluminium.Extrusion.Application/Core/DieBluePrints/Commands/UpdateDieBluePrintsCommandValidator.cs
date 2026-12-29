using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;

public class UpdateDieBluePrintsCommandValidator : AbstractValidator<UpdateDieBluePrintsCommand>
{
    public UpdateDieBluePrintsCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Die Blueprint ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.DevelopmentNo)
            .NotEmpty().WithMessage("Development Number is required.")
            .MaximumLength(50).WithMessage("Development Number cannot exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9\-_/]+$").WithMessage("Development Number contains invalid characters.");

        RuleFor(x => x.Dto.TechnicalFeasibilityReviewId)
            .GreaterThan(0).WithMessage("Technical Feasibility Review is required.");

        RuleFor(x => x.Dto.ProfileId)
            .GreaterThan(0).WithMessage("Target Profile is required.");

        RuleFor(x => x.Dto.DevelopmentType)
            .NotEmpty().WithMessage("Development Type is required.")
            .Must(x => x == "NEW_CUSTOM" || x == "REPLACEMENT" || x == "MODIFICATION")
            .WithMessage("Development Type must be NEW_CUSTOM, REPLACEMENT, or MODIFICATION.");

        RuleFor(x => x.Dto.RequestedByUserId)
            .GreaterThan(0).WithMessage("Requesting Engineer is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.DieId)
            .GreaterThan(0).When(x => x.Dto.DieId.HasValue)
            .WithMessage("Die ID must be valid when specified.");

        RuleFor(x => x.Dto.Remarks)
            .MaximumLength(2000).WithMessage("Remarks cannot exceed 2000 characters.");
    }
}
