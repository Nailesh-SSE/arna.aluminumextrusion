using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;

public record GetSalesOrderByIdQuery(int Id, int BranchId = 0) : IRequest<SalesOrderDto?>;

public class GetSalesOrderByIdQueryHandler : IRequestHandler<GetSalesOrderByIdQuery, SalesOrderDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetSalesOrderByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<SalesOrderDto?> Handle(GetSalesOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var o = await _context.SalesOrder.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && (request.BranchId <= 0 || x.BranchId == request.BranchId), cancellationToken);

        if (o == null) return null;

        var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(c => c.Id == o.BranchId, cancellationToken);
        var pl = await _context.Plant.AsNoTracking().FirstOrDefaultAsync(p => p.Id == o.PlantId, cancellationToken);
        var c = await _context.Customer.AsNoTracking().FirstOrDefaultAsync(x => x.Id == o.CustomerId, cancellationToken);
        var addr = await _context.CustomerDeliveryAddress.AsNoTracking().FirstOrDefaultAsync(a => a.Id == o.ShipToAddressId, cancellationToken);
        var st = await _context.StatusMaster.AsNoTracking().FirstOrDefaultAsync(s => s.Id == o.StatusId, cancellationToken);

        var order = new SalesOrderDto
        {
            Id = o.Id,
            BranchId = o.BranchId,
            BranchName = comp?.Name ?? string.Empty,
            PlantId = o.PlantId,
            PlantCode = pl?.PlantCode ?? string.Empty,
            PlantName = pl?.PlantName ?? string.Empty,
            OrderNo = o.OrderNo,
            CustomerId = o.CustomerId,
            CustomerCode = c?.CustomerCode ?? string.Empty,
            CustomerName = c?.BusinessName ?? string.Empty,
            ShipToAddressId = o.ShipToAddressId,
            ShipToAddress = addr?.Address ?? string.Empty,
            CustomerPONo = o.CustomerPONo,
            CustomerPODate = o.CustomerPODate,
            PaymentTerms = o.PaymentTerms,
            DeliveryTerms = o.DeliveryTerms,
            TolerancePercent = o.TolerancePercent,
            SubTotal = o.SubTotal,
            TaxAmount = o.TaxAmount,
            GrandTotal = o.GrandTotal,
            OrderDate = o.OrderDate,
            RequiredDeliveryDate = o.RequiredDeliveryDate,
            StatusId = o.StatusId,
            StatusCode = st?.StatusCode ?? string.Empty,
            StatusName = st?.StatusName ?? string.Empty,
            Remarks = o.Remarks,
            IsActive = o.IsActive,
            CreatedBy = o.CreatedBy,
            CreatedOn = o.CreatedOn,
            UpdatedBy = o.UpdatedBy,
            UpdatedOn = o.UpdatedOn
        };

        var items = await _context.SalesOrderItem.AsNoTracking()
            .Where(i => i.SalesOrderId == order.Id && !i.IsDelete && i.IsActive)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (!items.Any())
        {
            if (_guardService != null)
            {
                var cap = await _guardService.GetSalesOrderCapabilityAsync(order.Id, cancellationToken);
                order.CanEdit = cap.CanEdit;
                order.CanDelete = cap.CanDelete;
                order.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
                order.ActionLockReason = cap.ActionLockReason;
            }
            return order;
        }

        var itemIds = items.Select(i => i.Id).ToList();

        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => items.Select(i => i.ItemId).Distinct().Contains(it.Id))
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

        var lineStatusIds = items.Select(i => i.StatusId).Distinct().ToList();
        var lineStatuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => lineStatusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var reviewList = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(r => itemIds.Contains(r.SalesOrderItemId) && !r.IsDelete && r.IsActive)
            .OrderByDescending(r => r.Id)
            .ToListAsync(cancellationToken);

        var reviews = reviewList
            .GroupBy(r => r.SalesOrderItemId)
            .ToDictionary(g => g.Key, g => g.First());

        var reviewStatusIds = reviews.Values.Select(r => r.StatusId).Distinct().ToList();
        var reviewStatuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => reviewStatusIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        order.Items = items.Select(i =>
        {
            itemMasters.TryGetValue(i.ItemId, out var itm);
            profiles.TryGetValue(i.ProfileId ?? 0, out var pr);
            alloys.TryGetValue(i.AlloyId ?? 0, out var al);
            tempers.TryGetValue(i.TemperId ?? 0, out var tm);
            finishes.TryGetValue(i.FinishMasterId ?? 0, out var fn);
            uoms.TryGetValue(i.UomId, out var u);
            lineStatuses.TryGetValue(i.StatusId, out var lineSt);

            reviews.TryGetValue(i.Id, out var tr);
            reviewStatuses.TryGetValue(tr?.StatusId ?? 0, out var trSt);

            return new SalesOrderItemDto
            {
                Id = i.Id,
                SalesOrderId = i.SalesOrderId,
                LineNo = i.LineNo,
                ItemId = i.ItemId,
                ItemCode = itm?.ItemCode ?? string.Empty,
                ItemName = itm?.ItemName ?? string.Empty,
                ProfileId = i.ProfileId,
                ProfileCode = pr?.ProfileCode,
                ProfileDescription = pr?.ProfileName,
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
                Remarks = i.Remarks,
                StatusId = i.StatusId,
                StatusCode = lineSt?.StatusCode,
                StatusName = lineSt?.StatusName,
                DrawingRevision = i.DrawingRevision,
                DrawingDocumentPath = i.DrawingDocumentPath,
                PieceCount = i.PieceCount,
                TheoreticalWeightPerPieceKg = i.TheoreticalWeightPerPieceKg,
                TotalWeightKg = i.TotalWeightKg,
                UnitPrice = i.UnitPrice,
                TaxPercent = i.TaxPercent,
                TaxAmount = i.TaxAmount,
                LineTotal = i.LineTotal,
                IsActive = i.IsActive,
                CreatedOn = i.CreatedOn,
                TechnicalReviewId = tr?.Id,
                TechnicalReviewNo = tr?.ReviewNo,
                TechnicalReviewStatusCode = trSt?.StatusCode
            };
        }).ToList();

        if (_guardService != null)
        {
            var cap = await _guardService.GetSalesOrderCapabilityAsync(order.Id, cancellationToken);
            order.CanEdit = cap.CanEdit;
            order.CanDelete = cap.CanDelete;
            order.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
            order.ActionLockReason = cap.ActionLockReason;
        }

        return order;
    }
}
