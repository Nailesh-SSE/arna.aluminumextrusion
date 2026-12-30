using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Queries;

public record GetAllMaterialIssuesQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<MaterialIssueDto>>;

public class GetAllMaterialIssuesQueryHandler : IRequestHandler<GetAllMaterialIssuesQuery, List<MaterialIssueDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllMaterialIssuesQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<MaterialIssueDto>> Handle(GetAllMaterialIssuesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.MaterialIssue.AsNoTracking()
            .Where(m => !m.IsDelete);

        if (request.BranchId > 0)
            query = query.Where(m => m.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null)
            query = query.Where(m => request.AllowedBranchIds.Contains(m.BranchId));

        if (request.PlantId > 0)
            query = query.Where(m => m.PlantId == request.PlantId);

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(m => request.AllowedPlantIds.Contains(m.PlantId));

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(m => EF.Functions.Like(m.IssueNo, $"{term}%"));
        }

        var projected = from m in query
                        join st in _context.StatusMaster.AsNoTracking() on m.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                        join mr in _context.MaterialRequest.AsNoTracking() on m.MaterialRequestId equals mr.Id into mrJ from mr in mrJ.DefaultIfEmpty()
                        join po in _context.ProductionOrder.AsNoTracking() on m.ProductionOrderId equals po.Id into poJ from po in poJ.DefaultIfEmpty()
                        where !((st != null && (st.StatusCode == "PENDING" || st.StatusCode == "DRAFT"))
                                && ((m.MaterialRequestId.HasValue && mr != null && (mr.IsDelete || !mr.IsActive))
                                    || (m.ProductionOrderId.HasValue && po != null && (po.IsDelete || !po.IsActive))))
                        join c in _context.Branch.AsNoTracking() on m.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on m.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join u in _context.Users.AsNoTracking() on m.IssuedByUserId equals u.Id into uJ from u in uJ.DefaultIfEmpty()
                        orderby m.Id descending
                        select new MaterialIssueDto
                        {
                            Id = m.Id,
                            BranchId = m.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = m.PlantId,
                            PlantCode = pl != null ? pl.PlantCode : string.Empty,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            IssueNo = m.IssueNo,
                            MaterialRequestId = m.MaterialRequestId,
                            MaterialRequestNo = mr != null ? mr.RequestNo : string.Empty,
                            ProductionOrderId = m.ProductionOrderId,
                            ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                            IssuedByUserId = m.IssuedByUserId,
                            IssuedByUserName = u != null ? u.UserName : string.Empty,
                            IssueDateTime = m.IssueDateTime,
                            StatusId = m.StatusId,
                            StatusCode = st != null ? st.StatusCode : string.Empty,
                            StatusName = st != null ? st.StatusName : string.Empty,
                            Remarks = m.Remarks,
                            IsActive = m.IsActive,
                            CreatedOn = m.CreatedOn
                        };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? projected.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : projected.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);
        if (items.Count == 0)
            return items;

        var issueIds = items.Select(m => m.Id).ToList();
        var itemDtos = await (from i in _context.MaterialIssueItem.AsNoTracking()
                              where !i.IsDelete && issueIds.Contains(i.MaterialIssueId)
                              join itm in _context.ItemMaster.AsNoTracking() on i.ItemId equals itm.Id into itmJ from itm in itmJ.DefaultIfEmpty()
                              join uom in _context.Uom.AsNoTracking() on i.UomId equals uom.Id into uJ from uom in uJ.DefaultIfEmpty()
                              join w in _context.Warehouse.AsNoTracking() on i.WarehouseId equals w.Id into wJ from w in wJ.DefaultIfEmpty()
                              join lot in _context.RawMaterialLot.AsNoTracking() on i.RawMaterialLotId equals lot.Id into lJ from lot in lJ.DefaultIfEmpty()
                              orderby i.LineNo
                              select new MaterialIssueItemDto
                              {
                                  Id = i.Id,
                                  MaterialIssueId = i.MaterialIssueId,
                                  LineNo = i.LineNo,
                                  ItemId = i.ItemId,
                                  ItemCode = itm != null ? itm.ItemCode : string.Empty,
                                  ItemName = itm != null ? itm.ItemName : string.Empty,
                                  RawMaterialLotId = i.RawMaterialLotId,
                                  LotNumber = lot != null ? lot.LotNumber : string.Empty,
                                  HeatNumber = lot != null ? lot.HeatNumber : string.Empty,
                                  WarehouseId = i.WarehouseId,
                                  WarehouseName = w != null ? w.WarehouseName : string.Empty,
                                  IssuedQuantity = i.IssuedQuantity,
                                  IssuedWeightKg = i.IssuedWeightKg,
                                  UomId = i.UomId,
                                  UomCode = uom != null ? uom.UomCode : string.Empty,
                                  Remarks = i.Remarks,
                                  IsActive = i.IsActive
                              }).ToListAsync(cancellationToken);

        var itemsByIssue = itemDtos.ToLookup(i => i.MaterialIssueId);
        var caps = _guardService != null
            ? await _guardService.GetMaterialIssueCapabilitiesAsync(issueIds, cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        foreach (var dto in items)
        {
            dto.Items = itemsByIssue[dto.Id].ToList();
            if (caps.TryGetValue(dto.Id, out var cap))
            {
                dto.CanEdit = cap.CanEdit;
                dto.CanDelete = cap.CanDelete;
                dto.CanToggleActive = cap.CanToggleActive;
                dto.ActionLockReason = cap.ActionLockReason;
            }
        }

        return items;
    }
}
