using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;

public class UpdateProcessMasterCommandValidator : AbstractValidator<UpdateProcessMasterCommand>
{
    public UpdateProcessMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Process ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.ProcessCode)
            .NotEmpty().WithMessage("Process Code is required.")
            .MaximumLength(30).WithMessage("Process Code cannot exceed 30 characters.");

        RuleFor(x => x.Dto.ProcessName)
            .NotEmpty().WithMessage("Process Name is required.")
            .MaximumLength(100).WithMessage("Process Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.ProcessCategory)
            .NotEmpty().WithMessage("Process Category is required.")
            .MaximumLength(50).WithMessage("Process Category cannot exceed 50 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
    }
}
