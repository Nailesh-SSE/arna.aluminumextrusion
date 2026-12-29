using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Queries;

public record GetAllBOMsQuery(int BranchId = 0, int PlantId = 0, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<BillOfMaterialDto>>;

public class GetAllBOMsQueryHandler : IRequestHandler<GetAllBOMsQuery, List<BillOfMaterialDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllBOMsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<BillOfMaterialDto>> Handle(GetAllBOMsQuery request, CancellationToken cancellationToken)
    {
        var query = from b in _context.BillOfMaterial.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on b.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    join pl in _context.Plant.AsNoTracking() on b.PlantId equals pl.Id into plGroup
                    from pl in plGroup.DefaultIfEmpty()
                    join parent in _context.ItemMaster.AsNoTracking() on b.ParentItemId equals parent.Id into parentGroup
                    from parent in parentGroup.DefaultIfEmpty()
                    join pr in _context.ProfileMaster.AsNoTracking() on b.ProfileId equals pr.Id into prGroup
                    from pr in prGroup.DefaultIfEmpty()
                    join uom in _context.Uom.AsNoTracking() on b.BaseUomId equals uom.Id into uomGroup
                    from uom in uomGroup.DefaultIfEmpty()
                    join route in _context.ProcessRouteMaster.AsNoTracking() on b.ProcessRouteId equals route.Id into routeGroup
                    from route in routeGroup.DefaultIfEmpty()
                    join st in _context.StatusMaster.AsNoTracking() on b.StatusId equals st.Id into stGroup
                    from st in stGroup.DefaultIfEmpty()
                    where !b.IsDelete
                    select new BillOfMaterialDto
                    {
                        Id = b.Id,
                        BranchId = b.BranchId,
                        BranchName = comp != null ? comp.Name : string.Empty,
                        PlantId = b.PlantId,
                        PlantCode = pl != null ? pl.PlantCode : string.Empty,
                        PlantName = pl != null ? pl.PlantName : string.Empty,
                        BOMCode = b.BOMCode,
                        BOMName = b.BOMName,
                        ParentItemId = b.ParentItemId,
                        ParentItemCode = parent != null ? parent.ItemCode : string.Empty,
                        ParentItemName = parent != null ? parent.ItemName : string.Empty,
                        ProfileId = b.ProfileId,
                        ProfileCode = pr != null ? pr.ProfileCode : null,
                        ProfileDescription = pr != null ? pr.ProfileName : null,
                        VersionNo = b.VersionNo,
                        BaseQuantity = b.BaseQuantity,
                        BaseUomId = b.BaseUomId,
                        BaseUomCode = uom != null ? uom.UomCode : string.Empty,
                        ProcessRouteId = b.ProcessRouteId,
                        ProcessRouteCode = route != null ? route.RouteCode : null,
                        ProcessRouteName = route != null ? route.RouteName : null,
                        EffectiveFrom = b.EffectiveFrom,
                        EffectiveTo = b.EffectiveTo,
                        StatusId = b.StatusId,
                        StatusCode = st != null ? st.StatusCode : string.Empty,
                        StatusName = st != null ? st.StatusName : string.Empty,
                        IsDefault = b.IsDefault,
                        IsActive = b.IsActive,
                        CreatedBy = b.CreatedBy,
                        CreatedOn = b.CreatedOn,
                        UpdatedBy = b.UpdatedBy,
                        UpdatedOn = b.UpdatedOn
                    };

        if (request.BranchId > 0) query = query.Where(b => b.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(b => b.PlantId == request.PlantId);
        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(b => request.AllowedPlantIds.Contains(b.PlantId));

        var boms = await query.OrderBy(b => b.BOMCode).ThenByDescending(b => b.VersionNo).ToListAsync(cancellationToken);

        if (boms.Any())
        {
            var bomIds = boms.Select(b => b.Id).ToList();

            var items = await (from bi in _context.BillOfMaterialItem.AsNoTracking()
                               join compItem in _context.ItemMaster.AsNoTracking() on bi.ComponentItemId equals compItem.Id into compItemGroup
                               from compItem in compItemGroup.DefaultIfEmpty()
                               join al in _context.Alloy.AsNoTracking() on bi.AlloyId equals al.Id into alGroup
                               from al in alGroup.DefaultIfEmpty()
                               join u in _context.Uom.AsNoTracking() on bi.UomId equals u.Id into uGroup
                               from u in uGroup.DefaultIfEmpty()
                               join proc in _context.ProcessMaster.AsNoTracking() on bi.IssueStageProcessId equals proc.Id into procGroup
                               from proc in procGroup.DefaultIfEmpty()
                               where bomIds.Contains(bi.BillOfMaterialId) && !bi.IsDelete && bi.IsActive
                               select new BillOfMaterialItemDto
                               {
                                   Id = bi.Id,
                                   BillOfMaterialId = bi.BillOfMaterialId,
                                   LineNo = bi.LineNo,
                                   ComponentItemId = bi.ComponentItemId,
                                   ComponentItemCode = compItem != null ? compItem.ItemCode : string.Empty,
                                   ComponentItemName = compItem != null ? compItem.ItemName : string.Empty,
                                   AlloyId = bi.AlloyId,
                                   AlloyCode = al != null ? al.AlloyCode : null,
                                   QuantityPerBase = bi.QuantityPerBase,
                                   UomId = bi.UomId,
                                   UomCode = u != null ? u.UomCode : string.Empty,
                                   ScrapPercent = bi.ScrapPercent,
                                   IssueStageProcessId = bi.IssueStageProcessId,
                                   IssueStageProcessName = proc != null ? proc.ProcessName : null,
                                   IsRequired = bi.IsRequired,
                                   Remarks = bi.Remarks,
                                   IsActive = bi.IsActive,
                                   CreatedOn = bi.CreatedOn
                               }).ToListAsync(cancellationToken);

            var dies = await (from d in _context.BOMDieAssignment.AsNoTracking()
                              join dm in _context.DieMaster.AsNoTracking() on d.DieId equals dm.Id into dmGroup
                              from dm in dmGroup.DefaultIfEmpty()
                              where bomIds.Contains(d.BillOfMaterialId) && !d.IsDelete && d.IsActive
                              select new BOMDieAssignmentDto
                              {
                                  Id = d.Id,
                                  BillOfMaterialId = d.BillOfMaterialId,
                                  DieId = d.DieId,
                                  DieCode = dm != null ? dm.DieCode : string.Empty,
                                  DieDescription = dm != null ? dm.DieName : null,
                                  PriorityNo = d.PriorityNo,
                                  EffectiveFrom = d.EffectiveFrom,
                                  EffectiveTo = d.EffectiveTo,
                                  IsDefault = d.IsDefault,
                                  IsActive = d.IsActive,
                                  CreatedOn = d.CreatedOn
                              }).ToListAsync(cancellationToken);

            var itemLookup = items.ToLookup(i => i.BillOfMaterialId);
            var dieLookup = dies.ToLookup(d => d.BillOfMaterialId);

            foreach (var b in boms)
            {
                b.Items = itemLookup[b.Id].OrderBy(i => i.LineNo).ToList();
                b.DieAssignments = dieLookup[b.Id].OrderBy(d => d.PriorityNo).ToList();
            }
        }

        return boms;
    }
}
