using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Queries;

public record GetProfileByIdQuery(int Id, int BranchId = 0) : IRequest<ProfileMasterDto?>;

public class GetProfileByIdQueryHandler : IRequestHandler<GetProfileByIdQuery, ProfileMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetProfileByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ProfileMasterDto?> Handle(GetProfileByIdQuery request, CancellationToken cancellationToken)
    {
        var profile = await (from p in _context.ProfileMaster.AsNoTracking()
                             join comp in _context.Branch.AsNoTracking() on p.BranchId equals comp.Id into compGroup
                             from comp in compGroup.DefaultIfEmpty()
                             join i in _context.ItemMaster.AsNoTracking() on p.ItemId equals i.Id into iGroup
                             from i in iGroup.DefaultIfEmpty()
                             join a in _context.Alloy.AsNoTracking() on p.AlloyId equals a.Id into aGroup
                             from a in aGroup.DefaultIfEmpty()
                             join t in _context.Temper.AsNoTracking() on p.TemperId equals t.Id into tGroup
                             from t in tGroup.DefaultIfEmpty()
                             where p.Id == request.Id && (request.BranchId <= 0 || p.BranchId == request.BranchId) && !p.IsDelete && p.IsActive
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
                             }).FirstOrDefaultAsync(cancellationToken);

        if (profile == null)
            return null;

        var dimensions = await (from d in _context.ProfileDimension.AsNoTracking()
                                join u in _context.Uom.AsNoTracking() on d.UomId equals u.Id into uGroup
                                from u in uGroup.DefaultIfEmpty()
                                where d.ProfileId == profile.Id && !d.IsDelete && d.IsActive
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

        var dimIds = dimensions.Select(d => d.Id).ToList();
        var tolerances = await (from tol in _context.ProfileTolerance.AsNoTracking()
                                where dimIds.Contains(tol.ProfileDimensionId) && !tol.IsDelete && tol.IsActive
                                select new ProfileToleranceDto
                                {
                                    Id = tol.Id,
                                    ProfileDimensionId = tol.ProfileDimensionId,
                                    LowerTolerance = tol.LowerTolerance,
                                    UpperTolerance = tol.UpperTolerance,
                                    ToleranceStandard = tol.ToleranceStandard,
                                    IsActive = tol.IsActive
                                }).ToListAsync(cancellationToken);

        foreach (var dim in dimensions)
        {
            dim.Tolerance = tolerances.FirstOrDefault(t => t.ProfileDimensionId == dim.Id);
        }

        var plantMappings = await (from m in _context.ProfilePlantMapping.AsNoTracking()
                                   join pl in _context.Plant.AsNoTracking() on m.PlantId equals pl.Id into plGroup
                                   from pl in plGroup.DefaultIfEmpty()
                                   join r in _context.ProcessRouteMaster.AsNoTracking() on m.DefaultProcessRouteId equals r.Id into rGroup
                                   from r in rGroup.DefaultIfEmpty()
                                   where m.ProfileId == profile.Id && !m.IsDelete && m.IsActive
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

        profile.Dimensions = dimensions;
        profile.PlantMappings = plantMappings;

        return profile;
    }
}
