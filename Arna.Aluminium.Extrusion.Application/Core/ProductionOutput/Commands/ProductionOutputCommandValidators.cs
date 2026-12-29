using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Commands;

public class CreateProductionOutputCommandValidator : AbstractValidator<CreateProductionOutputCommand>
{
    public CreateProductionOutputCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.Quantity).GreaterThan(0);
        RuleFor(x => x.Dto.UomId).GreaterThan(0);
        RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.StatusId).GreaterThan(0);
    }
}

public class UpdateProductionOutputCommandValidator : AbstractValidator<UpdateProductionOutputCommand>
{
    public UpdateProductionOutputCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.Quantity).GreaterThan(0);
        RuleFor(x => x.Dto.UomId).GreaterThan(0);
        RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.StatusId).GreaterThan(0);
    }
}
