using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;

public class UpdatePackingSpecificationCommandValidator : AbstractValidator<UpdatePackingSpecificationCommand>
{
    public UpdatePackingSpecificationCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingSpecification payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid PackingSpecification Id is required.");
            RuleFor(x => x.Dto.PackingSpecificationCode).NotEmpty().WithMessage("PackingSpecificationCode is required.");
            RuleFor(x => x.Dto.PackingSpecificationName).NotEmpty().WithMessage("PackingSpecificationName is required.");
            RuleFor(x => x.Dto.PackingTypeId).GreaterThan(0).WithMessage("Valid PackingTypeId is required.");
            RuleFor(x => x.Dto.PackingBasis).NotEmpty().WithMessage("PackingBasis is required.");
            RuleFor(x => x.Dto.BundleQuantity).GreaterThanOrEqualTo(0).WithMessage("BundleQuantity cannot be negative.");
            RuleFor(x => x.Dto.BundleQuantityUomId).GreaterThan(0).WithMessage("Valid BundleQuantityUomId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
        });
    }
}
