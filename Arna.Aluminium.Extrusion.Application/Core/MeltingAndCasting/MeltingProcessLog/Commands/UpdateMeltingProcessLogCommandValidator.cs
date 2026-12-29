using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Commands;

public class UpdateMeltingProcessLogCommandValidator : AbstractValidator<UpdateMeltingProcessLogCommand>
{
    public UpdateMeltingProcessLogCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("MeltingProcessLog payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid MeltingProcessLog Id is required.");
            RuleFor(x => x.Dto.MeltingBatchId).GreaterThan(0).WithMessage("Valid MeltingBatchId is required.");
            RuleFor(x => x.Dto.ProcessId).GreaterThan(0).WithMessage("Valid ProcessId is required.");
            RuleFor(x => x.Dto.UserId).GreaterThan(0).WithMessage("Valid UserId is required.");
        });
    }
}
