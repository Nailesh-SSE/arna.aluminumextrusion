using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public class PostMaterialIssueCommandValidator : AbstractValidator<PostMaterialIssueCommand>
{
    public PostMaterialIssueCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
