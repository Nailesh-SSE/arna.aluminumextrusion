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

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;

public record GetAllMaterialReservationsQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<MaterialReservationDto>>;

public class GetAllMaterialReservationsQueryHandler : IRequestHandler<GetAllMaterialReservationsQuery, List<MaterialReservationDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllMaterialReservationsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<MaterialReservationDto>> Handle(GetAllMaterialReservationsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.MaterialReservation.AsNoTracking()
            .Where(r => !r.IsDelete);

        if (request.BranchId > 0)
            query = query.Where(r => r.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null)
            query = query.Where(r => request.AllowedBranchIds.Contains(r.BranchId));

        if (request.PlantId > 0)
            query = query.Where(r => r.PlantId == request.PlantId);

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(r => request.AllowedPlantIds.Contains(r.PlantId));

        var joined = from r in query
                     join st in _context.StatusMaster.AsNoTracking() on r.StatusId equals st.Id into stJ from st in stJ.DefaultIfEmpty()
                     join mri in _context.MaterialRequestItem.AsNoTracking() on r.MaterialRequestItemId equals mri.Id into mriJ from mri in mriJ.DefaultIfEmpty()
                     join mr in _context.MaterialRequest.AsNoTracking() on mri.MaterialRequestId equals mr.Id into mrJ from mr in mrJ.DefaultIfEmpty()
                     join po in _context.ProductionOrder.AsNoTracking() on mr.ProductionOrderId equals po.Id into poJ from po in poJ.DefaultIfEmpty()
                     where !((st != null && (st.StatusCode == "PENDING" || st.StatusCode == "DRAFT")) && r.ReservedQuantity <= 0m
                             && ((mr != null && (mr.IsDelete || !mr.IsActive)) || (po != null && (po.IsDelete || !po.IsActive))))
                     join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                     join pl in _context.Plant.AsNoTracking() on r.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                     join itm in _context.ItemMaster.AsNoTracking() on mri.ItemId equals itm.Id into itmJ from itm in itmJ.DefaultIfEmpty()
                     join lot in _context.RawMaterialLot.AsNoTracking() on r.RawMaterialLotId equals lot.Id into lotJ from lot in lotJ.DefaultIfEmpty()
                     join wh in _context.Warehouse.AsNoTracking() on r.WarehouseId equals wh.Id into whJ from wh in whJ.DefaultIfEmpty()
                     select new
                     {
                         Dto = new MaterialReservationDto
                         {
                             Id = r.Id,
                             BranchId = r.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = r.PlantId,
                             PlantCode = pl != null ? pl.PlantCode : string.Empty,
                             PlantName = pl != null ? pl.PlantName : string.Empty,
                             MaterialRequestItemId = r.MaterialRequestItemId,
                             MaterialRequestId = mr != null ? mr.Id : 0,
                             RequestNo = mr != null ? mr.RequestNo : string.Empty,
                             ProductionOrderId = po != null ? po.Id : (int?)null,
                             ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                             ItemId = itm != null ? itm.Id : 0,
                             ItemCode = itm != null ? itm.ItemCode : string.Empty,
                             ItemName = itm != null ? itm.ItemName : string.Empty,
                             RawMaterialLotId = r.RawMaterialLotId,
                             LotNumber = lot != null ? lot.LotNumber : string.Empty,
                             HeatNumber = lot != null ? lot.HeatNumber : string.Empty,
                             WarehouseId = r.WarehouseId,
                             WarehouseCode = wh != null ? wh.WarehouseCode : string.Empty,
                             WarehouseName = wh != null ? wh.WarehouseName : string.Empty,
                             ReservedQuantity = r.ReservedQuantity,
                             ReservedWeightKg = r.ReservedWeightKg,
                             StatusId = r.StatusId,
                             StatusCode = st != null ? st.StatusCode : string.Empty,
                             StatusName = st != null ? st.StatusName : string.Empty,
                             IsActive = r.IsActive,
                             CreatedBy = r.CreatedBy,
                             CreatedOn = r.CreatedOn
                         }
                     };

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            joined = joined.Where(x => EF.Functions.Like(x.Dto.RequestNo, $"{term}%") ||
                                       (x.Dto.ProductionOrderNo != null && x.Dto.ProductionOrderNo.Contains(term)) ||
                                       x.Dto.ItemCode.Contains(term) ||
                                       x.Dto.ItemName.Contains(term) ||
                                       (x.Dto.LotNumber != null && x.Dto.LotNumber.Contains(term)));
        }

        var ordered = joined.OrderByDescending(x => x.Dto.Id).Select(x => x.Dto);
        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? ordered.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : ordered.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        if (_guardService != null && items.Count > 0)
        {
            var caps = await _guardService.GetMaterialReservationCapabilitiesAsync(items.Select(r => r.Id).ToList(), cancellationToken);
            foreach (var dto in items)
            {
                if (caps.TryGetValue(dto.Id, out var cap))
                {
                    dto.CanEdit = cap.CanEdit;
                    dto.CanDelete = cap.CanDelete;
                    dto.CanToggleActive = cap.CanToggleActive;
                    dto.ActionLockReason = cap.ActionLockReason;
                }
            }
        }

        return items;
    }
}
