using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;

public class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
{
    public DeleteRoleCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Role Id is required.");
    }
}
