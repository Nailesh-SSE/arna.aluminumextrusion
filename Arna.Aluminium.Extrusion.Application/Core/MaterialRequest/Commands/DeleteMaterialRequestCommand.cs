using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public record DeleteMaterialRequestCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteMaterialRequestCommandHandler : IRequestHandler<DeleteMaterialRequestCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteMaterialRequestCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteMaterialRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MaterialRequest
            .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Material request not found.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.StatusId && !s.IsDelete, cancellationToken);

        if (status != null && status.StatusCode is "APPROVED" or "COMPLETED" or "ISSUED" or "CANCELLED")
            return Result.Failure($"Cannot delete Material Request '{entity.RequestNo}' because it is in '{status.StatusName}' status.");

        var reqItemIds = await _context.MaterialRequestItem
            .Where(i => i.MaterialRequestId == entity.Id && !i.IsDelete)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);

        var reservations = await _context.MaterialReservation
            .Where(r => reqItemIds.Contains(r.MaterialRequestItemId) && !r.IsDelete)
            .ToListAsync(cancellationToken);

        if (reservations.Any(r => r.ReservedQuantity > 0m))
            return Result.Failure($"Cannot delete Material Request '{entity.RequestNo}' because active stock reservations exist for it. Please release/cancel the reservations first.");

        var issues = await _context.MaterialIssue
            .Where(i => i.MaterialRequestId == request.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        if (issues.Count > 0)
        {
            var issStatusIds = issues.Select(i => i.StatusId).Distinct().ToList();
            var issCodes = await _context.StatusMaster.AsNoTracking()
                .Where(s => issStatusIds.Contains(s.Id))
                .Select(s => s.StatusCode)
                .ToListAsync(cancellationToken);
            if (issCodes.Any(c => !string.Equals(c, "PENDING", StringComparison.OrdinalIgnoreCase) && !string.Equals(c, "DRAFT", StringComparison.OrdinalIgnoreCase)))
                return Result.Failure("Cannot delete material request because non-pending material issues exist against it.");

            var issIds = issues.Select(i => i.Id).ToList();
            var issItems = await _context.MaterialIssueItem.Where(ii => issIds.Contains(ii.MaterialIssueId) && !ii.IsDelete).ToListAsync(cancellationToken);
            foreach (var ii in issItems) { ii.IsDelete = true; ii.IsActive = false; ii.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1; ii.UpdatedOn = DateTime.UtcNow; }
            foreach (var iss in issues) { iss.IsDelete = true; iss.IsActive = false; iss.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1; iss.UpdatedOn = DateTime.UtcNow; }
        }

        foreach (var res in reservations)
        {
            res.IsDelete = true;
            res.IsActive = false;
            res.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
            res.UpdatedOn = DateTime.UtcNow;
        }

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        var items = await _context.MaterialRequestItem
            .Where(i => i.MaterialRequestId == entity.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.IsDelete = true;
            item.IsActive = false;
            item.UpdatedBy = entity.UpdatedBy;
            item.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Material request deleted successfully.");
    }
}

