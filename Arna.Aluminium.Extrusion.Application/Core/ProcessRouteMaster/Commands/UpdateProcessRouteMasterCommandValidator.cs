using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;

public class UpdateProcessRouteMasterCommandValidator : AbstractValidator<UpdateProcessRouteMasterCommand>
{
    public UpdateProcessRouteMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Route ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.RouteCode)
            .NotEmpty().WithMessage("Route Code is required.")
            .MaximumLength(50).WithMessage("Route Code cannot exceed 50 characters.");

        RuleFor(x => x.Dto.RouteName)
            .NotEmpty().WithMessage("Route Name is required.")
            .MaximumLength(150).WithMessage("Route Name cannot exceed 150 characters.");

        RuleFor(x => x.Dto.VersionNo)
            .GreaterThan(0).WithMessage("Version number must be greater than 0.");

        RuleFor(x => x.Dto.EffectiveTo)
            .GreaterThanOrEqualTo(x => x.Dto.EffectiveFrom)
            .When(x => x.Dto.EffectiveTo.HasValue)
            .WithMessage("Effective To date must be on or after Effective From date.");

        RuleForEach(x => x.Dto.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.SequenceNo)
                .GreaterThan(0).WithMessage("Step sequence number must be greater than 0.");
            step.RuleFor(s => s.ProcessId)
                .GreaterThan(0).WithMessage("Step manufacturing process is required.");
        });

        RuleFor(x => x.Dto.Steps)
            .NotNull().WithMessage("At least one manufacturing operation step is required for the route.")
            .Must(steps => steps != null && steps.Count > 0)
            .WithMessage("At least one manufacturing operation step is required for the route.")
            .Must(steps => steps == null || steps.Select(s => s.SequenceNo).Distinct().Count() == steps.Count)
            .WithMessage("A route cannot contain duplicate sequence numbers.");
    }
}
