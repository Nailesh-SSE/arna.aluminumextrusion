using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Commands;

public class UpdateQualityReleaseCommandValidator : AbstractValidator<UpdateQualityReleaseCommand>
{
    public UpdateQualityReleaseCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityRelease payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid QualityRelease Id is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.ReleaseNo).NotEmpty().WithMessage("ReleaseNo is required.");
            RuleFor(x => x.Dto.ReleasedByUserId).GreaterThan(0).WithMessage("Valid ReleasedByUserId is required.");
            RuleFor(x => x.Dto.ReleasedQuantity).GreaterThanOrEqualTo(0).WithMessage("ReleasedQuantity cannot be negative.");
            RuleFor(x => x.Dto.ReleasedWeight).GreaterThanOrEqualTo(0).WithMessage("ReleasedWeight cannot be negative.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.QualityCheckId).GreaterThan(0).WithMessage("Valid QualityCheckId is required.");
            RuleFor(x => x.Dto.WIPBatchId).GreaterThan(0).WithMessage("Valid WIPBatchId is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
