using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;

public class DeleteProductionBatchRawMaterialCommandValidator : AbstractValidator<DeleteProductionBatchRawMaterialCommand>
{
    public DeleteProductionBatchRawMaterialCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Valid ProductionBatchRawMaterial Id is required.");
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
    }
}