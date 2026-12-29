using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;

public class DeleteGoodsReceiptCommandValidator : AbstractValidator<DeleteGoodsReceiptCommand>
{
    public DeleteGoodsReceiptCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
