using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;

public class DeleteMachineProcessMappingCommandValidator : AbstractValidator<DeleteMachineProcessMappingCommand>
{
    public DeleteMachineProcessMappingCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
