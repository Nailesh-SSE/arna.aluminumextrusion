using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;

public class DeleteDieMasterCommandValidator : AbstractValidator<DeleteDieMasterCommand>
{
    public DeleteDieMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
