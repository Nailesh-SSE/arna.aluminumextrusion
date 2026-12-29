using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class CancelMaterialRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public CancelMaterialRequestCommand(int id, int userId = 1)
    {
        Id = id;
        UserId = userId;
    }
}

public class CancelMaterialRequestCommandHandler : IRequestHandler<CancelMaterialRequestCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CancelMaterialRequestCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(CancelMaterialRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MaterialRequest
            .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Material request not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.StatusId && !s.IsDelete, cancellationToken);

        if (currentStatus != null && currentStatus.StatusCode == "CANCELLED")
            return Result.Failure($"Material Request '{entity.RequestNo}' is already cancelled.");

        // Check if any material issue has already been posted
        var postedIssue = await _context.MaterialIssue
            .FirstOrDefaultAsync(i => i.MaterialRequestId == entity.Id && !i.IsDelete &&
                                     _context.StatusMaster.Where(s => s.StatusCode == "ISSUED" || s.StatusCode == "COMPLETED").Select(s => s.Id).Contains(i.StatusId), cancellationToken);

        if (postedIssue != null)
            return Result.Failure($"Cannot cancel Material Request '{entity.RequestNo}' because Issue memo '{postedIssue.IssueNo}' has already been posted to the shop floor.");

        var cancelReqStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive)
            .OrderByDescending(s => s.BranchId == entity.BranchId)
            .FirstOrDefaultAsync(cancellationToken);

        if (cancelReqStatus == null)
            return Result.Failure("Status 'CANCELLED' for Material Request is not configured in StatusMaster.");

        entity.StatusId = cancelReqStatus.Id;
        entity.UpdatedBy = request.UserId > 0 ? request.UserId : 1;
        entity.UpdatedOn = DateTime.Now;

        // Cancel any draft material issues
        var draftIssues = await _context.MaterialIssue
            .Where(i => i.MaterialRequestId == entity.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        var cancelIssueStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "MATERIAL_ISSUE" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive)
            .OrderByDescending(s => s.BranchId == entity.BranchId)
            .FirstOrDefaultAsync(cancellationToken);

        foreach (var issue in draftIssues)
        {
            if (cancelIssueStatus != null)
                issue.StatusId = cancelIssueStatus.Id;
            issue.IsActive = false;
            issue.UpdatedBy = entity.UpdatedBy;
            issue.UpdatedOn = DateTime.Now;
        }

        // Cancel all associated reservations and release reserved stock
        var reqItemIds = await _context.MaterialRequestItem.AsNoTracking()
            .Where(ri => ri.MaterialRequestId == entity.Id && !ri.IsDelete)
            .Select(ri => ri.Id)
            .ToListAsync(cancellationToken);

        if (reqItemIds.Any())
        {
            var reservations = await _context.MaterialReservation
                .Where(r => reqItemIds.Contains(r.MaterialRequestItemId) && !r.IsDelete && r.IsActive)
                .ToListAsync(cancellationToken);

            var cancelResStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "CANCELLED" && !s.IsDelete && s.IsActive)
                .OrderByDescending(s => s.BranchId == entity.BranchId)
                .FirstOrDefaultAsync(cancellationToken);

            foreach (var res in reservations)
            {
                if (cancelResStatus != null)
                    res.StatusId = cancelResStatus.Id;
                res.IsActive = false;
                res.UpdatedBy = entity.UpdatedBy;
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
                        stock.UpdatedBy = entity.UpdatedBy;
                        stock.UpdatedOn = DateTime.Now;
                    }
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success($"Material Request '{entity.RequestNo}' cancelled and reserved stock released back to warehouse.");
    }
}
