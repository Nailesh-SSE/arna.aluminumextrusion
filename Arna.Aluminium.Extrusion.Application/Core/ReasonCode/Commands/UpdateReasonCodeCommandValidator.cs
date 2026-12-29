using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;

public class UpdateReasonCodeCommandValidator : AbstractValidator<UpdateReasonCodeCommand>
{
    public UpdateReasonCodeCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Reason Code ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.ReasonType)
            .NotEmpty().WithMessage("Reason Type is required.")
            .MaximumLength(50).WithMessage("Reason Type cannot exceed 50 characters.");

        RuleFor(x => x.Dto.ReasonCode)
            .NotEmpty().WithMessage("Reason Code is required.")
            .MaximumLength(30).WithMessage("Reason Code cannot exceed 30 characters.");

        RuleFor(x => x.Dto.ReasonName)
            .NotEmpty().WithMessage("Reason Name is required.")
            .MaximumLength(100).WithMessage("Reason Name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
    }
}
