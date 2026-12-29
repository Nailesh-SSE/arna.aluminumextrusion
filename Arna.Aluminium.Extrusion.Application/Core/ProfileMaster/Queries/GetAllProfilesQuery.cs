using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Queries;

public record GetAllProfilesQuery(int BranchId = 0) : IRequest<List<ProfileMasterDto>>;

public class GetAllProfilesQueryHandler : IRequestHandler<GetAllProfilesQuery, List<ProfileMasterDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProfilesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProfileMasterDto>> Handle(GetAllProfilesQuery request, CancellationToken cancellationToken)
    {
        var query = from p in _context.ProfileMaster.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on p.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    join i in _context.ItemMaster.AsNoTracking() on p.ItemId equals i.Id into iGroup
                    from i in iGroup.DefaultIfEmpty()
                    join a in _context.Alloy.AsNoTracking() on p.AlloyId equals a.Id into aGroup
                    from a in aGroup.DefaultIfEmpty()
                    join t in _context.Temper.AsNoTracking() on p.TemperId equals t.Id into tGroup
                    from t in tGroup.DefaultIfEmpty()
                    where !p.IsDelete && p.IsActive
                    select new ProfileMasterDto
                    {
                        Id = p.Id,
                        BranchId = p.BranchId,
                        BranchName = comp != null ? comp.Name : string.Empty,
                        ItemId = p.ItemId,
                        ItemCode = i != null ? i.ItemCode : string.Empty,
                        ItemName = i != null ? i.ItemName : string.Empty,
                        ProfileCode = p.ProfileCode,
                        ProfileName = p.ProfileName,
                        DrawingNumber = p.DrawingNumber,
                        DrawingImage = p.DrawingImage,
                        AlloyId = p.AlloyId,
                        AlloyCode = a != null ? a.AlloyCode : string.Empty,
                        AlloyName = a != null ? a.AlloyName : string.Empty,
                        TemperId = p.TemperId,
                        TemperCode = t != null ? t.TemperCode : null,
                        TemperName = t != null ? t.TemperName : null,
                        NominalWeightPerMeterKg = p.NominalWeightPerMeterKg,
                        StandardLengthMm = p.StandardLengthMm,
                        IsCustomProfile = p.IsCustomProfile,
                        IsActive = p.IsActive,
                        CreatedBy = p.CreatedBy,
                        CreatedOn = p.CreatedOn,
                        UpdatedBy = p.UpdatedBy,
                        UpdatedOn = p.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(p => p.BranchId == request.BranchId);
        }

        var profiles = await query.OrderBy(p => p.ProfileCode).ToListAsync(cancellationToken);
        if (!profiles.Any())
            return profiles;

        var profileIds = profiles.Select(p => p.Id).ToList();

        var plantMappings = await (from m in _context.ProfilePlantMapping.AsNoTracking()
                                   join pl in _context.Plant.AsNoTracking() on m.PlantId equals pl.Id into plGroup
                                   from pl in plGroup.DefaultIfEmpty()
                                   join r in _context.ProcessRouteMaster.AsNoTracking() on m.DefaultProcessRouteId equals r.Id into rGroup
                                   from r in rGroup.DefaultIfEmpty()
                                   where profileIds.Contains(m.ProfileId) && !m.IsDelete && m.IsActive
                                   select new ProfilePlantMappingDto
                                   {
                                       Id = m.Id,
                                       ProfileId = m.ProfileId,
                                       PlantId = m.PlantId,
                                       PlantCode = pl != null ? pl.PlantCode : string.Empty,
                                       PlantName = pl != null ? pl.PlantName : string.Empty,
                                       DefaultProcessRouteId = m.DefaultProcessRouteId,
                                       DefaultRouteName = r != null ? r.RouteName : null,
                                       IsActive = m.IsActive
                                   }).ToListAsync(cancellationToken);

        var dimensions = await (from d in _context.ProfileDimension.AsNoTracking()
                                join u in _context.Uom.AsNoTracking() on d.UomId equals u.Id into uGroup
                                from u in uGroup.DefaultIfEmpty()
                                where profileIds.Contains(d.ProfileId) && !d.IsDelete && d.IsActive
                                orderby d.InspectionOrder ascending
                                select new ProfileDimensionDto
                                {
                                    Id = d.Id,
                                    ProfileId = d.ProfileId,
                                    DimensionCode = d.DimensionCode,
                                    DimensionName = d.DimensionName,
                                    NominalValue = d.NominalValue,
                                    UomId = d.UomId,
                                    UomCode = u != null ? u.UomCode : string.Empty,
                                    InspectionOrder = d.InspectionOrder,
                                    IsCritical = d.IsCritical,
                                    IsActive = d.IsActive
                                }).ToListAsync(cancellationToken);

        var mappingsByProfile = plantMappings.GroupBy(m => m.ProfileId).ToDictionary(g => g.Key, g => g.ToList());
        var dimensionsByProfile = dimensions.GroupBy(d => d.ProfileId).ToDictionary(g => g.Key, g => g.ToList());

        foreach (var prof in profiles)
        {
            if (mappingsByProfile.TryGetValue(prof.Id, out var pmList))
            {
                prof.PlantMappings = pmList;
            }
            if (dimensionsByProfile.TryGetValue(prof.Id, out var dimList))
            {
                prof.Dimensions = dimList;
            }
        }

        return profiles;
    }
}
