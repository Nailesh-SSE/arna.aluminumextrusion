using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Commands;

public class CreateStretchingLogCommandValidator : AbstractValidator<CreateStretchingLogCommand>
{
    public CreateStretchingLogCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ExtrusionRunId).GreaterThan(0).WithMessage("Extrusion Run is required.");
        RuleFor(x => x.Dto.MachineId).GreaterThan(0).WithMessage("Machine is required.");
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Production Operation is required.");
        RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0).WithMessage("Operator is required.");
        RuleFor(x => x.Dto.InputLengthMm).GreaterThanOrEqualTo(0).When(x => x.Dto.InputLengthMm.HasValue);
        RuleFor(x => x.Dto.OutputLengthMm).GreaterThanOrEqualTo(0).When(x => x.Dto.OutputLengthMm.HasValue);
        RuleFor(x => x.Dto.StretchPercent).GreaterThanOrEqualTo(0).When(x => x.Dto.StretchPercent.HasValue);
        RuleFor(x => x.Dto.InputWeight).GreaterThanOrEqualTo(0).When(x => x.Dto.InputWeight.HasValue);
        RuleFor(x => x.Dto.OutputWeight).GreaterThanOrEqualTo(0).When(x => x.Dto.OutputWeight.HasValue);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
    }
}

public class UpdateStretchingLogCommandValidator : AbstractValidator<UpdateStretchingLogCommand>
{
    public UpdateStretchingLogCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ExtrusionRunId).GreaterThan(0);
        RuleFor(x => x.Dto.MachineId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
    }
}
