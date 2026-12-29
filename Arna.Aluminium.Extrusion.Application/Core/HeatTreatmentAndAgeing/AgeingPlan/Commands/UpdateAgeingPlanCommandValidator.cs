using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Commands;

public class UpdateAgeingPlanCommandValidator : AbstractValidator<UpdateAgeingPlanCommand>
{
    public UpdateAgeingPlanCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("AgeingPlan payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid AgeingPlan Id is required.");
            RuleFor(x => x.Dto.PlanNo).NotEmpty().WithMessage("PlanNo is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.AgeingType).NotEmpty().WithMessage("AgeingType is required.");
        });
    }
}
