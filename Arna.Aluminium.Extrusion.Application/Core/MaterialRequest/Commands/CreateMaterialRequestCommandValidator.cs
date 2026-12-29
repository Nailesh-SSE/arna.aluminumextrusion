using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class CreateMaterialRequestCommandValidator : AbstractValidator<CreateMaterialRequestCommand>
{
    public CreateMaterialRequestCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.RequestedByUserId)
            .GreaterThan(0).WithMessage("Requested by user is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.RequestNo)
            .MaximumLength(50).WithMessage("Request number cannot exceed 50 characters.");

        RuleFor(x => x.Dto.RequestDate)
            .Must(d => d.Date >= System.DateTime.Today)
            .WithMessage("Request date cannot be in the past. Please select today or a future date.");

        RuleFor(x => x.Dto.Remarks)
            .MaximumLength(500).WithMessage("Remarks cannot exceed 500 characters.");

        RuleFor(x => x.Dto.Items)
            .NotEmpty().WithMessage("Material request must contain at least one line item.");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemId)
                .GreaterThan(0).WithMessage("Item is required for every line.");

            item.RuleFor(i => i.RequestedQuantity)
                .NotNull().WithMessage("Requested quantity is required.")
                .GreaterThan(0m).WithMessage("Requested quantity must be greater than zero.");

            item.RuleFor(i => i.UomId)
                .GreaterThan(0).WithMessage("UOM is required for every line.");

            item.RuleFor(i => i.Priority)
                .GreaterThan(0).WithMessage("Priority must be greater than zero.");

            item.RuleFor(i => i.RequestedWeight)
                .GreaterThanOrEqualTo(0m).When(i => i.RequestedWeight.HasValue)
                .WithMessage("Requested weight cannot be negative.");

            item.RuleFor(i => i.RequiredByDate)
                .Must(d => !d.HasValue || d.Value.Date >= System.DateTime.Today)
                .WithMessage("Need by date cannot be in the past. Please select today or a future date.");

            item.RuleFor(i => i.Remarks)
                .MaximumLength(500).WithMessage("Line remarks cannot exceed 500 characters.");
        });
    }
}

