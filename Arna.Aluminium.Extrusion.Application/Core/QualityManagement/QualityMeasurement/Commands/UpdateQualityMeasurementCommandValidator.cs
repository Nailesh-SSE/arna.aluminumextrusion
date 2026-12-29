using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Commands;

public class UpdateQualityMeasurementCommandValidator : AbstractValidator<UpdateQualityMeasurementCommand>
{
    public UpdateQualityMeasurementCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityMeasurement payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid QualityMeasurement Id is required.");
            RuleFor(x => x.Dto.QualityInspectionResultId).GreaterThan(0).WithMessage("Valid QualityInspectionResultId is required.");
            RuleFor(x => x.Dto.MeasurementPoint).NotEmpty().WithMessage("MeasurementPoint is required.");
            RuleFor(x => x.Dto.MeasuredByUserId).GreaterThan(0).WithMessage("Valid MeasuredByUserId is required.");
        });
    }
}
