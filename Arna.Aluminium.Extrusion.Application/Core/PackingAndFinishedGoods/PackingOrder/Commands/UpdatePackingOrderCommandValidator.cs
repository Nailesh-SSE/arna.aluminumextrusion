using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Commands;

public class UpdatePackingOrderCommandValidator : AbstractValidator<UpdatePackingOrderCommand>
{
    public UpdatePackingOrderCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingOrder payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid PackingOrder Id is required.");
            RuleFor(x => x.Dto.PackingOrderNo).NotEmpty().WithMessage("PackingOrderNo is required.");
            RuleFor(x => x.Dto.ProductionOrderId).GreaterThan(0).WithMessage("Valid ProductionOrderId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
        });
    }
}
