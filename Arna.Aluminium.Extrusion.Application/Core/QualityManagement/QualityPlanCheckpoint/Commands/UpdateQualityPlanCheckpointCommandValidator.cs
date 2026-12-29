using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Commands;

public class UpdateQualityPlanCheckpointCommandValidator : AbstractValidator<UpdateQualityPlanCheckpointCommand>
{
    public UpdateQualityPlanCheckpointCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityPlanCheckpoint payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid QualityPlanCheckpoint Id is required.");
            RuleFor(x => x.Dto.QualityPlanId).GreaterThan(0).WithMessage("Valid QualityPlanId is required.");
            RuleFor(x => x.Dto.ProcessId).GreaterThan(0).WithMessage("Valid ProcessId is required.");
            RuleFor(x => x.Dto.CheckpointCode).NotEmpty().WithMessage("CheckpointCode is required.");
            RuleFor(x => x.Dto.CheckpointName).NotEmpty().WithMessage("CheckpointName is required.");
            RuleFor(x => x.Dto.InspectionType).NotEmpty().WithMessage("InspectionType is required.");
        });
    }
}
