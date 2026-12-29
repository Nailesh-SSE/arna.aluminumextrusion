using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;

public class UpdateFinishedGoodsTransactionCommandValidator : AbstractValidator<UpdateFinishedGoodsTransactionCommand>
{
    public UpdateFinishedGoodsTransactionCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("FinishedGoodsTransaction payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid FinishedGoodsTransaction Id is required.");
            RuleFor(x => x.Dto.BundleId).GreaterThan(0).WithMessage("Valid BundleId is required.");
            RuleFor(x => x.Dto.TransactionType).NotEmpty().WithMessage("TransactionType is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.PerformedByUserId).GreaterThan(0).WithMessage("Valid PerformedByUserId is required.");
            RuleFor(x => x.Dto.WarehouseId).GreaterThan(0).WithMessage("Valid WarehouseId is required.");
        });
    }
}
