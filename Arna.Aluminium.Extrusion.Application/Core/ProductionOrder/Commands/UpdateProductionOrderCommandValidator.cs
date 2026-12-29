using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class UpdateProductionOrderCommandValidator : AbstractValidator<UpdateProductionOrderCommand>
{
    public UpdateProductionOrderCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Production Order Id is required.");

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

        RuleFor(x => x.Dto)
            .Must(dto => !dto.PlannedFinishDateTime.HasValue || !dto.PlannedStartDateTime.HasValue || dto.PlannedFinishDateTime.Value >= dto.PlannedStartDateTime.Value)
            .WithMessage("Planned finish date must be on or after planned start date.");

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

