using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Commands;

public class UpdateHomogenizationBatchCommandValidator : AbstractValidator<UpdateHomogenizationBatchCommand>
{
    public UpdateHomogenizationBatchCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("HomogenizationBatch payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid HomogenizationBatch Id is required.");
            RuleFor(x => x.Dto.BatchNo).NotEmpty().WithMessage("BatchNo is required.");
            RuleFor(x => x.Dto.FurnaceMachineProcessId).GreaterThan(0).WithMessage("Valid FurnaceMachineProcessId is required.");
            RuleFor(x => x.Dto.TargetTemperature).GreaterThanOrEqualTo(0).WithMessage("TargetTemperature cannot be negative.");
            RuleFor(x => x.Dto.OperatorUserId).GreaterThan(0).WithMessage("Valid OperatorUserId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
        });
    }
}
