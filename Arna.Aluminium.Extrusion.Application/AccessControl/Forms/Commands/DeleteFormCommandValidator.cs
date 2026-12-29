using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;

public class DeleteFormCommandValidator : AbstractValidator<DeleteFormCommand>
{
    public DeleteFormCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Form Id is required.");
    }
}
