using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class UpdateUserPasswordCommandValidator : AbstractValidator<UpdateUserPasswordCommand>
{
    public UpdateUserPasswordCommandValidator()
    {
        RuleFor(x => x.Dto.UserId)
            .GreaterThan(0).WithMessage("User Id is required.");

        RuleFor(x => x.Dto.OldPassword)
            .NotEmpty().WithMessage("Current password is required.");

        RuleFor(x => x.Dto.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(6).WithMessage("New password must be at least 6 characters.");
    }
}
