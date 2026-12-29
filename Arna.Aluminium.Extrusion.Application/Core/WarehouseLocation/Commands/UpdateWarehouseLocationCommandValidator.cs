using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;

public class UpdateWarehouseLocationCommandValidator : AbstractValidator<UpdateWarehouseLocationCommand>
{
    public UpdateWarehouseLocationCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Location ID is required.");

        RuleFor(x => x.Dto.WarehouseId)
            .GreaterThan(0).WithMessage("Warehouse is required.");

        RuleFor(x => x.Dto.LocationCode)
            .NotEmpty().WithMessage("Location Code is required.")
            .MaximumLength(30).WithMessage("Location Code cannot exceed 30 characters.");

        RuleFor(x => x.Dto.LocationName)
            .MaximumLength(100).WithMessage("Location Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.LocationType)
            .MaximumLength(30).WithMessage("Location Type cannot exceed 30 characters.");
    }
}
