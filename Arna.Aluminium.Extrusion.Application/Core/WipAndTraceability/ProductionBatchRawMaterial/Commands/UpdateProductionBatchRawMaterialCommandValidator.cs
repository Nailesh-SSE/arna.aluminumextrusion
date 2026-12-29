using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;

public class UpdateProductionBatchRawMaterialCommandValidator : AbstractValidator<UpdateProductionBatchRawMaterialCommand>
{
    public UpdateProductionBatchRawMaterialCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("ProductionBatchRawMaterial payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid ProductionBatchRawMaterial Id is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.RawMaterialLotId).GreaterThan(0).WithMessage("Valid RawMaterialLotId is required.");
            RuleFor(x => x.Dto.MaterialIssueItemId).GreaterThan(0).WithMessage("Valid MaterialIssueItemId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.ExtrusionRunItemId).GreaterThan(0).WithMessage("Valid ExtrusionRunItemId is required.");
        });
    }
}
