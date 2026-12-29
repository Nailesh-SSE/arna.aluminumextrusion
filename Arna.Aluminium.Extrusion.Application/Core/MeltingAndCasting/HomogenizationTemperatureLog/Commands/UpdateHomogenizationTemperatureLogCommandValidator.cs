using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;

public class UpdateHomogenizationTemperatureLogCommandValidator : AbstractValidator<UpdateHomogenizationTemperatureLogCommand>
{
    public UpdateHomogenizationTemperatureLogCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("HomogenizationTemperatureLog payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid HomogenizationTemperatureLog Id is required.");
            RuleFor(x => x.Dto.HomogenizationBatchId).GreaterThan(0).WithMessage("Valid HomogenizationBatchId is required.");
            RuleFor(x => x.Dto.Temperature).GreaterThanOrEqualTo(0).WithMessage("Temperature cannot be negative.");
        });
    }
}
