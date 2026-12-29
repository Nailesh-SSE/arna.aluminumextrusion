using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;

public class DeleteDieTrialCommandValidator : AbstractValidator<DeleteDieTrialCommand>
{
    public DeleteDieTrialCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Die Trial ID is required.");
    }
}
