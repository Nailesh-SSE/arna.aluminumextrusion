using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;

public class DeleteUsersInRoleCommandValidator : AbstractValidator<DeleteUsersInRoleCommand>
{
    public DeleteUsersInRoleCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid mapping Id is required.");
    }
}
