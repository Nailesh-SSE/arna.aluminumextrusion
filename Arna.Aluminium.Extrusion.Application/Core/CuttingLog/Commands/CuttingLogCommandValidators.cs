using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Commands;

public class CreateCuttingLogCommandValidator : AbstractValidator<CreateCuttingLogCommand>
{
    public CreateCuttingLogCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.MachineId).GreaterThan(0);
        RuleFor(x => x.Dto.RequiredLengthMm).GreaterThan(0).When(x => x.Dto.RequiredLengthMm.HasValue);
        RuleFor(x => x.Dto.Remarks).MaximumLength(1000);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        RuleForEach(x => x.Dto.Items).ChildRules(it =>
        {
            it.RuleFor(i => i.ProductionBatchId).GreaterThan(0);
            it.RuleFor(i => i.NoOfPieces).GreaterThan(0);
            it.RuleFor(i => i.InputWeight).GreaterThanOrEqualTo(0).When(i => i.InputWeight.HasValue);
            it.RuleFor(i => i.OutputLengthMm).GreaterThan(0).When(i => i.OutputLengthMm.HasValue);
            it.RuleFor(i => i.OutputWeight).GreaterThanOrEqualTo(0).When(i => i.OutputWeight.HasValue);
            it.RuleFor(i => i.Remarks).MaximumLength(500);
        });
    }
}

public class UpdateCuttingLogCommandValidator : AbstractValidator<UpdateCuttingLogCommand>
{
    public UpdateCuttingLogCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.MachineId).GreaterThan(0);
        RuleFor(x => x.Dto.RequiredLengthMm).GreaterThan(0).When(x => x.Dto.RequiredLengthMm.HasValue);
        RuleFor(x => x.Dto.Remarks).MaximumLength(1000);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
    }
}
