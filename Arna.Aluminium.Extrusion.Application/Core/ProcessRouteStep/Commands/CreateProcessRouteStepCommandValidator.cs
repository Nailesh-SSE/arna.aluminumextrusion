using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;

public class CreateProcessRouteStepCommandValidator : AbstractValidator<CreateProcessRouteStepCommand>
{
    public CreateProcessRouteStepCommandValidator()
    {
        RuleFor(x => x.Dto.ProcessRouteMasterId)
            .GreaterThan(0).WithMessage("Route Master is required.");

        RuleFor(x => x.Dto.SequenceNo)
            .GreaterThan(0).WithMessage("Sequence number must be greater than 0.");

        RuleFor(x => x.Dto.ProcessId)
            .GreaterThan(0).WithMessage("Process is required.");
    }
}
