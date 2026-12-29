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

public record GetOutputRejectionContextQuery(int ProductionOperationId, int ProductionBatchId, int? ExcludeOutputId = null, int? ExcludeRejectionId = null, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null, int? FilterByUserId = null) : IRequest<OutputRejectionContextDto?>;

public class GetOutputRejectionContextQueryHandler : IRequestHandler<GetOutputRejectionContextQuery, OutputRejectionContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetOutputRejectionContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<OutputRejectionContextDto?> Handle(GetOutputRejectionContextQuery request, CancellationToken cancellationToken)
    {
        var batch = await _context.ProductionBatch.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.ProductionBatchId && !b.IsDelete, cancellationToken);
        if (batch == null) return null;
        if (!WorkflowTraceabilityHelper.IsWithinBranchAndPlantScope(batch.BranchId, batch.PlantId, request.ScopeBranchId, request.AllowedPlantIds))
            return null;
        if (request.FilterByUserId is int uid && uid > 0 && request.ProductionOperationId > 0)
        {
            var op = await _context.ProductionOperation.AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == request.ProductionOperationId && !o.IsDelete, cancellationToken);
            if (op == null || !await WorkflowTraceabilityHelper.CanUserAccessOperationAsync(_context, op.Id, op.CreatedBy, uid, cancellationToken))
            {
                bool hasCuttingAccess = await _context.CuttingLog.AsNoTracking()
                    .AnyAsync(c => c.ProductionOperationId == request.ProductionOperationId && !c.IsDelete && (c.OperatorUserId == uid || c.CreatedBy == uid), cancellationToken);
                if (!hasCuttingAccess)
                    return null;
            }
        }

        var poi = await _context.ProductionOrderItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == batch.ProductionOrderItemId && !i.IsDelete, cancellationToken);

        var (jobCardNo, profileName, alloyCode) = await WorkflowTraceabilityHelper.ResolveTraceabilityAsync(_context, poi, cancellationToken);

        var cuttingItems = await _context.CuttingLogItem.AsNoTracking()
            .Where(ci => ci.ProductionBatchId == batch.Id && !ci.IsDelete)
            .ToListAsync(cancellationToken);

        decimal totalPieces = cuttingItems.Sum(c => (decimal)c.NoOfPieces);
        decimal totalWeight = cuttingItems.Sum(c => c.OutputWeight ?? 0m);

        var outputs = await _context.ProductionOutput.AsNoTracking()
            .Where(o => o.ProductionBatchId == batch.Id && !o.IsDelete && (!request.ExcludeOutputId.HasValue || o.Id != request.ExcludeOutputId.Value))
            .Select(o => new { o.Quantity, o.Weight })
            .ToListAsync(cancellationToken);

        var rejections = await _context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionBatchId == batch.Id && !r.IsDelete && (!request.ExcludeRejectionId.HasValue || r.Id != request.ExcludeRejectionId.Value))
            .Select(r => new { r.RejectedQuantity, r.RejectedWeight })
            .ToListAsync(cancellationToken);

        decimal outPcs = outputs.Sum(x => x.Quantity);
        decimal rejPcs = rejections.Sum(x => x.RejectedQuantity);
        decimal outWt = outputs.Sum(x => x.Weight);
        decimal rejWt = rejections.Sum(x => x.RejectedWeight);

        return new OutputRejectionContextDto
        {
            ProductionOperationId = request.ProductionOperationId,
            ProductionBatchId = batch.Id,
            CuttingLogSummary = cuttingItems.Count > 0 ? $"{cuttingItems.Count} Cut Line(s)" : "None",
            JobCardNo = jobCardNo,
            ProfileName = profileName,
            AlloyCode = alloyCode,
            UomId = poi?.UomId,
            TotalCutPieces = totalPieces,
            TotalCutWeight = totalWeight,
            AlreadyOutputPieces = outPcs,
            AlreadyRejectedPieces = rejPcs,
            RemainingPieces = Math.Max(0m, totalPieces - outPcs - rejPcs),
            AlreadyOutputWeight = outWt,
            AlreadyRejectedWeight = rejWt,
            RemainingWeight = Math.Max(0m, totalWeight - outWt - rejWt)
        };
    }
}
