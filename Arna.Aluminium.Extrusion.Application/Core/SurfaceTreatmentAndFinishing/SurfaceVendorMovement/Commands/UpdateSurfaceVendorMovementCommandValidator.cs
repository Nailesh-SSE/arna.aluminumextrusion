using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Commands;

public class UpdateSurfaceVendorMovementCommandValidator : AbstractValidator<UpdateSurfaceVendorMovementCommand>
{
    public UpdateSurfaceVendorMovementCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("SurfaceVendorMovement payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid SurfaceVendorMovement Id is required.");
            RuleFor(x => x.Dto.SurfaceTreatmentItemId).GreaterThan(0).WithMessage("Valid SurfaceTreatmentItemId is required.");
            RuleFor(x => x.Dto.MovementType).NotEmpty().WithMessage("MovementType is required.");
            RuleFor(x => x.Dto.DocumentNo).NotEmpty().WithMessage("DocumentNo is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.PerformedByUserId).GreaterThan(0).WithMessage("Valid PerformedByUserId is required.");
        });
    }
}
