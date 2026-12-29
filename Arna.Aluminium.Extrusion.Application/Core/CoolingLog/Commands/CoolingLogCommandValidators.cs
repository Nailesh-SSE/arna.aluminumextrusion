using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;

public class CreateCoolingLogCommandValidator : AbstractValidator<CreateCoolingLogCommand>
{
    public CreateCoolingLogCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Production Operation is required.");
        RuleFor(x => x.Dto.ExtrusionRunId).GreaterThan(0).WithMessage("Extrusion Run is required.");
        RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0).WithMessage("Operator is required.");
        RuleFor(x => x.Dto.CoolingMethod).MaximumLength(50);
        RuleFor(x => x.Dto.CoolingMedium).MaximumLength(50);
        RuleFor(x => x.Dto.Remarks).MaximumLength(1000);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        RuleFor(x => x.Dto.TargetCoolingExitTemperature).GreaterThanOrEqualTo(0).When(x => x.Dto.TargetCoolingExitTemperature.HasValue);
        RuleFor(x => x.Dto.TargetCoolingRate).GreaterThanOrEqualTo(0).When(x => x.Dto.TargetCoolingRate.HasValue);
        RuleFor(x => x.Dto.ActualCoolingRate).GreaterThanOrEqualTo(0).When(x => x.Dto.ActualCoolingRate.HasValue);
        RuleFor(x => x.Dto.FlowRate).GreaterThanOrEqualTo(0).When(x => x.Dto.FlowRate.HasValue);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
    }
}

public class UpdateCoolingLogCommandValidator : AbstractValidator<UpdateCoolingLogCommand>
{
    public UpdateCoolingLogCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Cooling Log ID is required.");
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.ExtrusionRunId).GreaterThan(0);
        RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0);
        RuleFor(x => x.Dto.Remarks).MaximumLength(1000);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
    }
}
