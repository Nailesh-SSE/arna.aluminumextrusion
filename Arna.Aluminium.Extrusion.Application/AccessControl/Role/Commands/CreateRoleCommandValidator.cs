using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Dto.RoleName)
            .NotEmpty().WithMessage("Role Name is required.")
            .MaximumLength(100).WithMessage("Role Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.RoleLevel)
            .GreaterThan(0).WithMessage("Role Level must be greater than 0.");
    }
}
