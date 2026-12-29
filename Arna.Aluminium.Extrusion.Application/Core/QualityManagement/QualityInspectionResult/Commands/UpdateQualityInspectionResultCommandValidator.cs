using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Commands;

public class UpdateQualityInspectionResultCommandValidator : AbstractValidator<UpdateQualityInspectionResultCommand>
{
    public UpdateQualityInspectionResultCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityInspectionResult payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid QualityInspectionResult Id is required.");
            RuleFor(x => x.Dto.QualityCheckId).GreaterThan(0).WithMessage("Valid QualityCheckId is required.");
            RuleFor(x => x.Dto.TestCode).NotEmpty().WithMessage("TestCode is required.");
            RuleFor(x => x.Dto.ResultStatus).NotEmpty().WithMessage("ResultStatus is required.");
            RuleFor(x => x.Dto.QualityParameterId).GreaterThan(0).WithMessage("Valid QualityParameterId is required.");
        });
    }
}
