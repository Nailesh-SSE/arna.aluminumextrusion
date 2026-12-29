using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleItem.Commands;

public class UpdateBundleItemCommandValidator : AbstractValidator<UpdateBundleItemCommand>
{
    public UpdateBundleItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("BundleItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid BundleItem Id is required.");
            RuleFor(x => x.Dto.BundleId).GreaterThan(0).WithMessage("Valid BundleId is required.");
            RuleFor(x => x.Dto.SourceWIPBatchId).GreaterThan(0).WithMessage("Valid SourceWIPBatchId is required.");
        });
    }
}
