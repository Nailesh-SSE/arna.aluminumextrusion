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

public record GetJobCardBilletContextQuery(int JobCardId, int ScopeBranchId = 0, List<int>? AllowedPlantIds = null, int? FilterByUserId = null) : IRequest<JobCardBilletContextDto?>;

public class GetJobCardBilletContextQueryHandler : IRequestHandler<GetJobCardBilletContextQuery, JobCardBilletContextDto?>
{
    private readonly IApplicationDbContext _context;
    public GetJobCardBilletContextQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<JobCardBilletContextDto?> Handle(GetJobCardBilletContextQuery request, CancellationToken cancellationToken)
    {
        var jc = await _context.JobCard.AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == request.JobCardId && !j.IsDelete, cancellationToken);
        if (jc == null) return null;
        if (!WorkflowTraceabilityHelper.IsWithinBranchAndPlantScope(jc.BranchId, jc.PlantId, request.ScopeBranchId, request.AllowedPlantIds))
            return null;
        if (request.FilterByUserId is int uid && uid > 0
            && jc.AssignedUserId != uid && jc.SupervisorUserId != uid && jc.TeamHeadUserId != uid && jc.CreatedBy != uid
            && !await _context.JobCardWorker.AsNoTracking().AnyAsync(w => !w.IsDelete && w.JobCardId == jc.Id && w.UserId == uid, cancellationToken))
            return null;

        var po = await _context.ProductionOrder.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == jc.ProductionOrderId && !p.IsDelete, cancellationToken);

        var poi = await _context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.ProductionOrderId == jc.ProductionOrderId && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .FirstOrDefaultAsync(cancellationToken);

        var profile = poi?.ProfileId > 0
            ? await _context.ProfileMaster.AsNoTracking().FirstOrDefaultAsync(p => p.Id == poi.ProfileId.Value && !p.IsDelete, cancellationToken)
            : null;

        int? alloyId = poi?.AlloyId ?? profile?.AlloyId;
        int? billetItemId = null;
        int? billetUomId = poi?.UomId;

        if (poi?.BOMId > 0)
        {
            var bomItem = await _context.BillOfMaterialItem.AsNoTracking()
                .Where(b => b.BillOfMaterialId == poi.BOMId.Value && !b.IsDelete)
                .OrderBy(b => b.LineNo)
                .FirstOrDefaultAsync(cancellationToken);
            if (bomItem != null)
            {
                billetItemId = bomItem.ComponentItemId;
                billetUomId = bomItem.UomId;
                if (!alloyId.HasValue && bomItem.AlloyId.HasValue)
                    alloyId = bomItem.AlloyId;
            }
        }

        var alloyCode = alloyId.HasValue
            ? await _context.Alloy.AsNoTracking().Where(a => a.Id == alloyId.Value && !a.IsDelete).Select(a => a.AlloyCode).FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        var billetItem = billetItemId.HasValue
            ? await _context.ItemMaster.AsNoTracking().FirstOrDefaultAsync(i => i.Id == billetItemId.Value && !i.IsDelete, cancellationToken)
            : null;

        var matchingLot = await _context.RawMaterialLot.AsNoTracking()
            .Where(l => !l.IsDelete && l.BranchId == jc.BranchId && l.PlantId == jc.PlantId && l.CurrentPieces > 0
                && (!billetItemId.HasValue || l.ItemId == billetItemId.Value)
                && (!alloyId.HasValue || l.AlloyId == alloyId.Value))
            .OrderBy(l => l.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var existingMr = await _context.MaterialRequest.AsNoTracking()
            .Where(m => m.ProductionOrderId == jc.ProductionOrderId && !m.IsDelete)
            .OrderByDescending(m => m.Id)
            .Select(m => new { m.Id, m.RequestNo, m.StatusId })
            .FirstOrDefaultAsync(cancellationToken);

        var issuedIssue = await _context.MaterialIssue.AsNoTracking()
            .Join(_context.StatusMaster.AsNoTracking(), mi => mi.StatusId, st => st.Id, (mi, st) => new { mi, st.StatusCode })
            .Where(x => x.mi.ProductionOrderId == jc.ProductionOrderId && !x.mi.IsDelete && x.StatusCode == "ISSUED")
            .OrderByDescending(x => x.mi.Id)
            .Select(x => new { x.mi.Id, x.mi.IssueNo })
            .FirstOrDefaultAsync(cancellationToken);

        bool hasRemainingUnheated = false;
        if (issuedIssue != null)
        {
            var issueItems = await _context.MaterialIssueItem.AsNoTracking()
                .Where(ii => ii.MaterialIssueId == issuedIssue.Id && !ii.IsDelete)
                .Select(ii => new { ii.Id, ii.IssuedQuantity })
                .ToListAsync(cancellationToken);

            var issueItemIds = issueItems.Select(ii => ii.Id).ToList();
            decimal totalAllocated = issueItemIds.Count == 0
                ? 0m
                : await _context.BilletHeatingChargeItem.AsNoTracking()
                    .Where(hi => issueItemIds.Contains(hi.MaterialIssueItemId) && !hi.IsDelete)
                    .SumAsync(hi => hi.AllocatedQuantity, cancellationToken);

            hasRemainingUnheated = issueItems.Sum(ii => ii.IssuedQuantity) - totalAllocated > 0m;
        }

        string pendingSummary = string.Empty;
        if (issuedIssue == null)
        {
            if (existingMr != null)
            {
                var mrStatusName = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.Id == existingMr.StatusId)
                    .Select(s => s.StatusName)
                    .FirstOrDefaultAsync(cancellationToken) ?? "Pending";
                pendingSummary = $"Material for Production Order {po?.ProductionOrderNo} is not yet issued by Store (Material Request {existingMr.RequestNo} — {mrStatusName}).";
            }
            else
            {
                pendingSummary = $"Material for Production Order {po?.ProductionOrderNo} has not been issued by Store yet.";
            }
        }

        return new JobCardBilletContextDto
        {
            JobCardId = jc.Id,
            JobCardNo = jc.JobCardNo,
            ProductionOrderId = jc.ProductionOrderId,
            ProductionOrderNo = po?.ProductionOrderNo ?? string.Empty,
            ProfileId = poi?.ProfileId,
            ProfileCode = profile?.ProfileCode ?? string.Empty,
            ProfileName = profile?.ProfileName ?? string.Empty,
            AlloyId = alloyId,
            AlloyCode = alloyCode,
            BilletItemId = billetItemId ?? poi?.ItemId,
            BilletItemCode = billetItem?.ItemCode ?? string.Empty,
            BilletItemName = billetItem?.ItemName ?? string.Empty,
            BilletDiameterMm = matchingLot?.DiameterMm,
            RequiredLengthMm = poi?.RequiredLengthMm ?? profile?.StandardLengthMm,
            PlannedQuantity = poi?.PlannedQuantity ?? 0m,
            UomId = billetUomId,
            MaterialRequestId = existingMr?.Id,
            SuggestedLotId = matchingLot?.Id,
            IssuedMaterialIssueId = issuedIssue?.Id,
            IssuedMaterialIssueNo = issuedIssue?.IssueNo ?? string.Empty,
            HasRemainingUnheatedBillet = hasRemainingUnheated,
            PendingMaterialSummary = pendingSummary
        };
    }
}
