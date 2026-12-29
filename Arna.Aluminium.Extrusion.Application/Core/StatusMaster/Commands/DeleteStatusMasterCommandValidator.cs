using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;

public class DeleteStatusMasterCommandValidator : AbstractValidator<DeleteStatusMasterCommand>
{
    public DeleteStatusMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
