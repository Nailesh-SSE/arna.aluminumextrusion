using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;

public class UpdatePackingMaterialUsageCommandValidator : AbstractValidator<UpdatePackingMaterialUsageCommand>
{
    public UpdatePackingMaterialUsageCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingMaterialUsage payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid PackingMaterialUsage Id is required.");
            RuleFor(x => x.Dto.BundleId).GreaterThan(0).WithMessage("Valid BundleId is required.");
            RuleFor(x => x.Dto.PackingMaterialId).GreaterThan(0).WithMessage("Valid PackingMaterialId is required.");
            RuleFor(x => x.Dto.StockBalanceId).GreaterThan(0).WithMessage("Valid StockBalanceId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
