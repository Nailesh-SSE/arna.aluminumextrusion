using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Commands;

public class CreatePackingVerificationCommandValidator : AbstractValidator<CreatePackingVerificationCommand>
{
    public CreatePackingVerificationCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("PackingVerification payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.BundleId).GreaterThan(0).WithMessage("Valid BundleId is required.");
            RuleFor(x => x.Dto.VerifiedByUserId).GreaterThan(0).WithMessage("Valid VerifiedByUserId is required.");
            RuleFor(x => x.Dto.ResultStatus).NotEmpty().WithMessage("ResultStatus is required.");
        });
    }
}
