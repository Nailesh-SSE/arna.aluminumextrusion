using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;

public class CreateSalesOrderCommand : IRequest<Result<int>>
{
    public CreateSalesOrderDto Dto { get; set; } = new();

    public CreateSalesOrderCommand() { }
    public CreateSalesOrderCommand(CreateSalesOrderDto dto) => Dto = dto;
}

public class CreateSalesOrderCommandHandler : IRequestHandler<CreateSalesOrderCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateSalesOrderCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateSalesOrderCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected plant does not belong to the selected branch.");

            var customer = await _context.Customer.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.CustomerId && !c.IsDelete, ct);
            if (customer == null || customer.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected customer does not belong to the selected branch.");

            var address = await _context.CustomerDeliveryAddress.AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == request.Dto.ShipToAddressId && !a.IsDelete, ct);
            if (address == null || address.CustomerId != request.Dto.CustomerId)
                return Result<int>.Failure("Selected delivery address does not belong to the selected customer.");

            var orderNoExists = await _context.SalesOrder
                .AnyAsync(o => o.BranchId == request.Dto.BranchId &&
                               o.OrderNo.ToLower() == request.Dto.OrderNo.Trim().ToLower() &&
                               !o.IsDelete, ct);
            if (orderNoExists)
                return Result<int>.Failure("A sales order with this order number already exists for the branch.");

            if (request.Dto.Items == null || !request.Dto.Items.Any())
                return Result<int>.Failure("A sales order must contain at least one order line.");

            var duplicateLines = request.Dto.Items
                .GroupBy(i => i.LineNo)
                .Any(g => g.Count() > 1);
            if (duplicateLines)
                return Result<int>.Failure("Duplicate line numbers detected in order items.");

            // If status not provided or 0, default to SO_NEW or first SALES_ORDER status
            var statusId = request.Dto.StatusId;
            if (statusId <= 0)
            {
                var defaultStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "SALES_ORDER" && (s.StatusCode == "DRAFT" || s.StatusCode == "SO_NEW") && !s.IsDelete, ct)
                    ?? await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "SALES_ORDER" && !s.IsDelete, ct);
                if (defaultStatus != null) statusId = defaultStatus.Id;
            }

            var subTotal = request.Dto.SubTotal;
            var taxAmount = request.Dto.TaxAmount;
            var grandTotal = request.Dto.GrandTotal;

            if (grandTotal <= 0 && request.Dto.Items != null && request.Dto.Items.Any())
            {
                decimal calcSub = 0;
                decimal calcTax = 0;
                decimal calcGrand = 0;
                foreach (var i in request.Dto.Items)
                {
                    var taxable = Math.Max(0, i.OrderQuantity * i.UnitPrice);
                    var lineTax = i.TaxAmount > 0 ? i.TaxAmount : Math.Round(taxable * (i.TaxPercent / 100m), 2);
                    var lineTot = i.LineTotal > 0 ? i.LineTotal : Math.Round(taxable + lineTax, 2);

                    calcSub += taxable;
                    calcTax += lineTax;
                    calcGrand += lineTot;
                }
                subTotal = Math.Round(calcSub, 2);
                taxAmount = Math.Round(calcTax, 2);
                grandTotal = Math.Round(calcGrand, 2);
            }

            var order = new Domain.Entities.Core.SalesOrder
            {
                BranchId = request.Dto.BranchId,
                PlantId = request.Dto.PlantId,
                OrderNo = request.Dto.OrderNo.Trim().ToUpper(),
                CustomerId = request.Dto.CustomerId,
                ShipToAddressId = request.Dto.ShipToAddressId,
                CustomerPONo = string.IsNullOrWhiteSpace(request.Dto.CustomerPONo) ? null : request.Dto.CustomerPONo.Trim(),
                CustomerPODate = request.Dto.CustomerPODate,
                PaymentTerms = string.IsNullOrWhiteSpace(request.Dto.PaymentTerms) ? null : request.Dto.PaymentTerms.Trim(),
                DeliveryTerms = string.IsNullOrWhiteSpace(request.Dto.DeliveryTerms) ? null : request.Dto.DeliveryTerms.Trim(),
                TolerancePercent = request.Dto.TolerancePercent,
                SubTotal = subTotal,
                TaxAmount = taxAmount,
                GrandTotal = grandTotal,
                OrderDate = request.Dto.OrderDate,
                RequiredDeliveryDate = request.Dto.RequiredDeliveryDate,
                StatusId = statusId,
                Remarks = string.IsNullOrWhiteSpace(request.Dto.Remarks) ? null : request.Dto.Remarks.Trim(),
                IsActive = request.Dto.IsActive,
                IsDelete = false,
                CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                CreatedOn = DateTime.Now,
                UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                UpdatedOn = DateTime.Now
            };

            _context.SalesOrder.Add(order);
            await _context.SaveChangesAsync(ct);

            // Fetch default order item status if needed
            var defaultItemStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "ORDER_ITEM" && (s.StatusCode == "PENDING_REVIEW" || s.StatusCode == "ITEM_PENDING_TECH_REVIEW") && !s.IsDelete, ct)
                ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "ORDER_ITEM" && !s.IsDelete, ct);

            foreach (var itemDto in request.Dto.Items!)
            {
                var itemStatusId = itemDto.StatusId > 0 ? itemDto.StatusId : (defaultItemStatus?.Id ?? statusId);

                var item = new SalesOrderItem
                {
                    SalesOrderId = order.Id,
                    LineNo = itemDto.LineNo,
                    ItemId = itemDto.ItemId,
                    ProfileId = itemDto.ProfileId > 0 ? itemDto.ProfileId : null,
                    AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                    TemperId = itemDto.TemperId > 0 ? itemDto.TemperId : null,
                    FinishMasterId = itemDto.FinishMasterId > 0 ? itemDto.FinishMasterId : null,
                    RequiredLengthMm = itemDto.RequiredLengthMm,
                    OrderQuantity = itemDto.OrderQuantity,
                    UomId = itemDto.UomId,
                    CustomerSpecification = string.IsNullOrWhiteSpace(itemDto.CustomerSpecification) ? null : itemDto.CustomerSpecification.Trim(),
                    Remarks = string.IsNullOrWhiteSpace(itemDto.Remarks) ? null : itemDto.Remarks.Trim(),
                    StatusId = itemStatusId,
                    DrawingRevision = string.IsNullOrWhiteSpace(itemDto.DrawingRevision) ? null : itemDto.DrawingRevision.Trim(),
                    DrawingDocumentPath = string.IsNullOrWhiteSpace(itemDto.DrawingDocumentPath) ? null : itemDto.DrawingDocumentPath.Trim(),
                    PieceCount = itemDto.PieceCount,
                    TheoreticalWeightPerPieceKg = itemDto.TheoreticalWeightPerPieceKg,
                    TotalWeightKg = itemDto.TotalWeightKg,
                    UnitPrice = itemDto.UnitPrice,
                    TaxPercent = itemDto.TaxPercent,
                    TaxAmount = itemDto.TaxAmount,
                    LineTotal = itemDto.LineTotal,
                    IsActive = itemDto.IsActive,
                    IsDelete = false,
                    CreatedBy = order.CreatedBy,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = order.CreatedBy,
                    UpdatedOn = DateTime.Now
                };

                _context.SalesOrderItem.Add(item);
            }

            await _context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                _context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.SalesOrder,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.SalesOrder,
                order.Id, order.OrderNo, null, order.Remarks,
                order.BranchId, order.PlantId, order.CreatedBy,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, ct);

            return Result<int>.Success(order.Id, "Sales order created successfully.");
        }, cancellationToken);
    }
}
