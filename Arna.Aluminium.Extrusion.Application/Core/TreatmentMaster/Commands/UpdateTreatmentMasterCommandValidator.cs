using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;

public class UpdateTreatmentMasterCommandValidator : AbstractValidator<UpdateTreatmentMasterCommand>
{
    public UpdateTreatmentMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Treatment ID.");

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
