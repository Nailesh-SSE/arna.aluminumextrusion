using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;

public class CreateJobCardCommandValidator : AbstractValidator<CreateJobCardCommand>
{
    public CreateJobCardCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ProductionOrderId).GreaterThan(0).WithMessage("Production Order is required.");
        RuleFor(x => x.Dto.JobCardNo).NotEmpty().MaximumLength(40).WithMessage("Job Card No is required (max 40 chars).");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
        RuleForEach(x => x.Dto.Operations).ChildRules(op =>
        {
            op.RuleFor(o => o.ProductionOperationId).GreaterThan(0).WithMessage("Production Operation is required.");
            op.RuleFor(o => o.StatusId).GreaterThan(0).WithMessage("Operation Status is required.");
        });
    }
}

public class UpdateJobCardCommandValidator : AbstractValidator<UpdateJobCardCommand>
{
    public UpdateJobCardCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Job Card ID is required.");
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ProductionOrderId).GreaterThan(0).WithMessage("Production Order is required.");
        RuleFor(x => x.Dto.JobCardNo).NotEmpty().MaximumLength(40).WithMessage("Job Card No is required (max 40 chars).");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
    }
}
