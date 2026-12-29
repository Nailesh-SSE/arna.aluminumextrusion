using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;

public class UpdateBatchGenealogyCommandValidator : AbstractValidator<UpdateBatchGenealogyCommand>
{
    public UpdateBatchGenealogyCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("BatchGenealogy payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid BatchGenealogy Id is required.");
            RuleFor(x => x.Dto.ParentBatchId).GreaterThan(0).WithMessage("Valid ParentBatchId is required.");
            RuleFor(x => x.Dto.ChildBatchId).GreaterThan(0).WithMessage("Valid ChildBatchId is required.");
            RuleFor(x => x.Dto.GenealogyType).NotEmpty().WithMessage("GenealogyType is required.");
            RuleFor(x => x.Dto.ProductionOperationId).GreaterThan(0).WithMessage("Valid ProductionOperationId is required.");
            RuleFor(x => x.Dto.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.Weight).GreaterThanOrEqualTo(0).WithMessage("Weight cannot be negative.");
            RuleFor(x => x.Dto.PerformedByUserId).GreaterThan(0).WithMessage("Valid PerformedByUserId is required.");
        });
    }
}
