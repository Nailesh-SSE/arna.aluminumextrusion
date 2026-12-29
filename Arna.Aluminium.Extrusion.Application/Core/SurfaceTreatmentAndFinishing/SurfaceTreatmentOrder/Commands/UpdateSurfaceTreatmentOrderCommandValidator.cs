using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;

public class UpdateSurfaceTreatmentOrderCommandValidator : AbstractValidator<UpdateSurfaceTreatmentOrderCommand>
{
    public UpdateSurfaceTreatmentOrderCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("SurfaceTreatmentOrder payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid SurfaceTreatmentOrder Id is required.");
            RuleFor(x => x.Dto.OrderNo).NotEmpty().WithMessage("OrderNo is required.");
            RuleFor(x => x.Dto.FinishMasterId).GreaterThan(0).WithMessage("Valid FinishMasterId is required.");
            RuleFor(x => x.Dto.TreatmentMasterId).GreaterThan(0).WithMessage("Valid TreatmentMasterId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Valid ProductionOperationId is required.");
        });
    }
}
