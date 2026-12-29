using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;

public class UpdateWIPTransferReceiptCommandValidator : AbstractValidator<UpdateWIPTransferReceiptCommand>
{
    public UpdateWIPTransferReceiptCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("WIPTransferReceipt payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid WIPTransferReceipt Id is required.");
            RuleFor(x => x.Dto.ReceiptNo).NotEmpty().WithMessage("ReceiptNo is required.");
            RuleFor(x => x.Dto.WIPTransferId).GreaterThan(0).WithMessage("Valid WIPTransferId is required.");
            RuleFor(x => x.Dto.DestinationWIPBatchId).GreaterThan(0).WithMessage("Valid DestinationWIPBatchId is required.");
            RuleFor(x => x.Dto.ReceivedQuantity).GreaterThanOrEqualTo(0).WithMessage("ReceivedQuantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.ReceivedWeight).GreaterThanOrEqualTo(0).WithMessage("ReceivedWeight cannot be negative.");
            RuleFor(x => x.Dto.ReceivedByUserId).GreaterThan(0).WithMessage("Valid ReceivedByUserId is required.");
        });
    }
}
