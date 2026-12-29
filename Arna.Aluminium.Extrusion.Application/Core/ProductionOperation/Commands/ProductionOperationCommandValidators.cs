using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public class CreateProductionOperationCommandValidator : AbstractValidator<CreateProductionOperationCommand>
{
    public CreateProductionOperationCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ProductionOrderItemId).GreaterThan(0).WithMessage("Production Order Item is required.");
        RuleFor(x => x.Dto.ProcessRouteStepId).GreaterThan(0).WithMessage("Process Route Step is required.");
        RuleFor(x => x.Dto.SequenceNo).GreaterThan(0).WithMessage("Sequence No must be greater than 0.");
        RuleFor(x => x.Dto.ProcessId).GreaterThan(0).WithMessage("Process is required.");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
        RuleForEach(x => x.Dto.Operators).ChildRules(op =>
        {
            op.RuleFor(o => o.UserId).GreaterThan(0).WithMessage("Operator User is required.");
            op.RuleFor(o => o.RoleType).NotEmpty().MaximumLength(30);
        });
    }
}

public class UpdateProductionOperationCommandValidator : AbstractValidator<UpdateProductionOperationCommand>
{
    public UpdateProductionOperationCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Operation ID is required.");
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ProductionOrderItemId).GreaterThan(0).WithMessage("Production Order Item is required.");
        RuleFor(x => x.Dto.ProcessRouteStepId).GreaterThan(0).WithMessage("Process Route Step is required.");
        RuleFor(x => x.Dto.SequenceNo).GreaterThan(0).WithMessage("Sequence No must be greater than 0.");
        RuleFor(x => x.Dto.ProcessId).GreaterThan(0).WithMessage("Process is required.");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
    }
}
