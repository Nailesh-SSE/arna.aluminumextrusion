using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;

public class UpdateDieTrialCommandValidator : AbstractValidator<UpdateDieTrialCommand>
{
    public UpdateDieTrialCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Die Trial ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.TrialNo)
            .NotEmpty().WithMessage("Trial Number is required.")
            .MaximumLength(50).WithMessage("Trial Number cannot exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9\-_/]+$").WithMessage("Trial Number contains invalid characters.");

        RuleFor(x => x.Dto.DiePreparationId)
            .GreaterThan(0).WithMessage("Die Preparation record is required.");

        RuleFor(x => x.Dto.TechnicalFeasibilityReviewId)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Invalid Technical Feasibility Review.");

        RuleFor(x => x.Dto.PerformedByUserId)
            .GreaterThan(0).WithMessage("Conducting Engineer/Operator is required.");

        RuleFor(x => x.Dto.ResultStatusId)
            .GreaterThan(0).WithMessage("Result Status is required.");

        RuleFor(x => x.Dto.Remarks)
            .NotEmpty().When(x => x.Dto.IsDieBroken).WithMessage("Breakdown remark is compulsory when 'Die Broke During Trial' is checked.")
            .MaximumLength(2000).WithMessage("Remarks cannot exceed 2000 characters.");
    }
}
