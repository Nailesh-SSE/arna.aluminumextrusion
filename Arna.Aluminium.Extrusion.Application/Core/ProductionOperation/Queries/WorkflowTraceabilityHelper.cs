using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;

internal static class WorkflowTraceabilityHelper
{
    public static bool IsWithinBranchAndPlantScope(int entityBranchId, int entityPlantId, int scopeBranchId, IReadOnlyCollection<int>? allowedPlantIds)
    {
        if (scopeBranchId > 0 && entityBranchId != scopeBranchId)
            return false;
        if (allowedPlantIds != null && allowedPlantIds.Count > 0 && !allowedPlantIds.Contains(entityPlantId))
            return false;
        return true;
    }

    public static async Task<bool> CanUserAccessOperationAsync(
        IApplicationDbContext context,
        int operationId,
        int createdBy,
        int? filterByUserId,
        CancellationToken cancellationToken)
    {
        if (filterByUserId is not int uid || uid <= 0)
            return true;
        if (createdBy == uid)
            return true;

        return await context.ProductionOperationOperator.AsNoTracking()
                   .AnyAsync(op => !op.IsDelete && op.ProductionOperationId == operationId && op.UserId == uid, cancellationToken)
               || await context.JobCardWorker.AsNoTracking()
                   .AnyAsync(w => !w.IsDelete && w.ProductionOperationId == operationId && w.UserId == uid, cancellationToken);
    }
    public static async Task<(string JobCardNo, string ProfileName, string AlloyCode)> ResolveTraceabilityAsync(
        IApplicationDbContext context,
        ProductionOrderItem? poi,
        CancellationToken cancellationToken)
    {
        if (poi == null)
            return (string.Empty, string.Empty, string.Empty);

        var jobCardNo = await context.JobCard.AsNoTracking()
            .Where(j => j.ProductionOrderId == poi.ProductionOrderId && !j.IsDelete)
            .OrderByDescending(j => j.Id)
            .Select(j => j.JobCardNo)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        var profile = poi.ProfileId > 0
            ? await context.ProfileMaster.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == poi.ProfileId.Value && !p.IsDelete, cancellationToken)
            : null;

        int? alloyId = poi.AlloyId ?? profile?.AlloyId;
        var alloyCode = alloyId.HasValue
            ? await context.Alloy.AsNoTracking()
                .Where(a => a.Id == alloyId.Value && !a.IsDelete)
                .Select(a => a.AlloyCode)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        return (jobCardNo, profile?.ProfileName ?? string.Empty, alloyCode);
    }

    public static async Task<int?> ResolveStageOperationIdAsync(
        IApplicationDbContext context,
        int productionOrderId,
        string codeKeyword,
        string nameKeyword,
        string? altNameKeyword,
        int fallbackOperationId,
        CancellationToken cancellationToken)
    {
        var opId = await context.ProductionOperation.AsNoTracking()
            .Join(context.ProductionOrderItem.AsNoTracking(), o => o.ProductionOrderItemId, i => i.Id, (o, i) => new { o, i })
            .Join(context.ProcessMaster.AsNoTracking(), x => x.o.ProcessId, pm => pm.Id, (x, pm) => new { x.o, x.i, pm })
            .Where(x => x.i.ProductionOrderId == productionOrderId && !x.o.IsDelete && x.o.IsActive && !x.i.IsDelete
                && (x.pm.ProcessCode.Contains(codeKeyword)
                    || x.pm.ProcessName.Contains(nameKeyword)
                    || (altNameKeyword != null && x.pm.ProcessName.Contains(altNameKeyword))))
            .OrderBy(x => x.o.SequenceNo)
            .Select(x => (int?)x.o.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return opId ?? fallbackOperationId;
    }
}
