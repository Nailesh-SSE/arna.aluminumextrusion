using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Commands;

public class UpdateBillOfMaterialCommandValidator : AbstractValidator<UpdateBillOfMaterialCommand>
{
    public UpdateBillOfMaterialCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid BOM ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.BOMCode)
            .NotEmpty().WithMessage("BOM Code is required.")
            .MaximumLength(50).WithMessage("BOM Code must not exceed 50 characters.");

        RuleFor(x => x.Dto.BOMName)
            .NotEmpty().WithMessage("BOM Name is required.")
            .MaximumLength(150).WithMessage("BOM Name must not exceed 150 characters.");

        RuleFor(x => x.Dto.ParentItemId)
            .GreaterThan(0).WithMessage("Parent Item is required.");

        RuleFor(x => x.Dto.VersionNo)
            .GreaterThan(0).WithMessage("Version number must be greater than zero.");

        RuleFor(x => x.Dto.BaseQuantity)
            .GreaterThan(0).WithMessage("Base quantity must be greater than zero.");

        RuleFor(x => x.Dto.BaseUomId)
            .GreaterThan(0).WithMessage("Base UOM is required.");

        RuleFor(x => x.Dto)
            .Must(dto => !dto.EffectiveTo.HasValue || dto.EffectiveTo.Value >= dto.EffectiveFrom)
            .WithMessage("Effective to date must be on or after effective from date.");

        RuleFor(x => x.Dto)
            .Must(dto => dto.Items == null || !dto.Items.Any(i => i.ComponentItemId == dto.ParentItemId))
            .WithMessage("A BOM component cannot be the same as the parent item (circular dependency).");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.LineNo)
                .GreaterThan(0).WithMessage("Line number must be greater than zero.");

            item.RuleFor(i => i.ComponentItemId)
                .GreaterThan(0).WithMessage("Component item is required.");

            item.RuleFor(i => i.QuantityPerBase)
                .GreaterThan(0).WithMessage("Quantity per base must be greater than zero.");

            item.RuleFor(i => i.UomId)
                .GreaterThan(0).WithMessage("UOM is required for all BOM items.");

            item.RuleFor(i => i.ScrapPercent)
                .GreaterThanOrEqualTo(0m).WithMessage("Scrap percentage cannot be negative.")
                .LessThan(100m).WithMessage("Scrap percentage must be less than 100%.");
        });

        RuleForEach(x => x.Dto.DieAssignments).ChildRules(die =>
        {
            die.RuleFor(d => d.DieId)
                .GreaterThan(0).WithMessage("Die is required.");

            die.RuleFor(d => d.PriorityNo)
                .GreaterThan(0).WithMessage("Priority number must be greater than zero.");
        });
    }
}
