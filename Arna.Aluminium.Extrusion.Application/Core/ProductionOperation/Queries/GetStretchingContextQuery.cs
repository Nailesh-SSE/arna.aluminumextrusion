using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;

public record GetStretchingContextQuery(int ExtrusionRunId, int? ExcludeStretchingId = null, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null, int? FilterByUserId = null) : IRequest<StretchingContextDto?>;

public class GetStretchingContextQueryHandler : IRequestHandler<GetStretchingContextQuery, StretchingContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetStretchingContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<StretchingContextDto?> Handle(GetStretchingContextQuery request, CancellationToken cancellationToken)
    {
        var run = await _context.ExtrusionRun.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.ExtrusionRunId && !r.IsDelete, cancellationToken);
        if (run == null) return null;
        if (!WorkflowTraceabilityHelper.IsWithinBranchAndPlantScope(run.BranchId, run.PlantId, request.ScopeBranchId, request.AllowedPlantIds))
            return null;
        if (request.FilterByUserId is int uid && uid > 0 && run.OperatorUserId != uid && run.SupervisorUserId != uid && run.CreatedBy != uid)
            return null;

        var op = await _context.ProductionOperation.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == run.ProductionOperationId && !o.IsDelete, cancellationToken);
        var poi = op != null
            ? await _context.ProductionOrderItem.AsNoTracking().FirstOrDefaultAsync(i => i.Id == op.ProductionOrderItemId && !i.IsDelete, cancellationToken)
            : null;

        int? stretchingOpId = poi != null
            ? await WorkflowTraceabilityHelper.ResolveStageOperationIdAsync(_context, poi.ProductionOrderId, "STRETCH", "Stretch", null, run.ProductionOperationId, cancellationToken)
            : run.ProductionOperationId;

        var (jobCardNo, profileName, alloyCode) = await WorkflowTraceabilityHelper.ResolveTraceabilityAsync(_context, poi, cancellationToken);

        var coolingLogs = await _context.CoolingLog.AsNoTracking()
            .Where(c => c.ExtrusionRunId == run.Id && !c.IsDelete)
            .ToListAsync(cancellationToken);

        decimal totalCooled = coolingLogs.Sum(c => c.CooledWeight ?? 0m);
        if (totalCooled <= 0m && coolingLogs.Any(c => c.EndTime.HasValue))
        {
            totalCooled = await _context.ExtrusionRunItem.AsNoTracking()
                .Where(ei => ei.ExtrusionRunId == run.Id && !ei.IsDelete)
                .SumAsync(ei => ei.OutputWeight ?? 0m, cancellationToken);
        }

        var coolingOpIds = coolingLogs.Select(c => c.ProductionOperationId).Distinct().ToList();
        decimal rejected = coolingOpIds.Count == 0
            ? 0m
            : await _context.ProductionRejection.AsNoTracking()
                .Where(r => coolingOpIds.Contains(r.ProductionOperationId) && !r.IsDelete)
                .SumAsync(r => r.RejectedWeight, cancellationToken);

        decimal alreadyStretched = await _context.StretchingLog.AsNoTracking()
            .Where(s => s.ExtrusionRunId == run.Id && !s.IsDelete && (!request.ExcludeStretchingId.HasValue || s.Id != request.ExcludeStretchingId.Value))
            .SumAsync(s => s.InputWeight ?? 0m, cancellationToken);

        return new StretchingContextDto
        {
            ExtrusionRunId = run.Id,
            RunNo = run.RunNo,
            StretchingOperationId = stretchingOpId,
            CoolingLogSummary = coolingLogs.Count > 0 ? $"{coolingLogs.Count} Cooling Log(s)" : "None",
            JobCardNo = jobCardNo,
            ProfileName = profileName,
            AlloyCode = alloyCode,
            TotalCooledWeight = totalCooled,
            RejectedWeight = rejected,
            AlreadyStretchedWeight = alreadyStretched,
            RemainingWeight = Math.Max(0m, totalCooled - rejected - alreadyStretched)
        };
    }
}
