using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;

public class DeleteTechnicalFeasibilityReviewCommandValidator : AbstractValidator<DeleteTechnicalFeasibilityReviewCommand>
{
    public DeleteTechnicalFeasibilityReviewCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
