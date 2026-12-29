using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;

public class UpdateUsersInRoleCommandValidator : AbstractValidator<UpdateUsersInRoleCommand>
{
    public UpdateUsersInRoleCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid mapping Id is required.");

        RuleFor(x => x.Dto.UserId)
            .GreaterThan(0).WithMessage("Valid User is required.");

        RuleFor(x => x.Dto.RoleId)
            .GreaterThan(0).WithMessage("Valid Role is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Valid Branch is required.");
    }
}
