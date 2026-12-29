using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public class DeleteMaterialIssueCommandValidator : AbstractValidator<DeleteMaterialIssueCommand>
{
    public DeleteMaterialIssueCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
