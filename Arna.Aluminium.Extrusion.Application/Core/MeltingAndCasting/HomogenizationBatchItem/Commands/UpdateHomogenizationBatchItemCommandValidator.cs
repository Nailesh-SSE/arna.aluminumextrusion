using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Commands;

public class UpdateHomogenizationBatchItemCommandValidator : AbstractValidator<UpdateHomogenizationBatchItemCommand>
{
    public UpdateHomogenizationBatchItemCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("HomogenizationBatchItem payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid HomogenizationBatchItem Id is required.");
            RuleFor(x => x.Dto.HomogenizationBatchId).GreaterThan(0).WithMessage("Valid HomogenizationBatchId is required.");
            RuleFor(x => x.Dto.CastingBatchId).GreaterThan(0).WithMessage("Valid CastingBatchId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
        });
    }
}
