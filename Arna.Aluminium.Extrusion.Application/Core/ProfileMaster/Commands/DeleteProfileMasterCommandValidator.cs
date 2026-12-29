using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;

public class DeleteProfileMasterCommandValidator : AbstractValidator<DeleteProfileMasterCommand>
{
    public DeleteProfileMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
