using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Commands;

public class UpdateMeltingObservationCommandValidator : AbstractValidator<UpdateMeltingObservationCommand>
{
    public UpdateMeltingObservationCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("MeltingObservation payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid MeltingObservation Id is required.");
            RuleFor(x => x.Dto.MeltingBatchId).GreaterThan(0).WithMessage("Valid MeltingBatchId is required.");
            RuleFor(x => x.Dto.ObservationCode).NotEmpty().WithMessage("ObservationCode is required.");
            RuleFor(x => x.Dto.ObservedByUserId).GreaterThan(0).WithMessage("Valid ObservedByUserId is required.");
        });
    }
}
