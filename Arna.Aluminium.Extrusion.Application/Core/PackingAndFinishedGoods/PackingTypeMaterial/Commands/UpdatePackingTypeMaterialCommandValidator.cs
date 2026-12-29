using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingTypeMaterial.Commands;

public class UpdatePackingTypeMaterialCommandValidator : AbstractValidator<UpdatePackingTypeMaterialCommand>
{
    public UpdatePackingTypeMaterialCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingTypeMaterial payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid PackingTypeMaterial Id is required.");
            RuleFor(x => x.Dto.PackingTypeId).GreaterThan(0).WithMessage("Valid PackingTypeId is required.");
            RuleFor(x => x.Dto.PackingMaterialId).GreaterThan(0).WithMessage("Valid PackingMaterialId is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
        });
    }
}
