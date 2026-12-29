using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Role Id is required.");

        RuleFor(x => x.Dto.RoleName)
            .NotEmpty().WithMessage("Role Name is required.")
            .MaximumLength(100).WithMessage("Role Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.RoleLevel)
            .GreaterThan(0).WithMessage("Role Level must be greater than 0.");
    }
}
