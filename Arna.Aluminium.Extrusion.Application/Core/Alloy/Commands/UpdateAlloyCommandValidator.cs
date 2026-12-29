using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;

public class UpdateAlloyCommandValidator : AbstractValidator<UpdateAlloyCommand>
{
    public UpdateAlloyCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Alloy ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.AlloyCode)
            .NotEmpty().WithMessage("Alloy Code is required.")
            .MaximumLength(30).WithMessage("Alloy Code must not exceed 30 characters.");

        RuleFor(x => x.Dto.AlloyName)
            .NotEmpty().WithMessage("Alloy Name is required.")
            .MaximumLength(100).WithMessage("Alloy Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.StandardName)
            .MaximumLength(100).WithMessage("Standard Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
