using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;

public class CreateQualityParameterMasterCommandValidator : AbstractValidator<CreateQualityParameterMasterCommand>
{
    public CreateQualityParameterMasterCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("QualityParameterMaster payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.ParameterCode).NotEmpty().WithMessage("ParameterCode is required.");
            RuleFor(x => x.Dto.ParameterName).NotEmpty().WithMessage("ParameterName is required.");
            RuleFor(x => x.Dto.ParameterType).NotEmpty().WithMessage("ParameterType is required.");
        });
    }
}
