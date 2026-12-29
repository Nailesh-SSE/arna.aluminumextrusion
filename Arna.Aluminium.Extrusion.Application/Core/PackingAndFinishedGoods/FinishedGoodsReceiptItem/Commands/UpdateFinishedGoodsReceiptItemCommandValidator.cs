using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;

public class UpdateFinishedGoodsReceiptItemCommandValidator : AbstractValidator<UpdateFinishedGoodsReceiptItemCommand>
{
    public UpdateFinishedGoodsReceiptItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("FinishedGoodsReceiptItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid FinishedGoodsReceiptItem Id is required.");
            RuleFor(x => x.Dto.FinishedGoodsReceiptId).GreaterThan(0).WithMessage("Valid FinishedGoodsReceiptId is required.");
            RuleFor(x => x.Dto.BundleId).GreaterThan(0).WithMessage("Valid BundleId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.QualityReleaseId).GreaterThan(0).WithMessage("Valid QualityReleaseId is required.");
        });
    }
}
