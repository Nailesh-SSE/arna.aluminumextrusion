using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class CancelProductionOrderCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public CancelProductionOrderCommand(int id, int userId = 1)
    {
        Id = id;
        UserId = userId;
    }
}

public class CancelProductionOrderCommandHandler : IRequestHandler<CancelProductionOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CancelProductionOrderCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(CancelProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrder
            .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDelete, cancellationToken);

        if (order == null)
            return Result.Failure("Production order not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == order.StatusId && !s.IsDelete, cancellationToken);

        if (currentStatus != null && currentStatus.StatusCode == "CANCELLED")
            return Result.Failure($"Production Order '{order.ProductionOrderNo}' is already cancelled.");

        // Check if any material issues have already been posted
        var postedIssue = await _context.MaterialIssue
            .FirstOrDefaultAsync(i => i.ProductionOrderId == order.Id && !i.IsDelete &&
                                     _context.StatusMaster.Where(s => s.StatusCode == "ISSUED" || s.StatusCode == "COMPLETED").Select(s => s.Id).Contains(i.StatusId), cancellationToken);

        if (postedIssue != null)
            return Result.Failure($"Cannot cancel Production Order '{order.ProductionOrderNo}' because materials have already been issued to the shop floor (Issue #{postedIssue.IssueNo}).");

        var cancelPoStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive, cancellationToken);

        if (cancelPoStatus == null)
            return Result.Failure("Status 'CANCELLED' for Production Order is not configured in StatusMaster.");

        order.StatusId = cancelPoStatus.Id;
        order.UpdatedBy = request.UserId > 0 ? request.UserId : 1;
        order.UpdatedOn = DateTime.Now;

        // Cancel draft material issues
        var draftIssues = await _context.MaterialIssue
            .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        var cancelIssueStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_ISSUE" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive, cancellationToken);

        foreach (var issue in draftIssues)
        {
            if (cancelIssueStatus != null)
                issue.StatusId = cancelIssueStatus.Id;
            issue.IsActive = false;
            issue.UpdatedBy = order.UpdatedBy;
            issue.UpdatedOn = DateTime.Now;
        }

        // Cancel linked material requests and reservations
        var requests = await _context.MaterialRequest
            .Where(r => r.ProductionOrderId == order.Id && !r.IsDelete)
            .ToListAsync(cancellationToken);

        var cancelReqStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive, cancellationToken);

        var cancelResStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive, cancellationToken);

        foreach (var req in requests)
        {
            if (cancelReqStatus != null)
                req.StatusId = cancelReqStatus.Id;
            req.UpdatedBy = order.UpdatedBy;
            req.UpdatedOn = DateTime.Now;

            var reqItemIds = await _context.MaterialRequestItem.AsNoTracking()
                .Where(ri => ri.MaterialRequestId == req.Id && !ri.IsDelete)
                .Select(ri => ri.Id)
                .ToListAsync(cancellationToken);

            if (reqItemIds.Any())
            {
                var reservations = await _context.MaterialReservation
                    .Where(r => reqItemIds.Contains(r.MaterialRequestItemId) && !r.IsDelete && r.IsActive)
                    .ToListAsync(cancellationToken);

                foreach (var res in reservations)
                {
                    if (cancelResStatus != null)
                        res.StatusId = cancelResStatus.Id;
                    res.IsActive = false;
                    res.UpdatedBy = order.UpdatedBy;
                    res.UpdatedOn = DateTime.Now;

                    // Release reserved stock in StockBalance
                    var reqItem = await _context.MaterialRequestItem.AsNoTracking()
                        .FirstOrDefaultAsync(m => m.Id == res.MaterialRequestItemId && !m.IsDelete, cancellationToken);

                    if (reqItem != null)
                    {
                        var stock = await _context.StockBalance
                            .FirstOrDefaultAsync(s => s.BranchId == res.BranchId &&
                                                     s.PlantId == res.PlantId &&
                                                     s.WarehouseId == res.WarehouseId &&
                                                     s.ItemId == reqItem.ItemId &&
                                                     (!res.RawMaterialLotId.HasValue || s.RawMaterialLotId == res.RawMaterialLotId.Value) &&
                                                     !s.IsDelete && s.IsActive, cancellationToken);
                        if (stock != null && stock.ReservedQuantity > 0)
                        {
                            stock.ReservedQuantity = Math.Max(0m, stock.ReservedQuantity - res.ReservedQuantity);
                            stock.UpdatedBy = order.UpdatedBy;
                            stock.UpdatedOn = DateTime.Now;
                        }
                    }
                }
            }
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

        return Result.Success($"Production order '{order.ProductionOrderNo}' cancelled and reserved stock released back to warehouse.");
    }
}
