using FluentValidation;
using System;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;

public class CreateGoodsReceiptCommandValidator : AbstractValidator<CreateGoodsReceiptCommand>
{
    public CreateGoodsReceiptCommandValidator()
    {
        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.SupplierId)
            .GreaterThan(0).WithMessage("Supplier is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.ReceiptDateTime)
            .Must(d => d.Date >= System.DateTime.Today)
            .WithMessage("Receipt date cannot be in the past. Please select today or a future date.");

        RuleFor(x => x.Dto.PackingSlipNo)
            .NotEmpty().WithMessage("Supplier Delivery / Packing Slip Number is required.")
            .MaximumLength(50).WithMessage("Packing Slip Number cannot exceed 50 characters.");

        RuleFor(x => x.Dto.VehicleNumber)
            .NotEmpty().WithMessage("Vehicle Number is required.")
            .MaximumLength(30).WithMessage("Vehicle Number cannot exceed 30 characters.");

        RuleFor(x => x.Dto.Remarks)
            .MaximumLength(500).WithMessage("Remarks cannot exceed 500 characters.");

        RuleFor(x => x.Dto.Items)
            .NotEmpty().WithMessage("Goods receipt must contain at least one line item.");

        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemId)
                .GreaterThan(0).WithMessage("Item is required for every line.");

            item.RuleFor(i => i.ReceivedQuantity)
                .GreaterThan(0).WithMessage("Received quantity must be greater than zero.");

            item.RuleFor(i => i.UomId)
                .GreaterThan(0).WithMessage("UOM is required for every line.");

            item.RuleFor(i => i.HeatNumber)
                .MaximumLength(50).WithMessage("Heat number cannot exceed 50 characters.");

            item.RuleFor(i => i.Remarks)
                .MaximumLength(500).WithMessage("Line remarks cannot exceed 500 characters.");

            item.When(i => string.IsNullOrWhiteSpace(i.ItemType) || i.ItemType.Equals("RAW_MATERIAL", StringComparison.OrdinalIgnoreCase), () =>
            {
                item.RuleFor(i => i.AlloyId)
                    .NotNull().WithMessage("Alloy is required for raw material lines.")
                    .GreaterThan(0).WithMessage("Alloy is required for raw material lines.");

                item.RuleFor(i => i.ReceivedWeightKg)
                    .NotNull().WithMessage("Received weight (Kg) is required.")
                    .GreaterThan(0).WithMessage("Received weight (Kg) must be greater than zero.");

                item.RuleFor(i => i.HeatNumber)
                    .NotEmpty().WithMessage("Heat / Cast Number is required for raw material lines.");

                item.RuleFor(i => i.DiameterMm)
                    .NotNull().WithMessage("Diameter (mm) is required.")
                    .GreaterThan(0).WithMessage("Diameter (mm) must be greater than zero.");

                item.RuleFor(i => i.WarehouseId)
                    .NotNull().WithMessage("Warehouse is required.")
                    .GreaterThan(0).WithMessage("Warehouse is required.");
            });

            item.When(i => !string.IsNullOrWhiteSpace(i.ItemType) && i.ItemType.Equals("PACKING", StringComparison.OrdinalIgnoreCase), () =>
            {
                item.RuleFor(i => i.WarehouseId)
                    .NotNull().WithMessage("Warehouse is required for packing lines.")
                    .GreaterThan(0).WithMessage("Warehouse is required for packing lines.");
            });

            item.When(i => !string.IsNullOrWhiteSpace(i.ItemType) && i.ItemType.Equals("DIE", StringComparison.OrdinalIgnoreCase), () =>
            {
                item.RuleFor(i => i.DieId)
                    .NotNull().WithMessage("Die Master selection is required for DIE items.")
                    .GreaterThan(0).WithMessage("Die Master selection is required for DIE items.");
            });
        });
    }
}

