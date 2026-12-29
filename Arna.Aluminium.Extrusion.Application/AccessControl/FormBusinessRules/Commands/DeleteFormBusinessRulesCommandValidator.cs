using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;

public class DeleteFormBusinessRulesCommandValidator : AbstractValidator<DeleteFormBusinessRulesCommand>
{
    public DeleteFormBusinessRulesCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Rule Id is required.");
    }
}
