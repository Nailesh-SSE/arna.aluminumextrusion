using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Queries;

public record GetAllMachineTypesQuery(int BranchId = 0) : IRequest<List<MachineTypeDto>>;

public class GetAllMachineTypesQueryHandler : IRequestHandler<GetAllMachineTypesQuery, List<MachineTypeDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllMachineTypesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<MachineTypeDto>> Handle(GetAllMachineTypesQuery request, CancellationToken cancellationToken)
    {
        var query = from m in _context.MachineType.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on m.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where !m.IsDelete && m.IsActive
                    select new MachineTypeDto
                    {
                        Id = m.Id,
                        BranchId = m.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        MachineTypeCode = m.MachineTypeCode,
                        MachineTypeName = m.MachineTypeName,
                        Description = m.Description,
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

        return await query.OrderBy(m => m.MachineTypeName).ToListAsync(cancellationToken);
    }
}
