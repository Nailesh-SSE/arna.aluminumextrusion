using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;

public class CreateAgeingBatchRecordCommandValidator : AbstractValidator<CreateAgeingBatchRecordCommand>
{
    public CreateAgeingBatchRecordCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("AgeingBatch payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Code).NotEmpty().WithMessage("Code is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.AgeingPlanId).GreaterThan(0).WithMessage("Valid AgeingPlanId is required.");
        });
    }
}
