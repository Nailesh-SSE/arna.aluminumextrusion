using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;

public class UpdateStatusMasterCommandValidator : AbstractValidator<UpdateStatusMasterCommand>
{
    public UpdateStatusMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Status ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.StatusCode)
            .NotEmpty().WithMessage("Status Code is required.")
            .MaximumLength(30).WithMessage("Status Code cannot exceed 30 characters.");

        RuleFor(x => x.Dto.StatusName)
            .NotEmpty().WithMessage("Status Name is required.")
            .MaximumLength(100).WithMessage("Status Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.StatusGroup)
            .NotEmpty().WithMessage("Status Group is required.")
            .MaximumLength(50).WithMessage("Status Group cannot exceed 50 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
    }
}
