using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;

public class UpdateQualityPlanCheckpointParameterCommandValidator : AbstractValidator<UpdateQualityPlanCheckpointParameterCommand>
{
    public UpdateQualityPlanCheckpointParameterCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityPlanCheckpointParameter payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid QualityPlanCheckpointParameter Id is required.");
            RuleFor(x => x.Dto.QualityPlanCheckpointId).GreaterThan(0).WithMessage("Valid QualityPlanCheckpointId is required.");
            RuleFor(x => x.Dto.QualityParameterId).GreaterThan(0).WithMessage("Valid QualityParameterId is required.");
        });
    }
}
