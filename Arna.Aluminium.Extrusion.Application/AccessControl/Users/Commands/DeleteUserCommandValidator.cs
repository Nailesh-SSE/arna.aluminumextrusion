using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid User Id is required.");
    }
}
