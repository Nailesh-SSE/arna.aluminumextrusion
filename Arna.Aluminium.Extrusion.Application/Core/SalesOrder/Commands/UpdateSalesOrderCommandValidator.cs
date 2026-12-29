using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;

public class UpdateSalesOrderCommandValidator : AbstractValidator<UpdateSalesOrderCommand>
{
    public UpdateSalesOrderCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid sales order ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.OrderNo)
            .NotEmpty().WithMessage("Sales Order Number is required.")
            .MaximumLength(50).WithMessage("Sales Order Number must not exceed 50 characters.");

        RuleFor(x => x.Dto.CustomerId)
            .GreaterThan(0).WithMessage("Customer is required.");

        RuleFor(x => x.Dto.ShipToAddressId)
            .GreaterThan(0).WithMessage("Delivery address is required.");

        RuleFor(x => x.Dto)
            .Must(dto => !dto.RequiredDeliveryDate.HasValue || dto.RequiredDeliveryDate.Value.Date >= dto.OrderDate.Date)
            .WithMessage("Required delivery date cannot be earlier than order date.");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.LineNo)
                .GreaterThan(0).WithMessage("Line number must be greater than zero.");

            item.RuleFor(i => i.ItemId)
                .GreaterThan(0).WithMessage("Item is required for all order lines.");

            item.RuleFor(i => i.OrderQuantity)
                .GreaterThan(0).WithMessage("Order quantity must be greater than zero.");

            item.RuleFor(i => i.UomId)
                .GreaterThan(0).WithMessage("UOM is required for all order lines.");

            item.When(i => i.ProfileId.HasValue && i.ProfileId.Value > 0, () =>
            {
                item.RuleFor(i => i.AlloyId)
                    .NotNull().GreaterThan(0).WithMessage("Alloy is required when ordering an extrusion profile.");

                item.RuleFor(i => i.RequiredLengthMm)
                    .NotNull().GreaterThan(0).WithMessage("Cut length (mm) is required when ordering an extrusion profile.");
            });
        });
    }
}
