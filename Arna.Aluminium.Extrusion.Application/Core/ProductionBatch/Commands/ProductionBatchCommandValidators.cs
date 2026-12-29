using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;

public class CreateProductionBatchCommandValidator : AbstractValidator<CreateProductionBatchCommand>
{
    public CreateProductionBatchCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOrderItemId).GreaterThan(0).WithMessage("Production Order Item is required.");
        RuleFor(x => x.Dto.BatchNo).NotEmpty().MaximumLength(50).WithMessage("Batch No is required (max 50 chars).");
        RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.UomId).GreaterThan(0);
        RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.StatusId).GreaterThan(0);
        RuleFor(x => x.Dto.ItemId).GreaterThan(0);
        RuleFor(x => x.Dto.RequiredLengthMm).GreaterThan(0).When(x => x.Dto.RequiredLengthMm.HasValue);
    }
}

public class UpdateProductionBatchCommandValidator : AbstractValidator<UpdateProductionBatchCommand>
{
    public UpdateProductionBatchCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOrderItemId).GreaterThan(0);
        RuleFor(x => x.Dto.BatchNo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.UomId).GreaterThan(0);
        RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.StatusId).GreaterThan(0);
        RuleFor(x => x.Dto.ItemId).GreaterThan(0);
    }
}
