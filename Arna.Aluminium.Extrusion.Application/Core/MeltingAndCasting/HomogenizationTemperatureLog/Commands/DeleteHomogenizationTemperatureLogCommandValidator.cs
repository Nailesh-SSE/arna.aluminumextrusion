using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;

public class DeleteHomogenizationTemperatureLogCommandValidator : AbstractValidator<DeleteHomogenizationTemperatureLogCommand>
{
    public DeleteHomogenizationTemperatureLogCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Valid HomogenizationTemperatureLog Id is required.");
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
    }
}