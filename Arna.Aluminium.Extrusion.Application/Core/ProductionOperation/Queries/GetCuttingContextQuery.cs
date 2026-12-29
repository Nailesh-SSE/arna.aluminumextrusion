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

public record GetCuttingContextQuery(int ProductionOperationId, int? ExcludeCuttingId = null, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null, int? FilterByUserId = null) : IRequest<CuttingContextDto?>;

public class GetCuttingContextQueryHandler : IRequestHandler<GetCuttingContextQuery, CuttingContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetCuttingContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CuttingContextDto?> Handle(GetCuttingContextQuery request, CancellationToken cancellationToken)
    {
        var op = await _context.ProductionOperation.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.ProductionOperationId && !o.IsDelete, cancellationToken);
        if (op == null) return null;
        if (!WorkflowTraceabilityHelper.IsWithinBranchAndPlantScope(op.BranchId, op.PlantId, request.ScopeBranchId, request.AllowedPlantIds))
            return null;
        if (!await WorkflowTraceabilityHelper.CanUserAccessOperationAsync(_context, op.Id, op.CreatedBy, request.FilterByUserId, cancellationToken))
            return null;

        var poi = await _context.ProductionOrderItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == op.ProductionOrderItemId && !i.IsDelete, cancellationToken);
        if (poi == null) return null;

        var (jobCardNo, profileName, alloyCode) = await WorkflowTraceabilityHelper.ResolveTraceabilityAsync(_context, poi, cancellationToken);
        var profileLength = poi.ProfileId.HasValue
            ? await _context.ProfileMaster.AsNoTracking().Where(p => p.Id == poi.ProfileId.Value).Select(p => p.StandardLengthMm).FirstOrDefaultAsync(cancellationToken)
            : null;

        var batches = await _context.ProductionBatch.AsNoTracking()
            .Where(b => b.ProductionOrderItemId == poi.Id && !b.IsDelete)
            .ToListAsync(cancellationToken);

        var batchIds = batches.Select(b => b.Id).ToList();
        var cutByBatch = batchIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _context.CuttingLogItem.AsNoTracking()
                .Where(ci => batchIds.Contains(ci.ProductionBatchId) && !ci.IsDelete
                    && (!request.ExcludeCuttingId.HasValue || ci.CuttingLogId != request.ExcludeCuttingId.Value))
                .GroupBy(ci => ci.ProductionBatchId)
                .Select(g => new { g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
                .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var rejectedByBatch = batchIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _context.ProductionRejection.AsNoTracking()
                .Where(r => r.ProductionBatchId.HasValue && batchIds.Contains(r.ProductionBatchId.Value) && !r.IsDelete)
                .GroupBy(r => r.ProductionBatchId!.Value)
                .Select(g => new { g.Key, Total = g.Sum(x => x.RejectedWeight) })
                .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        return new CuttingContextDto
        {
            ProductionOperationId = op.Id,
            ProductionOrderId = poi.ProductionOrderId,
            JobCardNo = jobCardNo,
            StretchingLogSummary = batches.Count > 0 ? "Stretched Batch(es) Ready" : "No Batch Yet",
            ProfileName = profileName,
            AlloyCode = alloyCode,
            RequiredLengthMm = poi.RequiredLengthMm ?? profileLength,
            Batches = batches.Select(b =>
            {
                decimal cut = cutByBatch.GetValueOrDefault(b.Id, 0m);
                decimal rej = rejectedByBatch.GetValueOrDefault(b.Id, 0m);
                return new EligibleCuttingBatchDto
                {
                    ProductionBatchId = b.Id,
                    BatchNo = b.BatchNo,
                    TotalBatchWeight = b.Weight,
                    AlreadyCutWeight = cut,
                    RejectedWeight = rej,
                    RemainingWeight = Math.Max(0m, b.Weight - cut - rej)
                };
            }).ToList()
        };
    }
}
