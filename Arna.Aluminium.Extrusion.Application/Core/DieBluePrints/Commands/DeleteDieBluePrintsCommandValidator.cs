using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;

public class DeleteDieBluePrintsCommandValidator : AbstractValidator<DeleteDieBluePrintsCommand>
{
    public DeleteDieBluePrintsCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Die Blueprint ID is required.");
    }
}
