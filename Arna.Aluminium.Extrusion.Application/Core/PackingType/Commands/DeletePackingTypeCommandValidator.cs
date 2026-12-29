using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;

public class DeletePackingTypeCommandValidator : AbstractValidator<DeletePackingTypeCommand>
{
    public DeletePackingTypeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
