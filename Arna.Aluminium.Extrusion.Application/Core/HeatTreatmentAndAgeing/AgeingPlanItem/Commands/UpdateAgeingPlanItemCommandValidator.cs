using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Commands;

public class UpdateAgeingPlanItemCommandValidator : AbstractValidator<UpdateAgeingPlanItemCommand>
{
    public UpdateAgeingPlanItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("AgeingPlanItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid AgeingPlanItem Id is required.");
            RuleFor(x => x.Dto.AgeingPlanId).GreaterThan(0).WithMessage("Valid AgeingPlanId is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
            RuleFor(x => x.Dto.PlannedQuantity).GreaterThanOrEqualTo(0).WithMessage("PlannedQuantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.PlannedWeight).GreaterThanOrEqualTo(0).WithMessage("PlannedWeight cannot be negative.");
        });
    }
}
