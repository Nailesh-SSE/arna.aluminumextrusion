using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Commands;

public class UpdateCastingRejectionCommandValidator : AbstractValidator<UpdateCastingRejectionCommand>
{
    public UpdateCastingRejectionCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("CastingRejection payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid CastingRejection Id is required.");
            RuleFor(x => x.Dto.CastingBatchId).GreaterThan(0).WithMessage("Valid CastingBatchId is required.");
            RuleFor(x => x.Dto.ReasonCodeId).GreaterThan(0).WithMessage("Valid ReasonCodeId is required.");
            RuleFor(x => x.Dto.RejectionWeight).GreaterThanOrEqualTo(0).WithMessage("RejectionWeight cannot be negative.");
        });
    }
}
