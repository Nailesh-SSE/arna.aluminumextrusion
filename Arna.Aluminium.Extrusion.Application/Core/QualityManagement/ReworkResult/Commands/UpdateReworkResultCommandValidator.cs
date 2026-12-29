using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Commands;

public class UpdateReworkResultCommandValidator : AbstractValidator<UpdateReworkResultCommand>
{
    public UpdateReworkResultCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("ReworkResult payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid ReworkResult Id is required.");
            RuleFor(x => x.Dto.ReworkOrderId).GreaterThan(0).WithMessage("Valid ReworkOrderId is required.");
            RuleFor(x => x.Dto.GoodQuantity).GreaterThanOrEqualTo(0).WithMessage("GoodQuantity cannot be negative.");
            RuleFor(x => x.Dto.RejectedQuantity).GreaterThanOrEqualTo(0).WithMessage("RejectedQuantity cannot be negative.");
            RuleFor(x => x.Dto.CompletedByUserId).GreaterThan(0).WithMessage("Valid CompletedByUserId is required.");
            RuleFor(x => x.Dto.GoodWeight).GreaterThanOrEqualTo(0).WithMessage("GoodWeight cannot be negative.");
            RuleFor(x => x.Dto.RejectedWeight).GreaterThanOrEqualTo(0).WithMessage("RejectedWeight cannot be negative.");
        });
    }
}
