using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;

public class UpdateWIPBatchCommandValidator : AbstractValidator<UpdateWIPBatchCommand>
{
    public UpdateWIPBatchCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("WIPBatch payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid WIPBatch Id is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.ProcessId).GreaterThan(0).WithMessage("Valid ProcessId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.WIPBatchNo).NotEmpty().WithMessage("WIPBatchNo is required.");
            RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Valid ProductionOperationId is required.");
        });
    }
}
