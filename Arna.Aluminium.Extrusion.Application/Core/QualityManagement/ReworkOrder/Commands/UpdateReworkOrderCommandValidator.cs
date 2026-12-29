using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Commands;

public class UpdateReworkOrderCommandValidator : AbstractValidator<UpdateReworkOrderCommand>
{
    public UpdateReworkOrderCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("ReworkOrder payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid ReworkOrder Id is required.");
            RuleFor(x => x.Dto.ReworkNo).NotEmpty().WithMessage("ReworkNo is required.");
            RuleFor(x => x.Dto.NonConformanceId).GreaterThan(0).WithMessage("Valid NonConformanceId is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.ReworkProcessId).GreaterThan(0).WithMessage("Valid ReworkProcessId is required.");
            RuleFor(x => x.Dto.PlannedQuantity).GreaterThanOrEqualTo(0).WithMessage("PlannedQuantity cannot be negative.");
            RuleFor(x => x.Dto.PlannedByUserId).GreaterThan(0).WithMessage("Valid PlannedByUserId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.PlannedWeight).GreaterThanOrEqualTo(0).WithMessage("PlannedWeight cannot be negative.");
        });
    }
}
