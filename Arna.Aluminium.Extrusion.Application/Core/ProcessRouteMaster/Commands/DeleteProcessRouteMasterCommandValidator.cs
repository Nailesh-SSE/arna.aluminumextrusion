using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;

public class DeleteProcessRouteMasterCommandValidator : AbstractValidator<DeleteProcessRouteMasterCommand>
{
    public DeleteProcessRouteMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
