using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;

public class CreateMaterialReservationCommandValidator : AbstractValidator<CreateMaterialReservationCommand>
{
    public CreateMaterialReservationCommandValidator()
    {
        RuleFor(x => x.Dto.MaterialRequestItemId)
            .GreaterThan(0).WithMessage("Valid Material Request line item is required.");

        RuleFor(x => x.Dto.WarehouseId)
            .GreaterThan(0).WithMessage("Warehouse selection is required.");

        RuleFor(x => x.Dto.ReservedQuantity)
            .GreaterThan(0).WithMessage("Reserved quantity must be greater than zero.");
    }
}
