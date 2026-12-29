using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Commands;

public class SaveFormPermissionCommandValidator : AbstractValidator<SaveFormPermissionCommand>
{
    public SaveFormPermissionCommandValidator()
    {
        RuleFor(x => x.Dto.RoleId)
            .GreaterThan(0).WithMessage("Role Id is required.");

        RuleFor(x => x.Dto.FormRules)
            .NotNull().WithMessage("Form rules cannot be null.")
            .Must(fr => fr.Count > 0).WithMessage("At least one permission must be specified.");
    }
}
