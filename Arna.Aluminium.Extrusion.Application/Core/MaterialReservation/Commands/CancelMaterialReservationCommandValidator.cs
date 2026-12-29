using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;

public class CancelMaterialReservationCommandValidator : AbstractValidator<CancelMaterialReservationCommand>
{
    public CancelMaterialReservationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
