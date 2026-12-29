using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public record DeleteMaterialIssueCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteMaterialIssueCommandHandler : IRequestHandler<DeleteMaterialIssueCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public DeleteMaterialIssueCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(DeleteMaterialIssueCommand request, CancellationToken cancellationToken)
    {
        var issue = await _context.MaterialIssue
            .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, cancellationToken);

        if (issue == null)
            return Result.Failure("Material issue not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetMaterialIssueCapabilityAsync(issue.Id, cancellationToken);
            if (!cap.CanDelete) return Result.Failure(cap.ActionLockReason ?? "Material issue cannot be deleted.");
        }

        var status = await _context.StatusMaster
            .FirstOrDefaultAsync(s => s.Id == issue.StatusId && !s.IsDelete, cancellationToken);

        if (status != null && status.StatusCode is "COMPLETED" or "ISSUED" or "POSTED" or "CANCELLED")
            return Result.Failure($"Cannot delete a material issue in '{status.StatusName}' status.");

        issue.IsDelete = true;
        issue.IsActive = false;
        issue.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        issue.UpdatedOn = DateTime.Now;

        var items = await _context.MaterialIssueItem
            .Where(i => i.MaterialIssueId == issue.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.IsDelete = true;
            item.IsActive = false;
            item.UpdatedBy = issue.UpdatedBy;
            item.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Material issue deleted successfully.");
    }
}

