using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Commands;

public class UpdateWarehouseCommandValidator : AbstractValidator<UpdateWarehouseCommand>
{
    public UpdateWarehouseCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Warehouse ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.WarehouseCode)
            .NotEmpty().WithMessage("Warehouse Code is required.")
            .MaximumLength(30).WithMessage("Warehouse Code cannot exceed 30 characters.");

        RuleFor(x => x.Dto.WarehouseName)
            .NotEmpty().WithMessage("Warehouse Name is required.")
            .MaximumLength(100).WithMessage("Warehouse Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.WarehouseType)
            .NotEmpty().WithMessage("Warehouse Type is required.")
            .MaximumLength(30).WithMessage("Warehouse Type cannot exceed 30 characters.");

        RuleFor(x => x.Dto.Locations)
            .NotEmpty().WithMessage("A warehouse must have at least one location/address.")
            .Must(l => l != null && l.Any()).WithMessage("A warehouse must have at least one location/address.");

        RuleForEach(x => x.Dto.Locations).ChildRules(loc =>
        {
            loc.RuleFor(l => l.LocationCode)
                .NotEmpty().WithMessage("Location code is required.")
                .MaximumLength(30).WithMessage("Location code cannot exceed 30 characters.");
        });
    }
}
