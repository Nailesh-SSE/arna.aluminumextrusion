using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Queries;

public record GetBatchTraceabilityQuery(int ProductionBatchId, int BranchId = 0, int PlantId = 0) : IRequest<BatchTraceabilityDto?>;

public sealed class GetBatchTraceabilityQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBatchTraceabilityQuery, BatchTraceabilityDto?>
{
    public async Task<BatchTraceabilityDto?> Handle(GetBatchTraceabilityQuery request, CancellationToken ct)
    {
        var batch = await context.ProductionBatch.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.ProductionBatchId && !b.IsDelete, ct);
        if (batch == null) return null;
        if (request.BranchId > 0 && batch.BranchId != request.BranchId) return null;
        if (request.PlantId > 0 && batch.PlantId != request.PlantId) return null;

        var wips = await context.WIPBatch.AsNoTracking()
            .Where(w => w.ProductionBatchId == batch.Id && !w.IsDelete)
            .Select(w => w.WIPBatchNo).ToListAsync(ct);

        var lotIds = await context.ProductionBatchRawMaterial.AsNoTracking()
            .Where(m => m.ProductionBatchId == batch.Id && !m.IsDelete)
            .Select(m => m.RawMaterialLotId).Distinct().ToListAsync(ct);
        var lotNos = lotIds.Count > 0
            ? await context.RawMaterialLot.AsNoTracking().Where(l => lotIds.Contains(l.Id)).Select(l => l.LotNumber).ToListAsync(ct)
            : new List<string>();

        var parentIds = await context.BatchGenealogy.AsNoTracking()
            .Where(g => g.ChildBatchId == batch.Id && !g.IsDelete).Select(g => g.ParentBatchId).ToListAsync(ct);
        var childIds = await context.BatchGenealogy.AsNoTracking()
            .Where(g => g.ParentBatchId == batch.Id && !g.IsDelete).Select(g => g.ChildBatchId).ToListAsync(ct);

        var parentNos = parentIds.Count > 0
            ? await context.ProductionBatch.AsNoTracking().Where(b => parentIds.Contains(b.Id)).Select(b => b.BatchNo).ToListAsync(ct)
            : new List<string>();
        var childNos = childIds.Count > 0
            ? await context.ProductionBatch.AsNoTracking().Where(b => childIds.Contains(b.Id)).Select(b => b.BatchNo).ToListAsync(ct)
            : new List<string>();

        var bundleNos = await context.Bundle.AsNoTracking()
            .Where(b => b.ProductionBatchId == batch.Id && !b.IsDelete).Select(b => b.BundleNo).ToListAsync(ct);

        return new BatchTraceabilityDto
        {
            ProductionBatchId = batch.Id,
            ProductionBatchNo = batch.BatchNo,
            WipBatchNos = wips,
            RawMaterialLotNumbers = lotNos,
            ParentBatchNos = parentNos,
            ChildBatchNos = childNos,
            BundleNos = bundleNos
        };
    }
}
