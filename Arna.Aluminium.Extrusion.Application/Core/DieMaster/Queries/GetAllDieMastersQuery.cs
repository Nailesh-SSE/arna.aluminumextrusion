using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Queries;

public record GetAllDieMastersQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    bool? IsActive = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null) : IRequest<List<DieMasterDto>>;

public class GetAllDieMastersQueryHandler : IRequestHandler<GetAllDieMastersQuery, List<DieMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllDieMastersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<DieMasterDto>> Handle(GetAllDieMastersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DieMaster.AsNoTracking()
            .Where(d => !d.IsDelete
                  && (!request.IsActive.HasValue || d.IsActive == request.IsActive.Value)
                  && (request.BranchId <= 0 || d.BranchId == request.BranchId)
                  && (request.PlantId <= 0 || d.PlantId == request.PlantId)
                  && (request.AllowedPlantIds == null || !request.AllowedPlantIds.Any() || request.AllowedPlantIds.Contains(d.PlantId)));

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(d => EF.Functions.Like(d.DieCode, $"{term}%") || d.DieName.Contains(term));
        }

        var joined = from d in query
                     join comp in _context.Branch.AsNoTracking().Where(c => !c.IsDelete) on d.BranchId equals comp.Id into compJoin
                     from comp in compJoin.DefaultIfEmpty()
                     join pl in _context.Plant.AsNoTracking().Where(p => !p.IsDelete) on d.PlantId equals pl.Id into plJoin
                     from pl in plJoin.DefaultIfEmpty()
                     join pr in _context.ProfileMaster.AsNoTracking().Where(p => !p.IsDelete) on d.ProfileId equals pr.Id into prJoin
                     from pr in prJoin.DefaultIfEmpty()
                     join st in _context.StatusMaster.AsNoTracking().Where(s => !s.IsDelete) on d.StatusId equals st.Id into stJoin
                     from st in stJoin.DefaultIfEmpty()
                     join loc in _context.WarehouseLocation.AsNoTracking().Where(l => !l.IsDelete) on d.LocationId equals loc.Id into locJoin
                     from loc in locJoin.DefaultIfEmpty()
                     join sup in _context.Supplier.AsNoTracking().Where(s => !s.IsDelete) on d.SupplierId equals sup.Id into supJoin
                     from sup in supJoin.DefaultIfEmpty()
                     orderby d.DieCode
                     select new DieMasterDto
                     {
                         Id = d.Id,
                         BranchId = d.BranchId,
                         BranchName = comp != null ? comp.Name : string.Empty,
                         PlantId = d.PlantId,
                         PlantName = pl != null ? pl.PlantName : string.Empty,
                         DieCode = d.DieCode,
                         DieName = d.DieName,
                         ProfileId = d.ProfileId,
                         ProfileCode = pr != null ? pr.ProfileCode : string.Empty,
                         ProfileName = pr != null ? pr.ProfileName : string.Empty,
                         DieType = d.DieType,
                         CavityCount = d.CavityCount,
                         IsCustomDie = d.IsCustomDie,
                         StatusId = d.StatusId,
                         StatusCode = st != null ? st.StatusCode : string.Empty,
                         StatusName = st != null ? st.StatusName : string.Empty,
                         LocationId = d.LocationId,
                         LocationName = loc != null ? loc.LocationName : null,
                         SupplierId = d.SupplierId,
                         SupplierName = sup != null ? sup.SupplierName : null,
                         IsQaVerified = d.IsQaVerified,
                         IsActive = d.IsActive,
                         CreatedBy = d.CreatedBy,
                         CreatedOn = d.CreatedOn,
                         UpdatedBy = d.UpdatedBy,
                         UpdatedOn = d.UpdatedOn
                     };

        if (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
        {
            joined = joined.Skip((request.PageNumber.Value - 1) * request.PageSize.Value).Take(request.PageSize.Value);
        }

        var items = await joined.ToListAsync(cancellationToken);
        if (items.Count == 0)
            return items;

        var dieIds = items.Select(i => i.Id).ToList();
        var profileIds = items.Select(i => i.ProfileId).Where(id => id > 0).Distinct().ToList();

        var dieBomMap = await (from bda in _context.BOMDieAssignment.AsNoTracking()
                               join b in _context.BillOfMaterial.AsNoTracking() on bda.BillOfMaterialId equals b.Id
                               join bs in _context.StatusMaster.AsNoTracking() on b.StatusId equals bs.Id into bsJoin
                               from bs in bsJoin.DefaultIfEmpty()
                               where dieIds.Contains(bda.DieId) && !bda.IsDelete && bda.IsActive
                               select new { bda.DieId, BomId = b.Id, b.BOMCode, StatusName = bs != null ? bs.StatusName : null })
            .ToListAsync(cancellationToken);

        var profileBomMap = profileIds.Count > 0
            ? await (from b in _context.BillOfMaterial.AsNoTracking()
                     join bs in _context.StatusMaster.AsNoTracking() on b.StatusId equals bs.Id into bsJoin
                     from bs in bsJoin.DefaultIfEmpty()
                     where b.ProfileId.HasValue && profileIds.Contains(b.ProfileId.Value) && !b.IsDelete && b.IsActive
                     select new { ProfileId = b.ProfileId!.Value, BomId = b.Id, b.BOMCode, StatusName = bs != null ? bs.StatusName : null })
                .ToListAsync(cancellationToken)
            : new();

        var dieBomLookup = dieBomMap.GroupBy(x => x.DieId).ToDictionary(g => g.Key, g => g.First());
        var profileBomLookup = profileBomMap.GroupBy(x => x.ProfileId).ToDictionary(g => g.Key, g => g.First());

        foreach (var item in items)
        {
            if (dieBomLookup.TryGetValue(item.Id, out var dbom))
            {
                item.BOMId = dbom.BomId;
                item.BOMCode = dbom.BOMCode;
                item.BOMStatusName = dbom.StatusName;
            }
            else if (profileBomLookup.TryGetValue(item.ProfileId, out var pbom))
            {
                item.BOMId = pbom.BomId;
                item.BOMCode = pbom.BOMCode;
                item.BOMStatusName = pbom.StatusName;
            }
        }

        return items;
    }
}
