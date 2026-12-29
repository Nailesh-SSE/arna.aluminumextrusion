using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Commands;

public class UpdateQualityInspectionSampleCommandValidator : AbstractValidator<UpdateQualityInspectionSampleCommand>
{
    public UpdateQualityInspectionSampleCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityInspectionSample payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid QualityInspectionSample Id is required.");
            RuleFor(x => x.Dto.QualityCheckId).GreaterThan(0).WithMessage("Valid QualityCheckId is required.");
            RuleFor(x => x.Dto.SampleNo).NotEmpty().WithMessage("SampleNo is required.");
        });
    }
}
