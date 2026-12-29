using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Commands;

public class UpdateSurfaceTreatmentItemCommandValidator : AbstractValidator<UpdateSurfaceTreatmentItemCommand>
{
    public UpdateSurfaceTreatmentItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("SurfaceTreatmentItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid SurfaceTreatmentItem Id is required.");
            RuleFor(x => x.Dto.SurfaceTreatmentOrderId).GreaterThan(0).WithMessage("Valid SurfaceTreatmentOrderId is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.InputQuantity).GreaterThanOrEqualTo(0).WithMessage("InputQuantity cannot be negative.");
            RuleFor(x => x.Dto.InputWeight).GreaterThanOrEqualTo(0).WithMessage("InputWeight cannot be negative.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
