using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Commands;

public class DeleteAgeingPlanItemCommandValidator : AbstractValidator<DeleteAgeingPlanItemCommand>
{
    public DeleteAgeingPlanItemCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Valid AgeingPlanItem Id is required.");
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
    }
}