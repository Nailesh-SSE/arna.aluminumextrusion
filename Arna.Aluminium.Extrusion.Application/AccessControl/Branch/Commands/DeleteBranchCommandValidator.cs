using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;

public class DeleteBranchCommandValidator : AbstractValidator<DeleteBranchCommand>
{
    public DeleteBranchCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Branch Id is required.");
    }
}
