using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;

public class CreateTreatmentMasterCommandValidator : AbstractValidator<CreateTreatmentMasterCommand>
{
    public CreateTreatmentMasterCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.TreatmentCode)
            .NotEmpty().WithMessage("Treatment Code is required.")
            .MaximumLength(30).WithMessage("Treatment Code must not exceed 30 characters.");

        RuleFor(x => x.Dto.TreatmentName)
            .NotEmpty().WithMessage("Treatment Name is required.")
            .MaximumLength(100).WithMessage("Treatment Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
