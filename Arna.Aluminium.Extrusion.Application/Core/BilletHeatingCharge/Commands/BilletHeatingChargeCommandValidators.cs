using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Commands;

public class CreateBilletHeatingChargeCommandValidator : AbstractValidator<CreateBilletHeatingChargeCommand>
{
    public CreateBilletHeatingChargeCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ChargeNo).NotEmpty().MaximumLength(40).WithMessage("Charge No is required (max 40 chars).");
        RuleFor(x => x.Dto.ProductionOrderId).GreaterThan(0).WithMessage("Production Order is required.");
        RuleFor(x => x.Dto.MaterialIssueId).GreaterThan(0).WithMessage("Material Issue is required.");
        RuleFor(x => x.Dto.FurnaceMachineId).GreaterThan(0).WithMessage("Furnace Machine is required.");
        RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0).WithMessage("Operator is required.");
        RuleFor(x => x.Dto.ChargeWeight).GreaterThan(0).WithMessage("Charge Weight must be greater than 0.");
        RuleFor(x => x.Dto.ChargeWeightUomId).GreaterThan(0).WithMessage("Charge Weight UOM is required.");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        RuleFor(x => x.Dto.TargetSoakTimeMinutes).GreaterThanOrEqualTo(0).When(x => x.Dto.TargetSoakTimeMinutes.HasValue);
        RuleFor(x => x.Dto.ActualSoakTimeMinutes).GreaterThanOrEqualTo(0).When(x => x.Dto.ActualSoakTimeMinutes.HasValue);
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        RuleFor(x => x.Dto.Remarks).MaximumLength(2000);
        RuleForEach(x => x.Dto.Items).ChildRules(it =>
        {
            it.RuleFor(i => i.MaterialIssueItemId).GreaterThan(0);
            it.RuleFor(i => i.RawMaterialLotId).GreaterThan(0);
            it.RuleFor(i => i.AllocatedQuantity).GreaterThan(0);
            it.RuleFor(i => i.HeatedQuantity).GreaterThan(0);
            it.RuleFor(i => i.NoOfBillets).GreaterThan(0);
            it.RuleFor(i => i.BilletDiameter).GreaterThanOrEqualTo(0).When(i => i.BilletDiameter.HasValue);
            it.RuleFor(i => i.BilletLength).GreaterThanOrEqualTo(0).When(i => i.BilletLength.HasValue);
            it.RuleFor(i => i.Remarks).MaximumLength(1000);
        });
    }
}

public class UpdateBilletHeatingChargeCommandValidator : AbstractValidator<UpdateBilletHeatingChargeCommand>
{
    public UpdateBilletHeatingChargeCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Charge ID is required.");
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.Dto.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.Dto.ChargeNo).NotEmpty().MaximumLength(40).WithMessage("Charge No is required (max 40 chars).");
        RuleFor(x => x.Dto.ProductionOrderId).GreaterThan(0).WithMessage("Production Order is required.");
        RuleFor(x => x.Dto.MaterialIssueId).GreaterThan(0).WithMessage("Material Issue is required.");
        RuleFor(x => x.Dto.FurnaceMachineId).GreaterThan(0).WithMessage("Furnace Machine is required.");
        RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0).WithMessage("Operator is required.");
        RuleFor(x => x.Dto.ChargeWeight).GreaterThan(0).WithMessage("Charge Weight must be greater than 0.");
        RuleFor(x => x.Dto.ChargeWeightUomId).GreaterThan(0).WithMessage("Charge Weight UOM is required.");
        RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Status is required.");
        RuleFor(x => x.Dto.StartTime).NotNull().When(x => x.Dto.EndTime.HasValue).WithMessage("Start Time is required when End Time is specified.");
        RuleFor(x => x.Dto.EndTime).GreaterThanOrEqualTo(x => x.Dto.StartTime!.Value).When(x => x.Dto.StartTime.HasValue && x.Dto.EndTime.HasValue).WithMessage("End Time cannot be earlier than Start Time.");
        RuleFor(x => x.Dto.Remarks).MaximumLength(2000);
    }
}
