using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public class DeleteUomCommandValidator : AbstractValidator<DeleteUomCommand>
{
    public DeleteUomCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
