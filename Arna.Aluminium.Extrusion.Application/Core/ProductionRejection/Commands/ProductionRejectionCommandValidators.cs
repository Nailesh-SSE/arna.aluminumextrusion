using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRejection.Commands;

public class CreateProductionRejectionCommandValidator : AbstractValidator<CreateProductionRejectionCommand>
{
    public CreateProductionRejectionCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.ReasonCodeId).GreaterThan(0);
        RuleFor(x => x.Dto.RejectedQuantity).GreaterThan(0);
        RuleFor(x => x.Dto.UomId).GreaterThan(0);
        RuleFor(x => x.Dto.RejectedWeight).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.Remarks).MaximumLength(1000);
    }
}

public class UpdateProductionRejectionCommandValidator : AbstractValidator<UpdateProductionRejectionCommand>
{
    public UpdateProductionRejectionCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.PlantId).GreaterThan(0);
        RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0);
        RuleFor(x => x.Dto.ReasonCodeId).GreaterThan(0);
        RuleFor(x => x.Dto.RejectedQuantity).GreaterThan(0);
        RuleFor(x => x.Dto.UomId).GreaterThan(0);
        RuleFor(x => x.Dto.RejectedWeight).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Dto.Remarks).MaximumLength(1000);
    }
}
