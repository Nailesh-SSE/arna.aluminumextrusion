using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;

public class UpdateMachineTypeCommandValidator : AbstractValidator<UpdateMachineTypeCommand>
{
    public UpdateMachineTypeCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Machine Type ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.MachineTypeCode)
            .NotEmpty().WithMessage("Machine Type Code is required.")
            .MaximumLength(30).WithMessage("Machine Type Code cannot exceed 30 characters.");

        RuleFor(x => x.Dto.MachineTypeName)
            .NotEmpty().WithMessage("Machine Type Name is required.")
            .MaximumLength(100).WithMessage("Machine Type Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
    }
}
