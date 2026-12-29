using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;

public class DeleteReasonCodeCommandValidator : AbstractValidator<DeleteReasonCodeCommand>
{
    public DeleteReasonCodeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
