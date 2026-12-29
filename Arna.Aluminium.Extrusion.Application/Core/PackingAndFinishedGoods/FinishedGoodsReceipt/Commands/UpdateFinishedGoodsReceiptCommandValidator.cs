using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;

public class UpdateFinishedGoodsReceiptCommandValidator : AbstractValidator<UpdateFinishedGoodsReceiptCommand>
{
    public UpdateFinishedGoodsReceiptCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("FinishedGoodsReceipt payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid FinishedGoodsReceipt Id is required.");
            RuleFor(x => x.Dto.ReceiptNo).NotEmpty().WithMessage("ReceiptNo is required.");
            RuleFor(x => x.Dto.ProductionOrderId).GreaterThan(0).WithMessage("Valid ProductionOrderId is required.");
            RuleFor(x => x.Dto.WarehouseLocationId).GreaterThan(0).WithMessage("Valid WarehouseLocationId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.WarehouseId).GreaterThan(0).WithMessage("Valid WarehouseId is required.");
        });
    }
}
