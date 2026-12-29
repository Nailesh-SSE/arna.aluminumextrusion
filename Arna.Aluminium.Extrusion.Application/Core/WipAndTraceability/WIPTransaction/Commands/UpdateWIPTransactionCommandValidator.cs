using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;

public class UpdateWIPTransactionCommandValidator : AbstractValidator<UpdateWIPTransactionCommand>
{
    public UpdateWIPTransactionCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("WIPTransaction payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid WIPTransaction Id is required.");
            RuleFor(x => x.Dto.WIPBatchId).GreaterThan(0).WithMessage("Valid WIPBatchId is required.");
            RuleFor(x => x.Dto.TransactionType).NotEmpty().WithMessage("TransactionType is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.PerformedByUserId).GreaterThan(0).WithMessage("Valid PerformedByUserId is required.");
            RuleFor(x => x.Dto.TransactionNo).NotEmpty().WithMessage("TransactionNo is required.");
            RuleFor(x => x.Dto.Direction).NotEmpty().WithMessage("Direction is required.");
        });
    }
}
