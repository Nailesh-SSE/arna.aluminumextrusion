using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingOutput.Commands;

public class UpdateMeltingOutputCommandValidator : AbstractValidator<UpdateMeltingOutputCommand>
{
    public UpdateMeltingOutputCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("MeltingOutput payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid MeltingOutput Id is required.");
            RuleFor(x => x.Dto.MeltingBatchId).GreaterThan(0).WithMessage("Valid MeltingBatchId is required.");
            RuleFor(x => x.Dto.OutputType).NotEmpty().WithMessage("OutputType is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
        });
    }
}
