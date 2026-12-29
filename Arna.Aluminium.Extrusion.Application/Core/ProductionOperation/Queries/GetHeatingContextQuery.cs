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

public record GetHeatingContextQuery(int MaterialIssueId, int? ExcludeChargeId = null, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null) : IRequest<HeatingContextDto?>;

public class GetHeatingContextQueryHandler : IRequestHandler<GetHeatingContextQuery, HeatingContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetHeatingContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<HeatingContextDto?> Handle(GetHeatingContextQuery request, CancellationToken cancellationToken)
    {
        var mi = await _context.MaterialIssue.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.MaterialIssueId && !m.IsDelete, cancellationToken);
        if (mi == null) return null;
        if (!WorkflowTraceabilityHelper.IsWithinBranchAndPlantScope(mi.BranchId, mi.PlantId, request.ScopeBranchId, request.AllowedPlantIds))
            return null;

        var poNo = mi.ProductionOrderId.HasValue
            ? await _context.ProductionOrder.AsNoTracking().Where(p => p.Id == mi.ProductionOrderId.Value).Select(p => p.ProductionOrderNo).FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        var jobCardNo = mi.ProductionOrderId.HasValue
            ? await _context.JobCard.AsNoTracking().Where(j => j.ProductionOrderId == mi.ProductionOrderId.Value && !j.IsDelete).OrderByDescending(j => j.Id).Select(j => j.JobCardNo).FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        int? heatingOpId = mi.ProductionOrderId.HasValue
            ? await WorkflowTraceabilityHelper.ResolveStageOperationIdAsync(_context, mi.ProductionOrderId.Value, "HEAT", "Heat", null, 0, cancellationToken)
            : null;
        if (heatingOpId == 0) heatingOpId = null;

        var items = await _context.MaterialIssueItem.AsNoTracking()
            .Where(i => i.MaterialIssueId == mi.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        var itemIds = items.Select(i => i.Id).ToList();
        var lotIds = items.Where(i => i.RawMaterialLotId.HasValue).Select(i => i.RawMaterialLotId!.Value).Distinct().ToList();
        var uomIds = items.Select(i => i.UomId).Distinct().ToList();

        var allocatedByItem = itemIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _context.BilletHeatingChargeItem.AsNoTracking()
                .Where(hi => itemIds.Contains(hi.MaterialIssueItemId) && !hi.IsDelete
                    && (!request.ExcludeChargeId.HasValue || hi.BilletHeatingChargeId != request.ExcludeChargeId.Value))
                .GroupBy(hi => hi.MaterialIssueItemId)
                .Select(g => new { g.Key, Total = g.Sum(x => x.AllocatedQuantity) })
                .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var lots = lotIds.Count == 0
            ? new Dictionary<int, Domain.Entities.Core.RawMaterialLot>()
            : await _context.RawMaterialLot.AsNoTracking().Where(l => lotIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, cancellationToken);

        var alloyIds = lots.Values.Select(l => l.AlloyId).Distinct().ToList();
        var alloys = alloyIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.Alloy.AsNoTracking().Where(a => alloyIds.Contains(a.Id)).ToDictionaryAsync(a => a.Id, a => a.AlloyCode, cancellationToken);

        var uoms = uomIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.Uom.AsNoTracking().Where(u => uomIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.UomCode, cancellationToken);

        return new HeatingContextDto
        {
            MaterialIssueId = mi.Id,
            IssueNo = mi.IssueNo,
            ProductionOrderId = mi.ProductionOrderId,
            ProductionOrderNo = poNo,
            JobCardNo = jobCardNo,
            HeatingOperationId = heatingOpId,
            Items = items.Select(i =>
            {
                Domain.Entities.Core.RawMaterialLot? lot = i.RawMaterialLotId.HasValue && lots.TryGetValue(i.RawMaterialLotId.Value, out var l) ? l : null;
                decimal allocated = allocatedByItem.GetValueOrDefault(i.Id, 0m);
                return new HeatingIssueItemContextDto
                {
                    MaterialIssueItemId = i.Id,
                    RawMaterialLotId = i.RawMaterialLotId,
                    LotNumber = lot?.LotNumber ?? string.Empty,
                    AlloyCode = lot != null ? alloys.GetValueOrDefault(lot.AlloyId, string.Empty) : string.Empty,
                    DiameterMm = lot?.DiameterMm,
                    CutLengthMm = lot?.CutLengthMm,
                    IssuedQuantity = i.IssuedQuantity,
                    IssuedWeightKg = i.IssuedWeightKg,
                    AlreadyAllocatedQuantity = allocated,
                    RemainingQuantity = Math.Max(0m, i.IssuedQuantity - allocated),
                    UomId = i.UomId,
                    UomCode = uoms.GetValueOrDefault(i.UomId, string.Empty)
                };
            }).ToList()
        };
    }
}
