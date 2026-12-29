using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;

public class CreateAgeingTemperatureLogCommandValidator : AbstractValidator<CreateAgeingTemperatureLogCommand>
{
    public CreateAgeingTemperatureLogCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("AgeingTemperatureLog payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.AgeingBatchId).GreaterThan(0).WithMessage("Valid AgeingBatchId is required.");
            RuleFor(x => x.Dto.Temperature).GreaterThanOrEqualTo(0).WithMessage("Temperature cannot be negative.");
        });
    }
}
