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

public record GetCoolingContextQuery(int ExtrusionRunId, int? ExcludeCoolingId = null, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null, int? FilterByUserId = null) : IRequest<CoolingContextDto?>;

public class GetCoolingContextQueryHandler : IRequestHandler<GetCoolingContextQuery, CoolingContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetCoolingContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CoolingContextDto?> Handle(GetCoolingContextQuery request, CancellationToken cancellationToken)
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

        int? coolingOpId = poi != null
            ? await WorkflowTraceabilityHelper.ResolveStageOperationIdAsync(_context, poi.ProductionOrderId, "COOL", "Cool", "Quench", run.ProductionOperationId, cancellationToken)
            : run.ProductionOperationId;

        var (jobCardNo, profileName, alloyCode) = await WorkflowTraceabilityHelper.ResolveTraceabilityAsync(_context, poi, cancellationToken);

        var runItems = await _context.ExtrusionRunItem.AsNoTracking()
            .Where(ei => ei.ExtrusionRunId == run.Id && !ei.IsDelete)
            .OrderBy(ei => ei.SequenceNo)
            .ToListAsync(cancellationToken);

        decimal totalExtruded = runItems.Sum(ei => ei.OutputWeight ?? 0m);
        decimal rejected = await _context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionOperationId == run.ProductionOperationId && !r.IsDelete)
            .SumAsync(r => r.RejectedWeight, cancellationToken);
        decimal alreadyCooled = await _context.CoolingLog.AsNoTracking()
            .Where(c => c.ExtrusionRunId == run.Id && !c.IsDelete && (!request.ExcludeCoolingId.HasValue || c.Id != request.ExcludeCoolingId.Value))
            .SumAsync(c => c.CooledWeight ?? 0m, cancellationToken);

        return new CoolingContextDto
        {
            ExtrusionRunId = run.Id,
            RunNo = run.RunNo,
            CoolingOperationId = coolingOpId,
            JobCardNo = jobCardNo,
            ProfileName = profileName,
            AlloyCode = alloyCode,
            PressExitTemperature = run.PressExitTemperature,
            TotalExtrudedWeight = totalExtruded,
            RejectedWeight = rejected,
            AlreadyCooledWeight = alreadyCooled,
            RemainingWeight = Math.Max(0m, totalExtruded - rejected - alreadyCooled),
            Items = runItems.Select(ei => new EligibleExtrusionItemDto
            {
                ExtrusionRunItemId = ei.Id,
                SequenceNo = ei.SequenceNo,
                OutputWeight = ei.OutputWeight ?? 0m
            }).ToList()
        };
    }
}
