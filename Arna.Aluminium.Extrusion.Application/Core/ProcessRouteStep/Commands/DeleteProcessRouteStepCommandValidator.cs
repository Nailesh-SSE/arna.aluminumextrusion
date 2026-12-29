using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;

public class DeleteProcessRouteStepCommandValidator : AbstractValidator<DeleteProcessRouteStepCommand>
{
    public DeleteProcessRouteStepCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
