using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;

public class CreateStateCommandValidator : AbstractValidator<CreateStateCommand>
{
    public CreateStateCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0).WithMessage("Valid Branch is required.");
        RuleFor(x => x.Dto.StateCode).NotEmpty().WithMessage("State Code is required.").MaximumLength(20);
        RuleFor(x => x.Dto.StateName).NotEmpty().WithMessage("State Name is required.").MaximumLength(100);
    }
}
