using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public record DeleteProductionOrderCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteProductionOrderCommandHandler : IRequestHandler<DeleteProductionOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteProductionOrderCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrder
            .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDelete, cancellationToken);

        if (order == null)
            return Result.Failure("Production order not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetProductionOrderCapabilityAsync(order.Id, cancellationToken);
            if (!cap.CanDelete)
                return Result.Failure(cap.ActionLockReason ?? $"Cannot delete Production Order '{order.ProductionOrderNo}'.");
        }

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == order.StatusId && !s.IsDelete, cancellationToken);
        if (status != null && status.StatusCode is "RELEASED" or "IN_PROGRESS" or "COMPLETED" or "CLOSED" or "CANCELLED" or "PO_CANCELLED")
            return Result.Failure($"Cannot delete Production Order '{order.ProductionOrderNo}' because it is in '{status.StatusName}' status.");

        var requests = await _context.MaterialRequest
            .Where(r => r.ProductionOrderId == request.Id && !r.IsDelete)
            .ToListAsync(cancellationToken);
        if (requests.Count > 0)
        {
            var reqStatusIds = requests.Select(r => r.StatusId).Distinct().ToList();
            var reqStatusCodes = await _context.StatusMaster.AsNoTracking()
                .Where(s => reqStatusIds.Contains(s.Id))
                .Select(s => s.StatusCode)
                .ToListAsync(cancellationToken);
            if (reqStatusCodes.Any(c => !string.Equals(c, "PENDING", StringComparison.OrdinalIgnoreCase) && !string.Equals(c, "DRAFT", StringComparison.OrdinalIgnoreCase)))
                return Result.Failure("Cannot delete production order because material requests have already moved past Pending.");

            var reqIds = requests.Select(r => r.Id).ToList();
            var reqItems = await _context.MaterialRequestItem
                .Where(ri => reqIds.Contains(ri.MaterialRequestId) && !ri.IsDelete)
                .ToListAsync(cancellationToken);
            var reqItemIds = reqItems.Select(ri => ri.Id).ToList();
            var reservations = reqItemIds.Count > 0
                ? await _context.MaterialReservation.Where(mr => reqItemIds.Contains(mr.MaterialRequestItemId) && !mr.IsDelete).ToListAsync(cancellationToken)
                : new List<Domain.Entities.Core.MaterialReservation>();

            if (reservations.Any(r => r.ReservedQuantity > 0))
                return Result.Failure("Cannot delete production order because active stock reservations exist.");

            foreach (var res in reservations) { res.IsDelete = true; res.IsActive = false; res.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1; res.UpdatedOn = DateTime.UtcNow; }
            foreach (var ri in reqItems) { ri.IsDelete = true; ri.IsActive = false; ri.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1; ri.UpdatedOn = DateTime.UtcNow; }
            foreach (var mr in requests) { mr.IsDelete = true; mr.IsActive = false; mr.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1; mr.UpdatedOn = DateTime.UtcNow; }
        }

        var hasIssues = await _context.MaterialIssue
            .AnyAsync(i => i.ProductionOrderId == request.Id && !i.IsDelete, cancellationToken);
        if (hasIssues)
            return Result.Failure("Cannot delete production order because material issues have been made against it.");

        order.IsDelete = true;
        order.IsActive = false;
        order.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        order.UpdatedOn = DateTime.Now;

        var items = await _context.ProductionOrderItem
            .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.IsDelete = true;
            item.IsActive = false;
            item.UpdatedBy = order.UpdatedBy;
            item.UpdatedOn = DateTime.Now;
        }

        // Restore parent SalesOrder status back to CONFIRMED if no other active production orders exist
        if (order.SalesOrderId.HasValue && order.SalesOrderId.Value > 0)
        {
            var otherActivePoExists = await _context.ProductionOrder.AsNoTracking()
                .AnyAsync(p => p.SalesOrderId == order.SalesOrderId.Value && p.Id != order.Id && !p.IsDelete &&
                               _context.StatusMaster.Where(s => s.StatusCode != "CANCELLED").Select(s => s.Id).Contains(p.StatusId), cancellationToken);

            if (!otherActivePoExists)
            {
                var salesOrder = await _context.SalesOrder
                    .FirstOrDefaultAsync(so => so.Id == order.SalesOrderId.Value && !so.IsDelete, cancellationToken);
                if (salesOrder != null)
                {
                    var confirmedStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "SALES_ORDER" && s.StatusCode == "CONFIRMED" && (s.BranchId == salesOrder.BranchId || s.BranchId <= 0) && !s.IsDelete && s.IsActive, cancellationToken);
                    if (confirmedStatus != null)
                    {
                        salesOrder.StatusId = confirmedStatus.Id;
                        salesOrder.UpdatedBy = order.UpdatedBy;
                        salesOrder.UpdatedOn = DateTime.Now;
                    }
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Production order deleted successfully.");
    }
}

