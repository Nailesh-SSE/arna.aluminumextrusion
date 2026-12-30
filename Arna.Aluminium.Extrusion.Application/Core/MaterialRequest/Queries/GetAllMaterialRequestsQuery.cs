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

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Queries;

public record GetAllMaterialRequestsQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<MaterialRequestDto>>;

public class GetAllMaterialRequestsQueryHandler : IRequestHandler<GetAllMaterialRequestsQuery, List<MaterialRequestDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllMaterialRequestsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<MaterialRequestDto>> Handle(GetAllMaterialRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.MaterialRequest.AsNoTracking()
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
            query = query.Where(m => EF.Functions.Like(m.RequestNo, $"{term}%"));
        }

        var projected = from m in query
                        join st in _context.StatusMaster.AsNoTracking() on m.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                        join po in _context.ProductionOrder.AsNoTracking() on m.ProductionOrderId equals po.Id into poJ from po in poJ.DefaultIfEmpty()
                        where !((st != null && (st.StatusCode == "PENDING" || st.StatusCode == "DRAFT"))
                                && m.ProductionOrderId.HasValue && po != null && (po.IsDelete || !po.IsActive))
                        join c in _context.Branch.AsNoTracking() on m.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on m.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join u in _context.Users.AsNoTracking() on m.RequestedByUserId equals u.Id into uJ from u in uJ.DefaultIfEmpty()
                        orderby m.Id descending
                        select new MaterialRequestDto
                        {
                            Id = m.Id,
                            BranchId = m.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = m.PlantId,
                            PlantCode = pl != null ? pl.PlantCode : string.Empty,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            RequestNo = m.RequestNo,
                            ProductionOrderId = m.ProductionOrderId,
                            ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                            RequestedByUserId = m.RequestedByUserId,
                            RequestedByUserName = u != null ? u.UserName : string.Empty,
                            RequestDate = m.RequestDate,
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

        var requestIds = items.Select(m => m.Id).ToList();
        var itemDtos = await (from i in _context.MaterialRequestItem.AsNoTracking()
                              where !i.IsDelete && requestIds.Contains(i.MaterialRequestId)
                              join itm in _context.ItemMaster.AsNoTracking() on i.ItemId equals itm.Id into itmJ from itm in itmJ.DefaultIfEmpty()
                              join uom in _context.Uom.AsNoTracking() on i.UomId equals uom.Id into uJ from uom in uJ.DefaultIfEmpty()
                              orderby i.LineNo
                              select new MaterialRequestItemDto
                              {
                                  Id = i.Id,
                                  MaterialRequestId = i.MaterialRequestId,
                                  LineNo = i.LineNo,
                                  ItemId = i.ItemId,
                                  ItemCode = itm != null ? itm.ItemCode : string.Empty,
                                  ItemName = itm != null ? itm.ItemName : string.Empty,
                                  RequestedQuantity = i.RequestedQuantity,
                                  UomId = i.UomId,
                                  UomCode = uom != null ? uom.UomCode : string.Empty,
                                  RequestedWeight = i.RequestedWeight,
                                  Priority = i.Priority,
                                  IsActive = i.IsActive
                              }).ToListAsync(cancellationToken);

        var itemsByReq = itemDtos.ToLookup(i => i.MaterialRequestId);
        var caps = _guardService != null
            ? await _guardService.GetMaterialRequestCapabilitiesAsync(requestIds, cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        foreach (var dto in items)
        {
            dto.Items = itemsByReq[dto.Id].ToList();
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
