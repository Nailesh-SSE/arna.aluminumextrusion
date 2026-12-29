using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;

public class UpdateScrapRecoveryCommandValidator : AbstractValidator<UpdateScrapRecoveryCommand>
{
    public UpdateScrapRecoveryCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("ScrapRecovery payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid ScrapRecovery Id is required.");
            RuleFor(x => x.Dto.ProductionRejectionId).GreaterThan(0).WithMessage("Valid ProductionRejectionId is required.");
            RuleFor(x => x.Dto.DestinationItemId).GreaterThan(0).WithMessage("Valid DestinationItemId is required.");
            RuleFor(x => x.Dto.RecoveryNo).NotEmpty().WithMessage("RecoveryNo is required.");
            RuleFor(x => x.Dto.RecoveryQuantity).GreaterThanOrEqualTo(0).WithMessage("RecoveryQuantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.RecoveryWeight).GreaterThanOrEqualTo(0).WithMessage("RecoveryWeight cannot be negative.");
            RuleFor(x => x.Dto.WarehouseLocationId).GreaterThan(0).WithMessage("Valid WarehouseLocationId is required.");
            RuleFor(x => x.Dto.RecoveredByUserId).GreaterThan(0).WithMessage("Valid RecoveredByUserId is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
        });
    }
}
