using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;

public class DeleteDiePreparationCommandValidator : AbstractValidator<DeleteDiePreparationCommand>
{
    public DeleteDiePreparationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Die Preparation ID is required.");
    }
}
