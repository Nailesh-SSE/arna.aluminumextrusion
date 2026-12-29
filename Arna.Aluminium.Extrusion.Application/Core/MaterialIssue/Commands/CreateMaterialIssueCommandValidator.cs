using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public class CreateMaterialIssueCommandValidator : AbstractValidator<CreateMaterialIssueCommand>
{
    public CreateMaterialIssueCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.IssuedByUserId)
            .GreaterThan(0).WithMessage("Issued by user is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.MaterialRequestId)
            .NotNull().WithMessage("Material Request Indent is required.")
            .GreaterThan(0).WithMessage("Material Request Indent is required.");

        RuleFor(x => x.Dto.IssueDateTime)
            .Must(d => d.Date >= System.DateTime.Today)
            .WithMessage("Issue date cannot be in the past. Please select today or a future date.");

        RuleFor(x => x.Dto.Items)
            .NotEmpty().WithMessage("Material issue must contain at least one line item.");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemId)
                .GreaterThan(0).WithMessage("Item is required for every line.");

            item.RuleFor(i => i.WarehouseId)
                .GreaterThan(0).WithMessage("Warehouse is required for every line.");

            item.RuleFor(i => i.IssuedQuantity)
                .GreaterThan(0).WithMessage("Issued quantity must be greater than zero.");

            item.RuleFor(i => i.UomId)
                .GreaterThan(0).WithMessage("UOM is required for every line.");
        });
    }
}

