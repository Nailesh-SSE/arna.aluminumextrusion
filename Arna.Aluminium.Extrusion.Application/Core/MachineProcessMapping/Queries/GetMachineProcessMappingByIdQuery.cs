using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Queries;

public record GetMachineProcessMappingByIdQuery(int Id) : IRequest<MachineProcessMappingDto?>;

public class GetMachineProcessMappingByIdQueryHandler : IRequestHandler<GetMachineProcessMappingByIdQuery, MachineProcessMappingDto?>
{
    private readonly IApplicationDbContext _context;

    public GetMachineProcessMappingByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<MachineProcessMappingDto?> Handle(GetMachineProcessMappingByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from mp in _context.MachineProcessMapping.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on mp.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join m in _context.Machine.AsNoTracking() on mp.MachineId equals m.Id into machGroup
                    from m in machGroup.DefaultIfEmpty()
                    join p in _context.ProcessMaster.AsNoTracking() on mp.ProcessId equals p.Id into procGroup
                    from p in procGroup.DefaultIfEmpty()
                    where mp.Id == request.Id && !mp.IsDelete && mp.IsActive
                    select new MachineProcessMappingDto
                    {
                        Id = mp.Id,
                        BranchId = mp.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        MachineId = mp.MachineId,
                        MachineCode = m != null ? m.MachineCode : string.Empty,
                        MachineName = m != null ? m.MachineName : string.Empty,
                        ProcessId = mp.ProcessId,
                        ProcessCode = p != null ? p.ProcessCode : string.Empty,
                        ProcessName = p != null ? p.ProcessName : string.Empty,
                        IsDefaultProcess = mp.IsDefaultProcess,
                        IsActive = mp.IsActive,
                        CreatedBy = mp.CreatedBy,
                        CreatedOn = mp.CreatedOn,
                        UpdatedBy = mp.UpdatedBy,
                        UpdatedOn = mp.UpdatedOn
                    };

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}
