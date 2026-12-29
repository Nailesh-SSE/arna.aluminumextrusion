using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Bundle.Commands;

public class UpdateBundleCommandValidator : AbstractValidator<UpdateBundleCommand>
{
    public UpdateBundleCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("Bundle payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid Bundle Id is required.");
            RuleFor(x => x.Dto.BundleNo).NotEmpty().WithMessage("BundleNo is required.");
            RuleFor(x => x.Dto.PackingOrderId).GreaterThan(0).WithMessage("Valid PackingOrderId is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.ItemId).GreaterThan(0).WithMessage("Valid ItemId is required.");
            RuleFor(x => x.Dto.PackingTypeId).GreaterThan(0).WithMessage("Valid PackingTypeId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.NetWeight).GreaterThanOrEqualTo(0).WithMessage("NetWeight cannot be negative.");
            RuleFor(x => x.Dto.GrossWeight).GreaterThanOrEqualTo(0).WithMessage("GrossWeight cannot be negative.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.PackingOrderItemId).GreaterThan(0).WithMessage("Valid PackingOrderItemId is required.");
        });
    }
}
