using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class CreateProductionOrderCommandValidator : AbstractValidator<CreateProductionOrderCommand>
{
    public CreateProductionOrderCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.OrderType)
            .NotEmpty().WithMessage("Order Type is required.")
            .MaximumLength(30).WithMessage("Order Type cannot exceed 30 characters.");

        RuleFor(x => x.Dto.ProductionOrderNo)
            .MaximumLength(50).WithMessage("Production Order Number cannot exceed 50 characters.");

        RuleFor(x => x.Dto.PlannedStartDateTime)
            .Must(start => !start.HasValue || start.Value.Date >= DateTime.UtcNow.Date)
            .WithMessage("Planned start date cannot be in the past. Please select today or a future date.");

        RuleFor(x => x.Dto.PlannedFinishDateTime)
            .Must(finish => !finish.HasValue || finish.Value.Date >= DateTime.UtcNow.Date)
            .WithMessage("Planned finish date cannot be in the past. Please select today or a future date.");

        RuleFor(x => x.Dto)
            .Must(dto => !dto.PlannedFinishDateTime.HasValue || !dto.PlannedStartDateTime.HasValue || dto.PlannedFinishDateTime.Value.Date >= dto.PlannedStartDateTime.Value.Date)
            .WithMessage("Planned finish date must be on or after planned start date.");

        RuleFor(x => x.Dto.Items)
            .NotEmpty().WithMessage("Production order must have at least one line item.");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemId)
                .GreaterThan(0).WithMessage("Item is required for every line.");

            item.RuleFor(i => i.PlannedQuantity)
                .GreaterThan(0).WithMessage("Planned quantity must be greater than zero.");

            item.RuleFor(i => i.UomId)
                .GreaterThan(0).WithMessage("UOM is required for every line.");

            item.RuleFor(i => i.ProcessRouteId)
                .GreaterThan(0).WithMessage("Manufacturing route is required for every line.");

            item.RuleFor(i => i.RequiredLengthMm)
                .GreaterThan(0m).When(i => i.RequiredLengthMm.HasValue)
                .WithMessage("Required length must be greater than zero.");

            item.RuleFor(i => i.ProfileRevisionNo)
                .GreaterThan(0).When(i => i.ProfileRevisionNo.HasValue)
                .WithMessage("Profile revision number must be greater than zero.");

            item.RuleFor(i => i.DrawingRevision)
                .MaximumLength(30).WithMessage("Drawing revision cannot exceed 30 characters.");

            item.RuleFor(i => i.Remarks)
                .MaximumLength(1000).WithMessage("Remarks cannot exceed 1000 characters.");
        });
    }
}

