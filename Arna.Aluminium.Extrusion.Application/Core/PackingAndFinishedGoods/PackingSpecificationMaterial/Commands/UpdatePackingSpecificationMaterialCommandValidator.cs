using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;

public class UpdatePackingSpecificationMaterialCommandValidator : AbstractValidator<UpdatePackingSpecificationMaterialCommand>
{
    public UpdatePackingSpecificationMaterialCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingSpecificationMaterial payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid PackingSpecificationMaterial Id is required.");
            RuleFor(x => x.Dto.PackingSpecificationId).GreaterThan(0).WithMessage("Valid PackingSpecificationId is required.");
            RuleFor(x => x.Dto.PackingMaterialId).GreaterThan(0).WithMessage("Valid PackingMaterialId is required.");
            RuleFor(x => x.Dto.QuantityPerBundle).GreaterThanOrEqualTo(0).WithMessage("QuantityPerBundle cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
