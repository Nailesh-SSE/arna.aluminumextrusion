using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;

public class UpdateSurfaceTreatmentProcessLogCommandValidator : AbstractValidator<UpdateSurfaceTreatmentProcessLogCommand>
{
    public UpdateSurfaceTreatmentProcessLogCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("SurfaceTreatmentProcessLog payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid SurfaceTreatmentProcessLog Id is required.");
            RuleFor(x => x.Dto.SurfaceTreatmentOrderId).GreaterThan(0).WithMessage("Valid SurfaceTreatmentOrderId is required.");
            RuleFor(x => x.Dto.TreatmentMasterId).GreaterThan(0).WithMessage("Valid TreatmentMasterId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.SurfaceTreatmentItemId).GreaterThan(0).WithMessage("Valid SurfaceTreatmentItemId is required.");
        });
    }
}
