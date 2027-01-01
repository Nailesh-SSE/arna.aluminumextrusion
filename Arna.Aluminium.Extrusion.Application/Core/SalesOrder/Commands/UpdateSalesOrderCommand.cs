using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;

public class UpdateSalesOrderCommand : IRequest<Result>
{
    public UpdateSalesOrderDto Dto { get; set; } = new();

    public UpdateSalesOrderCommand() { }
    public UpdateSalesOrderCommand(UpdateSalesOrderDto dto) => Dto = dto;
}

public class UpdateSalesOrderCommandHandler : IRequestHandler<UpdateSalesOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public UpdateSalesOrderCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(UpdateSalesOrderCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var order = await _context.SalesOrder
                .FirstOrDefaultAsync(o => o.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || o.BranchId == request.Dto.BranchId) && !o.IsDelete, ct);

            if (order == null)
                return Result.Failure("Sales order not found.");

            if (_guardService != null)
            {
                var cap = await _guardService.GetSalesOrderCapabilityAsync(order.Id, ct);
                if (!cap.CanEdit)
                    return Result.Failure(cap.ActionLockReason ?? $"Cannot edit Sales Order '{order.OrderNo}'.");
            }

            var currentStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == order.StatusId && !s.IsDelete, ct);
            if (currentStatus != null && (currentStatus.StatusCode == "COMPLETED" || currentStatus.StatusCode == "IN_PRODUCTION" || currentStatus.StatusCode == "CANCELLED"))
                return Result.Failure($"Cannot edit Sales Order '{order.OrderNo}' because it is in '{currentStatus.StatusName}' status.");

            var cancelledPoStatusIds = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "PRODUCTION_ORDER" && (s.StatusCode == "CANCELLED" || s.StatusCode == "PO_CANCELLED") && !s.IsDelete)
                .Select(s => s.Id)
                .ToListAsync(ct);

            var activePoExists = await _context.ProductionOrder.AsNoTracking()
                .Where(p => p.SalesOrderId == order.Id && !p.IsDelete && !cancelledPoStatusIds.Contains(p.StatusId))
                .AnyAsync(ct);
            if (activePoExists)
                return Result.Failure($"Cannot edit Sales Order '{order.OrderNo}' because active Production Orders have already been generated for it.");

            // Check if updating to CANCELLED status
            var targetStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, ct);
            if (request.Dto.StatusId != order.StatusId && targetStatus?.StatusCode is "IN_PRODUCTION" or "COMPLETED")
                return Result.Failure($"Sales Order status cannot be manually changed to '{targetStatus.StatusName}'.");
            bool isCancelling = targetStatus != null && (targetStatus.StatusCode == "CANCELLED" || targetStatus.StatusCode == "SO_CANCELLED");

            // Check if any order item already has an approved technical review (next stage approval)
            var existingOrderLineIds = await _context.SalesOrderItem.AsNoTracking()
                .Where(i => i.SalesOrderId == order.Id && !i.IsDelete)
                .Select(i => i.Id)
                .ToListAsync(ct);

            var approvedReviewStatusIds = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "TECHNICAL_REVIEW" && (s.StatusCode == "PASS" || s.StatusCode == "TR_PASS" || s.StatusCode == "APPROVED") && !s.IsDelete)
                .Select(s => s.Id)
                .ToListAsync(ct);

            var hasApprovedReviews = await _context.TechnicalFeasibilityReview.AsNoTracking()
                .Where(tr => existingOrderLineIds.Contains(tr.SalesOrderItemId) && !tr.IsDelete && tr.IsActive && approvedReviewStatusIds.Contains(tr.StatusId))
                .AnyAsync(ct);

            if (!isCancelling && hasApprovedReviews)
                return Result.Failure($"Cannot edit Sales Order '{order.OrderNo}' because engineering technical review has already been approved for its order lines.");

            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected plant does not belong to the selected branch.");

            var customer = await _context.Customer.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.CustomerId && !c.IsDelete, ct);
            if (customer == null || customer.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected customer does not belong to the selected branch.");

            var address = await _context.CustomerDeliveryAddress.AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == request.Dto.ShipToAddressId && !a.IsDelete, ct);
            if (address == null || address.CustomerId != request.Dto.CustomerId)
                return Result.Failure("Selected delivery address does not belong to the selected customer.");

            var orderNoExists = await _context.SalesOrder
                .AnyAsync(o => o.BranchId == request.Dto.BranchId &&
                               o.Id != request.Dto.Id &&
                               o.OrderNo.ToLower() == request.Dto.OrderNo.Trim().ToLower() &&
                               !o.IsDelete, ct);
            if (orderNoExists)
                return Result.Failure("A sales order with this order number already exists for the branch.");

            var previousRemark = order.Remarks;
            order.BranchId = request.Dto.BranchId;
            order.PlantId = request.Dto.PlantId;
            order.OrderNo = request.Dto.OrderNo.Trim().ToUpper();
            order.CustomerId = request.Dto.CustomerId;
            order.ShipToAddressId = request.Dto.ShipToAddressId;
            order.CustomerPONo = string.IsNullOrWhiteSpace(request.Dto.CustomerPONo) ? null : request.Dto.CustomerPONo.Trim();
            order.CustomerPODate = request.Dto.CustomerPODate;
            order.PaymentTerms = string.IsNullOrWhiteSpace(request.Dto.PaymentTerms) ? null : request.Dto.PaymentTerms.Trim();
            order.DeliveryTerms = string.IsNullOrWhiteSpace(request.Dto.DeliveryTerms) ? null : request.Dto.DeliveryTerms.Trim();
            order.TolerancePercent = request.Dto.TolerancePercent;
            order.SubTotal = request.Dto.SubTotal;
            order.TaxAmount = request.Dto.TaxAmount;
            order.GrandTotal = request.Dto.GrandTotal;
            order.OrderDate = request.Dto.OrderDate;
            order.RequiredDeliveryDate = request.Dto.RequiredDeliveryDate;
            if (request.Dto.StatusId > 0) order.StatusId = request.Dto.StatusId;
            order.Remarks = string.IsNullOrWhiteSpace(request.Dto.Remarks) ? null : request.Dto.Remarks.Trim();
            order.IsActive = request.Dto.IsActive;
            order.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            order.UpdatedOn = DateTime.Now;

            // Sync items if provided
            if (request.Dto.Items != null && request.Dto.Items.Any())
            {
                var existingItems = await _context.SalesOrderItem
                    .Where(i => i.SalesOrderId == order.Id && !i.IsDelete)
                    .ToListAsync(ct);

                var updatedItemIds = request.Dto.Items.Where(i => i.Id > 0).Select(i => i.Id).ToList();

                // Soft-delete items no longer present
                var removedItemIds = existingItems.Where(i => !updatedItemIds.Contains(i.Id)).Select(i => i.Id).ToList();
                if (removedItemIds.Any())
                {
                    var hasApprovedLineReviews = await _context.TechnicalFeasibilityReview.AsNoTracking()
                        .Where(tr => removedItemIds.Contains(tr.SalesOrderItemId) && !tr.IsDelete && tr.IsActive && approvedReviewStatusIds.Contains(tr.StatusId))
                        .AnyAsync(ct);
                    if (hasApprovedLineReviews)
                        return Result.Failure("Cannot remove order line(s) that already have approved technical reviews.");

                    // Soft-delete pending reviews for removed lines so they disappear from technical review queue
                    var pendingLineReviews = await _context.TechnicalFeasibilityReview
                        .Where(r => removedItemIds.Contains(r.SalesOrderItemId) && !r.IsDelete)
                        .ToListAsync(ct);
                    foreach (var rev in pendingLineReviews)
                    {
                        rev.IsDelete = true;
                        rev.IsActive = false;
                        rev.UpdatedBy = order.UpdatedBy;
                        rev.UpdatedOn = DateTime.Now;
                    }

                    foreach (var item in existingItems.Where(i => removedItemIds.Contains(i.Id)))
                    {
                        item.IsDelete = true;
                        item.IsActive = false;
                        item.UpdatedBy = order.UpdatedBy;
                        item.UpdatedOn = DateTime.Now;
                    }
                }

                foreach (var itemDto in request.Dto.Items)
                {
                    if (itemDto.Id > 0)
                    {
                        var item = existingItems.FirstOrDefault(i => i.Id == itemDto.Id);
                        if (item != null)
                        {
                            item.LineNo = itemDto.LineNo;
                            item.ItemId = itemDto.ItemId;
                            item.ProfileId = itemDto.ProfileId > 0 ? itemDto.ProfileId : null;
                            item.AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null;
                            item.TemperId = itemDto.TemperId > 0 ? itemDto.TemperId : null;
                            item.FinishMasterId = itemDto.FinishMasterId > 0 ? itemDto.FinishMasterId : null;
                            item.RequiredLengthMm = itemDto.RequiredLengthMm;
                            item.OrderQuantity = itemDto.OrderQuantity;
                            item.UomId = itemDto.UomId;
                            item.CustomerSpecification = string.IsNullOrWhiteSpace(itemDto.CustomerSpecification) ? null : itemDto.CustomerSpecification.Trim();
                            item.Remarks = string.IsNullOrWhiteSpace(itemDto.Remarks) ? null : itemDto.Remarks.Trim();
                            if (itemDto.StatusId > 0) item.StatusId = itemDto.StatusId;
                            item.DrawingRevision = string.IsNullOrWhiteSpace(itemDto.DrawingRevision) ? null : itemDto.DrawingRevision.Trim();
                            item.DrawingDocumentPath = string.IsNullOrWhiteSpace(itemDto.DrawingDocumentPath) ? null : itemDto.DrawingDocumentPath.Trim();
                            item.PieceCount = itemDto.PieceCount;
                            item.TheoreticalWeightPerPieceKg = itemDto.TheoreticalWeightPerPieceKg;
                            item.TotalWeightKg = itemDto.TotalWeightKg;
                            item.UnitPrice = itemDto.UnitPrice;
                            item.TaxPercent = itemDto.TaxPercent;
                            item.TaxAmount = itemDto.TaxAmount;
                            item.LineTotal = itemDto.LineTotal;
                            item.IsActive = itemDto.IsActive;
                            item.IsDelete = itemDto.IsDelete;
                            item.UpdatedBy = order.UpdatedBy;
                            item.UpdatedOn = DateTime.Now;
                        }
                    }
                    else
                    {
                        var newItem = new SalesOrderItem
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
                            StatusId = itemDto.StatusId > 0 ? itemDto.StatusId : order.StatusId,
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
                            CreatedBy = order.UpdatedBy.GetValueOrDefault(1),
                            CreatedOn = DateTime.Now,
                            UpdatedBy = order.UpdatedBy,
                            UpdatedOn = DateTime.Now
                        };
                        _context.SalesOrderItem.Add(newItem);
                    }
                }
            }

            if (isCancelling)
            {
                var reviewsToCancel = await _context.TechnicalFeasibilityReview
                    .Where(tr => existingOrderLineIds.Contains(tr.SalesOrderItemId) && !tr.IsDelete)
                    .ToListAsync(ct);

                foreach (var r in reviewsToCancel)
                {
                    r.IsDelete = true;
                    r.IsActive = false;
                    r.UpdatedBy = order.UpdatedBy;
                    r.UpdatedOn = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                _context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.SalesOrder,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.SalesOrder,
                order.Id, order.OrderNo, previousRemark, order.Remarks,
                order.BranchId, order.PlantId, order.UpdatedBy ?? 1,
                isCancelling
                    ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection
                    : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General,
                ct);

            return Result.Success("Sales order updated successfully.");
        }, cancellationToken);
    }
}
