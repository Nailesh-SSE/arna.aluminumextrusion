using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Machine.Queries;

public record GetAllMachinesQuery(int BranchId = 0, int PlantId = 0) : IRequest<List<MachineDto>>;

public class GetAllMachinesQueryHandler : IRequestHandler<GetAllMachinesQuery, List<MachineDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllMachinesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<MachineDto>> Handle(GetAllMachinesQuery request, CancellationToken cancellationToken)
    {
        var query = from m in _context.Machine.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on m.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on m.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    join mt in _context.MachineType.AsNoTracking() on m.MachineTypeId equals mt.Id into typeGroup
                    from mt in typeGroup.DefaultIfEmpty()
                    join s in _context.StatusMaster.AsNoTracking() on m.StatusId equals s.Id into statusGroup
                    from s in statusGroup.DefaultIfEmpty()
                    where !m.IsDelete && m.IsActive
                    select new MachineDto
                    {
                        Id = m.Id,
                        BranchId = m.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = m.PlantId,
                        PlantName = p != null ? p.PlantName : string.Empty,
                        MachineTypeId = m.MachineTypeId,
                        MachineTypeCode = mt != null ? mt.MachineTypeCode : string.Empty,
                        MachineTypeName = mt != null ? mt.MachineTypeName : string.Empty,
                        MachineCode = m.MachineCode,
                        MachineName = m.MachineName,
                        ImageUrl = m.ImageUrl,
                        StatusId = m.StatusId,
                        StatusCode = s != null ? s.StatusCode : string.Empty,
                        StatusName = s != null ? s.StatusName : string.Empty,
                        IsActive = m.IsActive,
                        CreatedBy = m.CreatedBy,
                        CreatedOn = m.CreatedOn,
                        UpdatedBy = m.UpdatedBy,
                        UpdatedOn = m.UpdatedOn
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(m => m.BranchId == request.BranchId);
        }

        if (request.PlantId > 0)
        {
            query = query.Where(m => m.PlantId == request.PlantId);
        }

        return await query.OrderBy(m => m.MachineName).ToListAsync(cancellationToken);
    }
}
