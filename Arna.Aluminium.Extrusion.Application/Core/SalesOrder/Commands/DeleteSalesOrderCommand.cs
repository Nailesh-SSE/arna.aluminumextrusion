using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;

public record DeleteSalesOrderCommand(int Id, int BranchId = 0, int DeletedBy = 1) : IRequest<Result>;

public class DeleteSalesOrderCommandHandler : IRequestHandler<DeleteSalesOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteSalesOrderCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteSalesOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrder
            .FirstOrDefaultAsync(o => o.Id == request.Id && (request.BranchId <= 0 || o.BranchId == request.BranchId) && !o.IsDelete, cancellationToken);

        if (order == null)
            return Result.Failure("Sales order not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetSalesOrderCapabilityAsync(order.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? $"Cannot delete Sales Order '{order.OrderNo}' because downstream stage is no longer Pending.");
        }

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == order.StatusId && !s.IsDelete, cancellationToken);
        if (status != null && status.StatusCode is "IN_PRODUCTION" or "COMPLETED" or "CANCELLED" or "SO_CANCELLED")
            return Result.Failure($"Cannot delete Sales Order '{order.OrderNo}' because it is in '{status.StatusName}' status.");

        var cancelledPoStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "PRODUCTION_ORDER" && (s.StatusCode == "CANCELLED" || s.StatusCode == "PO_CANCELLED") && !s.IsDelete)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var activePoExists = await _context.ProductionOrder.AsNoTracking()
            .Where(p => p.SalesOrderId == order.Id && !p.IsDelete && !cancelledPoStatusIds.Contains(p.StatusId))
            .AnyAsync(cancellationToken);
        if (activePoExists)
            return Result.Failure($"Cannot delete Sales Order '{order.OrderNo}' because active Production Orders have already been generated for it.");

        // Check if any order item has an approved technical review (next stage approval)
        var orderItemIds = await _context.SalesOrderItem
            .Where(i => i.SalesOrderId == order.Id && !i.IsDelete)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);

        var approvedReviewStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "TECHNICAL_REVIEW" && (s.StatusCode == "PASS" || s.StatusCode == "TR_PASS" || s.StatusCode == "APPROVED") && !s.IsDelete)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var hasApprovedReviews = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(tr => orderItemIds.Contains(tr.SalesOrderItemId) && !tr.IsDelete && tr.IsActive && approvedReviewStatusIds.Contains(tr.StatusId))
            .AnyAsync(cancellationToken);

        if (hasApprovedReviews)
            return Result.Failure($"Cannot delete Sales Order '{order.OrderNo}' because engineering technical review has already been approved for its order lines.");

        // Soft-delete any pending/unapproved technical reviews (and unstarted pending blueprints) so they disappear from the next stage
        var pendingReviews = await _context.TechnicalFeasibilityReview
            .Where(r => orderItemIds.Contains(r.SalesOrderItemId) && !r.IsDelete)
            .ToListAsync(cancellationToken);

        var pendingReviewIds = pendingReviews.Select(r => r.Id).ToList();
        var linkedBlueprints = pendingReviewIds.Count == 0
            ? new System.Collections.Generic.List<Domain.Entities.Core.DieBluePrints>()
            : await _context.DieBluePrints
                .Where(b => pendingReviewIds.Contains(b.TechnicalFeasibilityReviewId) && !b.IsDelete)
                .ToListAsync(cancellationToken);

        foreach (var bp in linkedBlueprints)
        {
            var hasPrep = await _context.DiePreparation.AsNoTracking()
                .AnyAsync(p => !p.IsDelete && p.BranchId == bp.BranchId &&
                    ((bp.DieId.HasValue && bp.DieId.Value > 0 && p.DieId == bp.DieId.Value) ||
                     (!string.IsNullOrWhiteSpace(bp.DevelopmentNo) && p.ProofReference == bp.DevelopmentNo)),
                    cancellationToken);
            if (hasPrep)
                return Result.Failure($"Cannot delete Sales Order '{order.OrderNo}' because Die Blueprint '{bp.DevelopmentNo}' already has a Die Preparation record.");
        }

        order.IsDelete = true;
        order.IsActive = false;
        order.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        order.UpdatedOn = DateTime.Now;

        var items = await _context.SalesOrderItem
            .Where(i => i.SalesOrderId == order.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.IsDelete = true;
            item.IsActive = false;
            item.UpdatedBy = order.UpdatedBy;
            item.UpdatedOn = DateTime.Now;
        }

        foreach (var bp in linkedBlueprints)
        {
            bp.IsDelete = true;
            bp.IsActive = false;
            bp.UpdatedBy = order.UpdatedBy;
            bp.UpdatedOn = DateTime.Now;
        }

        foreach (var rev in pendingReviews)
        {
            rev.IsDelete = true;
            rev.IsActive = false;
            rev.UpdatedBy = order.UpdatedBy;
            rev.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Sales order deleted successfully.");
    }
}
