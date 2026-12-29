using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Commands;

public class CreateExtrusionRunCommandValidator : AbstractValidator<CreateExtrusionRunCommand>
{
    public CreateExtrusionRunCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.RunNo).NotEmpty().MaximumLength(40).WithMessage("Run No is required (max 40 chars).");
        RuleFor(x => x.Dto.PressMachineId).GreaterThan(0).WithMessage("Press Machine is required.");
        RuleFor(x => x.Dto.DieId).GreaterThan(0).WithMessage("Extrusion Die is required.");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Production Operation is required.");
        RuleForEach(x => x.Dto.Items).ChildRules(it =>
        {
            it.RuleFor(i => i.StartTime).NotNull().When(i => i.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
            it.RuleFor(i => i.EndTime).GreaterThanOrEqualTo(i => i.StartTime!.Value).When(i => i.StartTime.HasValue && i.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        });
        RuleFor(x => x.Dto.PressBilletDiameter).GreaterThan(0).When(x => x.Dto.PressBilletDiameter.HasValue);
        RuleFor(x => x.Dto.BilletLengthMm).GreaterThan(0).When(x => x.Dto.BilletLengthMm.HasValue);
        RuleFor(x => x.Dto.PressExitTemperature).GreaterThanOrEqualTo(0).When(x => x.Dto.PressExitTemperature.HasValue);
        RuleForEach(x => x.Dto.Items).ChildRules(it =>
        {
            it.RuleFor(i => i.BilletHeatingChargeItemId).GreaterThan(0);
            it.RuleFor(i => i.SequenceNo).GreaterThan(0);
            it.RuleFor(i => i.InputWeight).GreaterThanOrEqualTo(0).When(i => i.InputWeight.HasValue);
            it.RuleFor(i => i.OutputWeight).GreaterThanOrEqualTo(0).When(i => i.OutputWeight.HasValue);
            it.RuleFor(i => i.ButtScrapWeight).GreaterThanOrEqualTo(0).When(i => i.ButtScrapWeight.HasValue);
            it.RuleFor(i => i.Remarks).MaximumLength(1000);
            it.RuleFor(i => i.StartTime).NotNull().When(i => i.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
            it.RuleFor(i => i.EndTime).GreaterThanOrEqualTo(i => i.StartTime!.Value).When(i => i.StartTime.HasValue && i.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        });
        RuleForEach(x => x.Dto.Parameters).ChildRules(p =>
        {
            p.RuleFor(pr => pr.ParameterCode).NotEmpty().MaximumLength(50);
            p.RuleFor(pr => pr.UomId).GreaterThan(0);
        });
    }
}

public class UpdateExtrusionRunCommandValidator : AbstractValidator<UpdateExtrusionRunCommand>
{
    public UpdateExtrusionRunCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Extrusion Run ID is required.");
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.RunNo).NotEmpty().MaximumLength(40).WithMessage("Run No is required (max 40 chars).");
        RuleFor(x => x.Dto.PressMachineId).GreaterThan(0).WithMessage("Press Machine is required.");
        RuleFor(x => x.Dto.DieId).GreaterThan(0).WithMessage("Extrusion Die is required.");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Production Operation is required.");
        RuleForEach(x => x.Dto.Items).ChildRules(it =>
        {
            it.RuleFor(i => i.StartTime).NotNull().When(i => i.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
            it.RuleFor(i => i.EndTime).GreaterThanOrEqualTo(i => i.StartTime!.Value).When(i => i.StartTime.HasValue && i.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        });
    }
}
