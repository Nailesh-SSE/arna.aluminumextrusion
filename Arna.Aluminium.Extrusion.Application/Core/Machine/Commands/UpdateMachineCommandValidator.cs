using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;

public class UpdateMachineCommandValidator : AbstractValidator<UpdateMachineCommand>
{
    public UpdateMachineCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Machine ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.MachineTypeId)
            .GreaterThan(0).WithMessage("Machine Type is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.MachineCode)
            .NotEmpty().WithMessage("Machine Code is required.")
            .MaximumLength(50).WithMessage("Machine Code cannot exceed 50 characters.");

        RuleFor(x => x.Dto.MachineName)
            .NotEmpty().WithMessage("Machine Name is required.")
            .MaximumLength(100).WithMessage("Machine Name cannot exceed 100 characters.");
    }
}
