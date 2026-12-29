using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;

public class DeleteMachineCommandValidator : AbstractValidator<DeleteMachineCommand>
{
    public DeleteMachineCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
