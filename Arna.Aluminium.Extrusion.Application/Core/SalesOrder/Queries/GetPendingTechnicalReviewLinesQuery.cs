using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;

public record GetPendingTechnicalReviewLinesQuery(int BranchId = 0, int PlantId = 0, List<int>? AllowedPlantIds = null) : IRequest<List<SalesOrderPendingReviewItemDto>>;

public class GetPendingTechnicalReviewLinesQueryHandler : IRequestHandler<GetPendingTechnicalReviewLinesQuery, List<SalesOrderPendingReviewItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetPendingTechnicalReviewLinesQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<SalesOrderPendingReviewItemDto>> Handle(GetPendingTechnicalReviewLinesQuery request, CancellationToken cancellationToken)
    {
        var orderQuery = _context.SalesOrder.AsNoTracking()
            .Where(o => !o.IsDelete && o.IsActive);

        if (request.BranchId > 0)
            orderQuery = orderQuery.Where(x => x.BranchId == request.BranchId);

        if (request.PlantId > 0)
            orderQuery = orderQuery.Where(x => x.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            orderQuery = orderQuery.Where(x => request.AllowedPlantIds.Contains(x.PlantId));

        var orders = await orderQuery
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .Take(500)
            .ToDictionaryAsync(o => o.Id, cancellationToken);
        if (!orders.Any())
            return new List<SalesOrderPendingReviewItemDto>();

        var validOrderIds = orders.Keys.ToList();

        var items = await _context.SalesOrderItem.AsNoTracking()
            .Where(i => !i.IsDelete && i.IsActive && validOrderIds.Contains(i.SalesOrderId))
            .OrderBy(i => i.SalesOrderId).ThenBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
            return new List<SalesOrderPendingReviewItemDto>();

        var itemIds = items.Select(i => i.Id).ToList();
        var reviewList = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(tr => !tr.IsDelete && itemIds.Contains(tr.SalesOrderItemId))
            .OrderByDescending(tr => tr.Id)
            .ToListAsync(cancellationToken);

        var reviews = reviewList
            .GroupBy(tr => tr.SalesOrderItemId)
            .ToDictionary(g => g.Key, g => g.First());

        var reviewIds = reviews.Values.Select(r => r.Id).ToList();
        var capabilities = _guardService != null && reviewIds.Count > 0
            ? await _guardService.GetTechnicalReviewCapabilitiesAsync(reviewIds, cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        var plantIds = orders.Values.Select(o => o.PlantId).Distinct().ToList();
        var plants = await _context.Plant.AsNoTracking()
            .Where(p => plantIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var customerIds = orders.Values.Select(o => o.CustomerId).Distinct().ToList();
        var customers = await _context.Customer.AsNoTracking()
            .Where(c => customerIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var productItemIds = items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => productItemIds.Contains(it.Id))
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        var profileIds = items.Where(i => i.ProfileId.HasValue).Select(i => i.ProfileId!.Value).Distinct().ToList();
        var profiles = await _context.ProfileMaster.AsNoTracking()
            .Where(p => profileIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var alloyIds = items.Where(i => i.AlloyId.HasValue).Select(i => i.AlloyId!.Value).Distinct().ToList();
        var alloys = await _context.Alloy.AsNoTracking()
            .Where(a => alloyIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var temperIds = items.Where(i => i.TemperId.HasValue).Select(i => i.TemperId!.Value).Distinct().ToList();
        var tempers = await _context.Temper.AsNoTracking()
            .Where(t => temperIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

        var finishIds = items.Where(i => i.FinishMasterId.HasValue).Select(i => i.FinishMasterId!.Value).Distinct().ToList();
        var finishes = await _context.FinishMaster.AsNoTracking()
            .Where(f => finishIds.Contains(f.Id))
            .ToDictionaryAsync(f => f.Id, cancellationToken);

        var uomIds = items.Select(i => i.UomId).Distinct().ToList();
        var uoms = await _context.Uom.AsNoTracking()
            .Where(u => uomIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var itemStatusIds = items.Select(i => i.StatusId).Distinct().ToList();
        var itemStatuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => itemStatusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var trStatusIds = reviews.Values.Select(r => r.StatusId).Distinct().ToList();
        var trStatuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => trStatusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var bomIds = reviews.Values.Where(r => r.RequiredBOMId.HasValue).Select(r => r.RequiredBOMId!.Value).Distinct().ToList();
        var boms = await _context.BillOfMaterial.AsNoTracking()
            .Where(b => bomIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, cancellationToken);

        var dieIds = reviews.Values.Where(r => r.RequiredDieId.HasValue).Select(r => r.RequiredDieId!.Value).Distinct().ToList();
        var dies = await _context.DieMaster.AsNoTracking()
            .Where(d => dieIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        var activeDieStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "DIE" && (s.StatusCode == "ACTIVE" || s.StatusCode == "DIE_ACTIVE"))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var approvedBomStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "BOM_STATUS" && (s.StatusCode == "APPROVED" || s.StatusCode == "BOM_APPROVED"))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        return items
            .Where(i =>
            {
                orders.TryGetValue(i.SalesOrderId, out var o);
                if (o == null) return false;
                if (o.IsActive) return true;
                if (!reviews.TryGetValue(i.Id, out var tr)) return false;
                var code = trStatuses.TryGetValue(tr.StatusId, out var trSt) ? (trSt.StatusCode ?? "").ToUpperInvariant() : "PENDING";
                return code is not ("PENDING" or "TR_PENDING" or "DRAFT" or "");
            })
            .Select(i =>
        {
            orders.TryGetValue(i.SalesOrderId, out var o);
            plants.TryGetValue(o?.PlantId ?? 0, out var pl);
            customers.TryGetValue(o?.CustomerId ?? 0, out var c);
            itemMasters.TryGetValue(i.ItemId, out var it);
            profiles.TryGetValue(i.ProfileId ?? 0, out var pr);
            alloys.TryGetValue(i.AlloyId ?? 0, out var al);
            tempers.TryGetValue(i.TemperId ?? 0, out var tm);
            finishes.TryGetValue(i.FinishMasterId ?? 0, out var fn);
            uoms.TryGetValue(i.UomId, out var u);
            itemStatuses.TryGetValue(i.StatusId, out var st);

            reviews.TryGetValue(i.Id, out var tr);
            trStatuses.TryGetValue(tr?.StatusId ?? 0, out var trSt);
            boms.TryGetValue(tr?.RequiredBOMId ?? 0, out var bom);
            dies.TryGetValue(tr?.RequiredDieId ?? 0, out var die);

            WorkflowCapability? cap = tr != null && capabilities.TryGetValue(tr.Id, out var cCap) ? cCap : null;

            bool isDieActive = die != null && die.IsActive && !die.IsDelete && (activeDieStatusIds.Contains(die.StatusId) || die.StatusId == 8);
            bool isBomApproved = bom != null && bom.IsActive && !bom.IsDelete && (approvedBomStatusIds.Contains(bom.StatusId) || bom.StatusId == 41 || bom.StatusId == 58);

            return new SalesOrderPendingReviewItemDto
            {
                SalesOrderItemId = i.Id,
                SalesOrderId = o?.Id ?? 0,
                OrderNo = o?.OrderNo ?? string.Empty,
                BranchId = o?.BranchId ?? 0,
                PlantId = o?.PlantId ?? 0,
                PlantName = pl?.PlantName ?? string.Empty,
                CustomerId = o?.CustomerId ?? 0,
                CustomerCode = c?.CustomerCode ?? string.Empty,
                CustomerName = c?.BusinessName ?? string.Empty,
                LineNo = i.LineNo,
                ItemId = i.ItemId,
                ItemCode = it?.ItemCode ?? string.Empty,
                ItemName = it?.ItemName ?? string.Empty,
                ProfileId = i.ProfileId,
                ProfileCode = pr?.ProfileCode,
                AlloyId = i.AlloyId,
                AlloyCode = al?.AlloyCode,
                TemperId = i.TemperId,
                TemperCode = tm?.TemperCode,
                FinishMasterId = i.FinishMasterId,
                FinishCode = fn?.FinishCode,
                RequiredLengthMm = i.RequiredLengthMm,
                OrderQuantity = i.OrderQuantity,
                UomId = i.UomId,
                UomCode = u?.UomCode ?? string.Empty,
                CustomerSpecification = i.CustomerSpecification,
                DrawingRevision = i.DrawingRevision,
                DrawingDocumentPath = i.DrawingDocumentPath,
                OrderDate = o?.OrderDate ?? System.DateTime.MinValue,
                RequiredDeliveryDate = o?.RequiredDeliveryDate,
                OrderItemStatusId = i.StatusId,
                OrderItemStatusCode = st?.StatusCode ?? string.Empty,
                TechnicalReviewId = tr?.Id,
                TechnicalReviewNo = tr?.ReviewNo,
                TechnicalReviewStatusCode = trSt?.StatusCode,
                TechnicalReviewDate = tr?.ReviewDate,
                TechnicalReport = tr?.TechnicalReport,
                RequiredBOMId = tr?.RequiredBOMId,
                RequiredBOMCode = bom?.BOMCode,
                RequiredDieId = tr?.RequiredDieId,
                RequiredDieCode = die?.DieCode,
                IsDieActive = isDieActive,
                IsBOMApproved = isBomApproved,
                CanEdit = cap?.CanEdit ?? true,
                CanDelete = cap?.CanDelete ?? true,
                CanToggleActive = cap?.CanToggleActive ?? true,
                ActionLockReason = cap?.ActionLockReason
            };
        })
        .OrderByDescending(x => x.OrderDate)
        .ThenBy(x => x.OrderNo)
        .ThenBy(x => x.LineNo)
        .ToList();
    }
}
