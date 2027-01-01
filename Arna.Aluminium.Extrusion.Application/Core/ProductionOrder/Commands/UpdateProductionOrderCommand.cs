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

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class UpdateProductionOrderCommand : IRequest<Result>
{
    public UpdateProductionOrderDto Dto { get; set; } = new();

    public UpdateProductionOrderCommand() { }
    public UpdateProductionOrderCommand(UpdateProductionOrderDto dto) => Dto = dto;
}

public class UpdateProductionOrderCommandHandler : IRequestHandler<UpdateProductionOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService? _statusLookup;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public UpdateProductionOrderCommandHandler(IApplicationDbContext context, IStatusLookupService? statusLookup = null, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _statusLookup = statusLookup;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateProductionOrderCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var order = await _context.ProductionOrder
                .FirstOrDefaultAsync(p => p.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || p.BranchId == request.Dto.BranchId) && !p.IsDelete, ct);

            if (order == null)
                return Result.Failure("Production order not found.");

            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected plant does not belong to the selected branch.");

            if (_guardService != null)
            {
                var cap = await _guardService.GetProductionOrderCapabilityAsync(order.Id, ct);
                if (!cap.CanEdit)
                    return Result.Failure(cap.ActionLockReason ?? $"Cannot edit Production Order '{order.ProductionOrderNo}'.");
            }

            var currentStatus = await _context.StatusMaster
                .FirstOrDefaultAsync(s => s.Id == order.StatusId && !s.IsDelete, ct);
            if (currentStatus != null && currentStatus.StatusCode != "DRAFT" && currentStatus.StatusCode != "PENDING")
            {
                if (currentStatus.StatusCode == "COMPLETED" || currentStatus.StatusCode == "CANCELLED")
                    return Result.Failure("Cannot edit a production order that has already been completed or cancelled.");

                return Result.Failure($"Cannot edit a production order with status '{currentStatus.StatusName}'. Only DRAFT production orders can be edited.");
            }

            var exists = await _context.ProductionOrder
                .AnyAsync(p => p.Id != request.Dto.Id &&
                               p.BranchId == request.Dto.BranchId &&
                               p.ProductionOrderNo.ToLower() == request.Dto.ProductionOrderNo.Trim().ToLower() &&
                               !p.IsDelete, ct);

            if (exists)
                return Result.Failure("Another production order with this number already exists.");

            if (request.Dto.StatusId != order.StatusId)
            {
                var targetStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.Id == request.Dto.StatusId && !s.IsDelete)
                    .Select(s => new { s.StatusCode, s.StatusName })
                    .FirstOrDefaultAsync(ct);
                if (targetStatus?.StatusCode is "RELEASED" or "IN_PROGRESS" or "COMPLETED" or "CLOSED" or "CANCELLED")
                    return Result.Failure($"Production Order status cannot be manually changed to '{targetStatus.StatusName}'. Use the Release or Cancel action.");
            }

            var previousRemark = order.Remarks;
            order.BranchId = request.Dto.BranchId;
            order.PlantId = request.Dto.PlantId;
            order.ProductionOrderNo = request.Dto.ProductionOrderNo.Trim().ToUpper();
            order.SalesOrderId = request.Dto.SalesOrderId > 0 ? request.Dto.SalesOrderId : null;
            order.OrderType = string.IsNullOrWhiteSpace(request.Dto.OrderType) ? "MAKE_TO_ORDER" : request.Dto.OrderType.Trim();
            order.PlannedStartDateTime = request.Dto.PlannedStartDateTime;
            order.PlannedFinishDateTime = request.Dto.PlannedFinishDateTime;
            order.StatusId = request.Dto.StatusId;
            order.ReleasedByUserId = request.Dto.ReleasedByUserId > 0 ? request.Dto.ReleasedByUserId : null;
            order.ReleasedOn = request.Dto.ReleasedOn;
            order.Remarks = string.IsNullOrWhiteSpace(request.Dto.Remarks) ? null : request.Dto.Remarks.Trim();
            order.IsActive = request.Dto.IsActive;
            order.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            order.UpdatedOn = DateTime.Now;

            // Process line items
            var existingItems = await _context.ProductionOrderItem
                .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete)
                .ToListAsync(ct);

            int maxLineNo = existingItems.Any() ? existingItems.Max(i => i.LineNo) : 0;

            foreach (var itemDto in request.Dto.Items)
            {
                if (itemDto.Id > 0)
                {
                    var existing = existingItems.FirstOrDefault(i => i.Id == itemDto.Id);
                    if (existing != null)
                    {
                        if (itemDto.IsDelete)
                        {
                            existing.IsDelete = true;
                            existing.IsActive = false;
                        }
                        else
                        {
                            existing.SalesOrderItemId = itemDto.SalesOrderItemId > 0 ? itemDto.SalesOrderItemId : null;
                            existing.ItemId = itemDto.ItemId;
                            existing.ProfileId = itemDto.ProfileId > 0 ? itemDto.ProfileId : null;
                            existing.AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null;
                            existing.TemperId = itemDto.TemperId > 0 ? itemDto.TemperId : null;
                            existing.RequiredLengthMm = itemDto.RequiredLengthMm;
                            existing.PlannedQuantity = itemDto.PlannedQuantity;
                            existing.UomId = itemDto.UomId;
                            existing.Remarks = itemDto.Remarks?.Trim();
                            existing.DrawingRevision = itemDto.DrawingRevision?.Trim();
                            existing.ProfileRevisionNo = itemDto.ProfileRevisionNo;
                            existing.BOMId = itemDto.BOMId > 0 ? itemDto.BOMId : null;
                            existing.ProcessRouteId = itemDto.ProcessRouteId;
                            existing.TechnicalFeasibilityReviewId = itemDto.TechnicalFeasibilityReviewId > 0 ? itemDto.TechnicalFeasibilityReviewId : null;
                            existing.DieId = itemDto.DieId > 0 ? itemDto.DieId : null;
                            existing.FinishMasterId = itemDto.FinishMasterId > 0 ? itemDto.FinishMasterId : null;
                            existing.IsActive = itemDto.IsActive;
                        }
                        existing.UpdatedBy = order.UpdatedBy;
                        existing.UpdatedOn = DateTime.Now;
                    }
                }
                else if (!itemDto.IsDelete)
                {
                    var newLine = new ProductionOrderItem
                    {
                        ProductionOrderId = order.Id,
                        LineNo = ++maxLineNo,
                        SalesOrderItemId = itemDto.SalesOrderItemId > 0 ? itemDto.SalesOrderItemId : null,
                        ItemId = itemDto.ItemId,
                        ProfileId = itemDto.ProfileId > 0 ? itemDto.ProfileId : null,
                        AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                        TemperId = itemDto.TemperId > 0 ? itemDto.TemperId : null,
                        RequiredLengthMm = itemDto.RequiredLengthMm,
                        PlannedQuantity = itemDto.PlannedQuantity,
                        UomId = itemDto.UomId,
                        Remarks = itemDto.Remarks?.Trim(),
                        DrawingRevision = itemDto.DrawingRevision?.Trim(),
                        ProfileRevisionNo = itemDto.ProfileRevisionNo,
                        BOMId = itemDto.BOMId > 0 ? itemDto.BOMId : null,
                        ProcessRouteId = itemDto.ProcessRouteId,
                        TechnicalFeasibilityReviewId = itemDto.TechnicalFeasibilityReviewId > 0 ? itemDto.TechnicalFeasibilityReviewId : null,
                        DieId = itemDto.DieId > 0 ? itemDto.DieId : null,
                        FinishMasterId = itemDto.FinishMasterId > 0 ? itemDto.FinishMasterId : null,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = order.UpdatedBy ?? 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = order.UpdatedBy ?? 1,
                        UpdatedOn = DateTime.Now
                    };
                    _context.ProductionOrderItem.Add(newLine);
                }
            }

            await _context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                _context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.ProductionOrder,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionOrder,
                order.Id, order.ProductionOrderNo, previousRemark, order.Remarks,
                order.BranchId, order.PlantId, order.UpdatedBy ?? 1,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, ct);

            if (order.IsActive)
            {
                await ProductionOrderMaterialHelper.EnsurePendingMaterialRequestAndReservationAsync(
                    _context, _statusLookup, order, order.UpdatedBy ?? 1, ct, _docNoGenerator);
            }

            return Result.Success("Production order updated successfully.");
        }, cancellationToken);
    }
}

