using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;

public class DeleteMachineTypeCommandValidator : AbstractValidator<DeleteMachineTypeCommand>
{
    public DeleteMachineTypeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
