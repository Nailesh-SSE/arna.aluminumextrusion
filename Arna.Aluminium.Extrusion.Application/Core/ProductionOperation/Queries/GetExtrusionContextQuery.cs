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

public record GetExtrusionContextQuery(int ProductionOperationId, int? ExcludeRunId = null, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null, int? FilterByUserId = null) : IRequest<ExtrusionContextDto?>;

public class GetExtrusionContextQueryHandler : IRequestHandler<GetExtrusionContextQuery, ExtrusionContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetExtrusionContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ExtrusionContextDto?> Handle(GetExtrusionContextQuery request, CancellationToken cancellationToken)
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

        var po = await _context.ProductionOrder.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == poi.ProductionOrderId && !p.IsDelete, cancellationToken);

        var (jobCardNo, profileName, alloyCode) = await WorkflowTraceabilityHelper.ResolveTraceabilityAsync(_context, poi, cancellationToken);

        var heatingCharges = await _context.BilletHeatingCharge.AsNoTracking()
            .Where(h => h.ProductionOrderId == poi.ProductionOrderId && !h.IsDelete)
            .ToListAsync(cancellationToken);

        var chargeIds = heatingCharges.Select(h => h.Id).ToList();
        var chargeMap = heatingCharges.ToDictionary(h => h.Id, h => h.ChargeNo);

        var heatingItems = chargeIds.Count == 0
            ? new List<Domain.Entities.Core.BilletHeatingChargeItem>()
            : await _context.BilletHeatingChargeItem.AsNoTracking()
                .Where(hi => chargeIds.Contains(hi.BilletHeatingChargeId) && !hi.IsDelete)
                .ToListAsync(cancellationToken);

        var hiIds = heatingItems.Select(hi => hi.Id).ToList();
        var lotIds = heatingItems.Select(hi => hi.RawMaterialLotId).Distinct().ToList();

        var extrudedByHi = hiIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _context.ExtrusionRunItem.AsNoTracking()
                .Where(ei => hiIds.Contains(ei.BilletHeatingChargeItemId) && !ei.IsDelete
                    && (!request.ExcludeRunId.HasValue || ei.ExtrusionRunId != request.ExcludeRunId.Value))
                .GroupBy(ei => ei.BilletHeatingChargeItemId)
                .Select(g => new { g.Key, Total = g.Sum(x => x.InputWeight ?? 0m) })
                .ToDictionaryAsync(x => x.Key, x => x.Total, cancellationToken);

        var lots = lotIds.Count == 0
            ? new Dictionary<int, Domain.Entities.Core.RawMaterialLot>()
            : await _context.RawMaterialLot.AsNoTracking().Where(l => lotIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, cancellationToken);

        var firstItem = heatingItems.FirstOrDefault();
        var firstLot = firstItem != null && lots.TryGetValue(firstItem.RawMaterialLotId, out var fl) ? fl : null;

        return new ExtrusionContextDto
        {
            ProductionOperationId = op.Id,
            ProductionOrderId = poi.ProductionOrderId,
            ProductionOrderNo = po?.ProductionOrderNo ?? string.Empty,
            JobCardNo = jobCardNo,
            ProfileName = profileName,
            AlloyCode = alloyCode,
            PressMachineId = op.MachineId,
            DieId = poi.DieId,
            PressBilletDiameter = firstItem?.BilletDiameter ?? firstLot?.DiameterMm,
            BilletLengthMm = firstItem?.BilletLength ?? firstLot?.CutLengthMm,
            HeatingItems = heatingItems.Select(hi =>
            {
                decimal extruded = extrudedByHi.GetValueOrDefault(hi.Id, 0m);
                lots.TryGetValue(hi.RawMaterialLotId, out var lot);
                return new EligibleHeatingItemDto
                {
                    BilletHeatingChargeItemId = hi.Id,
                    BilletHeatingChargeId = hi.BilletHeatingChargeId,
                    ChargeNo = chargeMap.GetValueOrDefault(hi.BilletHeatingChargeId, string.Empty),
                    LotNumber = lot?.LotNumber ?? string.Empty,
                    HeatedQuantity = hi.HeatedQuantity,
                    AlreadyExtrudedWeight = extruded,
                    RemainingQuantity = Math.Max(0m, hi.HeatedQuantity - extruded)
                };
            }).ToList()
        };
    }
}
