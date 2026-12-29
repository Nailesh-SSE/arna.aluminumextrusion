using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;

public class AutoAllocateMaterialReservationCommandValidator : AbstractValidator<AutoAllocateMaterialReservationCommand>
{
    public AutoAllocateMaterialReservationCommandValidator()
    {
        RuleFor(x => x.MaterialRequestItemId)
            .GreaterThan(0).WithMessage("Valid Material Request line item is required.");
    }
}
