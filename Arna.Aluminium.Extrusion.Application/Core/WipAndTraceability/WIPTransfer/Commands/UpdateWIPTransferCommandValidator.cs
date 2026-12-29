using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Commands;

public class UpdateWIPTransferCommandValidator : AbstractValidator<UpdateWIPTransferCommand>
{
    public UpdateWIPTransferCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("WIPTransfer payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid WIPTransfer Id is required.");
            RuleFor(x => x.Dto.TransferNo).NotEmpty().WithMessage("TransferNo is required.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
            RuleFor(x => x.Dto.FromProductionOperationId).GreaterThan(0).WithMessage("Valid FromProductionOperationId is required.");
            RuleFor(x => x.Dto.ToProductionOperationId).GreaterThan(0).WithMessage("Valid ToProductionOperationId is required.");
            RuleFor(x => x.Dto.TransferQuantity).GreaterThanOrEqualTo(0).WithMessage("TransferQuantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.TransferWeight).GreaterThanOrEqualTo(0).WithMessage("TransferWeight cannot be negative.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
        });
    }
}
