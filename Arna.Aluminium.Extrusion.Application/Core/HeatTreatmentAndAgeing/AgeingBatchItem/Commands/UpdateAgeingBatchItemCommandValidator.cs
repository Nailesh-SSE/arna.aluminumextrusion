using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;

public class UpdateAgeingBatchItemCommandValidator : AbstractValidator<UpdateAgeingBatchItemCommand>
{
    public UpdateAgeingBatchItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("AgeingBatchItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid AgeingBatchItem Id is required.");
            RuleFor(x => x.Dto.AgeingBatchId).GreaterThan(0).WithMessage("Valid AgeingBatchId is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
            RuleFor(x => x.Dto.ChargeQuantity).GreaterThanOrEqualTo(0).WithMessage("ChargeQuantity cannot be negative.");
            RuleFor(x => x.Dto.ChargeWeight).GreaterThanOrEqualTo(0).WithMessage("ChargeWeight cannot be negative.");
            RuleFor(x => x.Dto.AgeingPlanItemId).GreaterThan(0).WithMessage("Valid AgeingPlanItemId is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
