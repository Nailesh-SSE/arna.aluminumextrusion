using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Queries;

public record GetDieMasterByIdQuery(int Id, int BranchId = 0) : IRequest<DieMasterDto?>;

public class GetDieMasterByIdQueryHandler : IRequestHandler<GetDieMasterByIdQuery, DieMasterDto?>
{
    private readonly IApplicationDbContext _context;

    public GetDieMasterByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<DieMasterDto?> Handle(GetDieMasterByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from d in _context.DieMaster.AsNoTracking()
                         where d.Id == request.Id && (request.BranchId <= 0 || d.BranchId == request.BranchId) && !d.IsDelete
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
                         }).FirstOrDefaultAsync(cancellationToken);

        if (dto == null)
            return null;

        var bom = await (from bda in _context.BOMDieAssignment.AsNoTracking()
                         join b in _context.BillOfMaterial.AsNoTracking() on bda.BillOfMaterialId equals b.Id
                         join bs in _context.StatusMaster.AsNoTracking() on b.StatusId equals bs.Id into bsJoin
                         from bs in bsJoin.DefaultIfEmpty()
                         where bda.DieId == dto.Id && !bda.IsDelete && bda.IsActive
                         select new { b.Id, b.BOMCode, StatusName = bs != null ? bs.StatusName : null })
            .FirstOrDefaultAsync(cancellationToken)
            ?? await (from b in _context.BillOfMaterial.AsNoTracking()
                      join bs in _context.StatusMaster.AsNoTracking() on b.StatusId equals bs.Id into bsJoin
                      from bs in bsJoin.DefaultIfEmpty()
                      where b.ProfileId == dto.ProfileId && !b.IsDelete && b.IsActive
                      select new { b.Id, b.BOMCode, StatusName = bs != null ? bs.StatusName : null })
                .FirstOrDefaultAsync(cancellationToken);

        if (bom != null)
        {
            dto.BOMId = bom.Id;
            dto.BOMCode = bom.BOMCode;
            dto.BOMStatusName = bom.StatusName;
        }

        return dto;
    }
}
