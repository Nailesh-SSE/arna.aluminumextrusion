using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Commands;

public class UpdateMeltingBatchCommandValidator : AbstractValidator<UpdateMeltingBatchCommand>
{
    public UpdateMeltingBatchCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("MeltingBatch payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid MeltingBatch Id is required.");
            RuleFor(x => x.Dto.MachineId).GreaterThan(0).WithMessage("Valid MachineId is required.");
            RuleFor(x => x.Dto.Code).NotEmpty().WithMessage("Code is required.");
            RuleFor(x => x.Dto.HeatNo).NotEmpty().WithMessage("HeatNo is required.");
            RuleFor(x => x.Dto.TargetAlloyId).GreaterThan(0).WithMessage("Valid TargetAlloyId is required.");
            RuleFor(x => x.Dto.TotalInputWeight).GreaterThanOrEqualTo(0).WithMessage("TotalInputWeight cannot be negative.");
            RuleFor(x => x.Dto.TotalOutputWeight).GreaterThanOrEqualTo(0).WithMessage("TotalOutputWeight cannot be negative.");
            RuleFor(x => x.Dto.RejectedWeight).GreaterThanOrEqualTo(0).WithMessage("RejectedWeight cannot be negative.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
        });
    }
}
