using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Queries;

public record GetBOMByIdQuery(int Id, int BranchId = 0) : IRequest<BillOfMaterialDto?>;

public class GetBOMByIdQueryHandler : IRequestHandler<GetBOMByIdQuery, BillOfMaterialDto?>
{
    private readonly IApplicationDbContext _context;

    public GetBOMByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<BillOfMaterialDto?> Handle(GetBOMByIdQuery request, CancellationToken cancellationToken)
    {
        var bom = await (from b in _context.BillOfMaterial.AsNoTracking()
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
                         where b.Id == request.Id && (request.BranchId <= 0 || b.BranchId == request.BranchId) && !b.IsDelete && b.IsActive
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
                         }).FirstOrDefaultAsync(cancellationToken);

        if (bom == null) return null;

        bom.Items = await (from bi in _context.BillOfMaterialItem.AsNoTracking()
                           join compItem in _context.ItemMaster.AsNoTracking() on bi.ComponentItemId equals compItem.Id into compItemGroup
                           from compItem in compItemGroup.DefaultIfEmpty()
                           join al in _context.Alloy.AsNoTracking() on bi.AlloyId equals al.Id into alGroup
                           from al in alGroup.DefaultIfEmpty()
                           join u in _context.Uom.AsNoTracking() on bi.UomId equals u.Id into uGroup
                           from u in uGroup.DefaultIfEmpty()
                           join proc in _context.ProcessMaster.AsNoTracking() on bi.IssueStageProcessId equals proc.Id into procGroup
                           from proc in procGroup.DefaultIfEmpty()
                           where bi.BillOfMaterialId == bom.Id && !bi.IsDelete && bi.IsActive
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
                           }).OrderBy(i => i.LineNo).ToListAsync(cancellationToken);

        bom.DieAssignments = await (from d in _context.BOMDieAssignment.AsNoTracking()
                                    join dm in _context.DieMaster.AsNoTracking() on d.DieId equals dm.Id into dmGroup
                                    from dm in dmGroup.DefaultIfEmpty()
                                    where d.BillOfMaterialId == bom.Id && !d.IsDelete && d.IsActive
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
                                    }).OrderBy(d => d.PriorityNo).ToListAsync(cancellationToken);

        return bom;
    }
}
