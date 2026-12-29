using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Commands;

public class UpdateCastingBatchCommandValidator : AbstractValidator<UpdateCastingBatchCommand>
{
    public UpdateCastingBatchCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("CastingBatch payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid CastingBatch Id is required.");
            RuleFor(x => x.Dto.BatchNo).NotEmpty().WithMessage("BatchNo is required.");
            RuleFor(x => x.Dto.MachineId).GreaterThan(0).WithMessage("Valid MachineId is required.");
            RuleFor(x => x.Dto.AlloyId).GreaterThan(0).WithMessage("Valid AlloyId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.BilletCastMasterId).GreaterThan(0).WithMessage("Valid BilletCastMasterId is required.");
            RuleFor(x => x.Dto.OutputUomId).GreaterThan(0).WithMessage("Valid OutputUomId is required.");
        });
    }
}
