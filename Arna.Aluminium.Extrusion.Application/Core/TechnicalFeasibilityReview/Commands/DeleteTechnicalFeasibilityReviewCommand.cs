using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;

public record DeleteTechnicalFeasibilityReviewCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteTechnicalFeasibilityReviewCommandHandler : IRequestHandler<DeleteTechnicalFeasibilityReviewCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteTechnicalFeasibilityReviewCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteTechnicalFeasibilityReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _context.TechnicalFeasibilityReview
            .FirstOrDefaultAsync(r => r.Id == request.Id && !r.IsDelete, cancellationToken);

        if (review == null)
            return Result.Failure("Technical review not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetTechnicalReviewCapabilityAsync(review.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? $"Cannot delete Technical Review '{review.ReviewNo}' because downstream Production Order is no longer Pending.");
        }

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == review.StatusId && !s.IsDelete, cancellationToken);
        if (status != null && status.StatusCode is "TR_PASS" or "PASS" or "APPROVED")
            return Result.Failure($"Cannot delete an approved Technical Review '{review.ReviewNo}'. Approved reviews cannot be deleted.");

        var poExists = await _context.ProductionOrderItem
            .AnyAsync(p => !p.IsDelete && (p.TechnicalFeasibilityReviewId == review.Id || p.SalesOrderItemId == review.SalesOrderItemId), cancellationToken);
        if (poExists)
            return Result.Failure($"Cannot delete Technical Review '{review.ReviewNo}' because a Production Order has already been generated from it.");

        var linkedBps = await _context.DieBluePrints
            .Where(b => b.TechnicalFeasibilityReviewId == review.Id && !b.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var bp in linkedBps)
        {
            var hasPrep = await _context.DiePreparation.AsNoTracking()
                .AnyAsync(p => !p.IsDelete && p.BranchId == bp.BranchId &&
                    ((bp.DieId.HasValue && bp.DieId.Value > 0 && p.DieId == bp.DieId.Value) ||
                     (!string.IsNullOrWhiteSpace(bp.DevelopmentNo) && p.ProofReference == bp.DevelopmentNo)),
                    cancellationToken);
            if (hasPrep)
                return Result.Failure($"Cannot delete Technical Review '{review.ReviewNo}' because linked Die Blueprint '{bp.DevelopmentNo}' already has a Die Preparation record.");
        }

        review.IsDelete = true;
        review.IsActive = false;
        review.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        review.UpdatedOn = DateTime.Now;

        // Cascade soft-delete to still-Pending DieBluePrints linked to this Technical Review
        foreach (var bp in linkedBps)
        {
            bp.IsDelete = true;
            bp.IsActive = false;
            bp.UpdatedBy = review.UpdatedBy;
            bp.UpdatedOn = DateTime.Now;
        }

        // Reset sales order line status back to ITEM_PENDING_TECH_REVIEW
        var orderItem = await _context.SalesOrderItem
            .FirstOrDefaultAsync(i => i.Id == review.SalesOrderItemId && !i.IsDelete, cancellationToken);

        if (orderItem != null)
        {
            var pendingStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "ORDER_ITEM" && (s.StatusCode == "PENDING_REVIEW" || s.StatusCode == "ITEM_PENDING_TECH_REVIEW") && !s.IsDelete, cancellationToken);
            if (pendingStatus != null)
            {
                orderItem.StatusId = pendingStatus.Id;
                orderItem.UpdatedOn = DateTime.Now;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Technical review deleted successfully.");
    }
}
