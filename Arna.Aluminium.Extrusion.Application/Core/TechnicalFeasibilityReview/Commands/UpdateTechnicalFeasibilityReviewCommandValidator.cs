using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;

public class UpdateTechnicalFeasibilityReviewCommandValidator : AbstractValidator<UpdateTechnicalFeasibilityReviewCommand>
{
    public UpdateTechnicalFeasibilityReviewCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid review ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.SalesOrderItemId)
            .GreaterThan(0).WithMessage("Sales order line is required.");

        RuleFor(x => x.Dto.ReviewNo)
            .NotEmpty().WithMessage("Review Number is required.")
            .MaximumLength(50).WithMessage("Review Number must not exceed 50 characters.");

        RuleFor(x => x.Dto.ReviewedByEmployeeId)
            .GreaterThan(0).WithMessage("Reviewing Engineer is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Review Status is required.");
    }
}
