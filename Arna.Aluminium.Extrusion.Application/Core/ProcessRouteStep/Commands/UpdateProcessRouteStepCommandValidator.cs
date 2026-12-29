using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;

public class UpdateProcessRouteStepCommandValidator : AbstractValidator<UpdateProcessRouteStepCommand>
{
    public UpdateProcessRouteStepCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Step ID is required.");

        RuleFor(x => x.Dto.ProcessRouteMasterId)
            .GreaterThan(0).WithMessage("Route Master is required.");

        RuleFor(x => x.Dto.SequenceNo)
            .GreaterThan(0).WithMessage("Sequence number must be greater than 0.");

        RuleFor(x => x.Dto.ProcessId)
            .GreaterThan(0).WithMessage("Process is required.");
    }
}
