using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;

public class UpdateMachineProcessMappingCommandValidator : AbstractValidator<UpdateMachineProcessMappingCommand>
{
    public UpdateMachineProcessMappingCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Mapping ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.MachineId)
            .GreaterThan(0).WithMessage("Machine is required.");

        RuleFor(x => x.Dto.ProcessId)
            .GreaterThan(0).WithMessage("Process is required.");
    }
}
