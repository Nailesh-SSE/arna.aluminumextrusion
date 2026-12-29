using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MachineType.Queries;

public record GetMachineTypeByIdQuery(int Id) : IRequest<MachineTypeDto?>;

public class GetMachineTypeByIdQueryHandler : IRequestHandler<GetMachineTypeByIdQuery, MachineTypeDto?>
{
    private readonly IApplicationDbContext _context;

    public GetMachineTypeByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<MachineTypeDto?> Handle(GetMachineTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from m in _context.MachineType.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on m.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    where m.Id == request.Id && !m.IsDelete && m.IsActive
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

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}
