using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Commands;

public class UpdatePackingOrderItemCommandValidator : AbstractValidator<UpdatePackingOrderItemCommand>
{
    public UpdatePackingOrderItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingOrderItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid PackingOrderItem Id is required.");
            RuleFor(x => x.Dto.PackingOrderId).GreaterThan(0).WithMessage("Valid PackingOrderId is required.");
            RuleFor(x => x.Dto.ProductionBatchId).GreaterThan(0).WithMessage("Valid ProductionBatchId is required.");
            RuleFor(x => x.Dto.ItemId).GreaterThan(0).WithMessage("Valid ItemId is required.");
            RuleFor(x => x.Dto.PackingTypeId).GreaterThan(0).WithMessage("Valid PackingTypeId is required.");
            RuleFor(x => x.Dto.RequiredQuantity).GreaterThanOrEqualTo(0).WithMessage("RequiredQuantity cannot be negative.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.QualityReleaseId).GreaterThan(0).WithMessage("Valid QualityReleaseId is required.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
