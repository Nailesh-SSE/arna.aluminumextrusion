using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Queries;

public record GetReasonCodeByIdQuery(int Id) : IRequest<ReasonCodeDto?>;

public class GetReasonCodeByIdQueryHandler : IRequestHandler<GetReasonCodeByIdQuery, ReasonCodeDto?>
{
    private readonly IApplicationDbContext _context;

    public GetReasonCodeByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ReasonCodeDto?> Handle(GetReasonCodeByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from r in _context.ReasonCode.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on r.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    where r.Id == request.Id && !r.IsDelete && r.IsActive
                    select new ReasonCodeDto
                    {
                        Id = r.Id,
                        BranchId = r.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        PlantId = r.PlantId,
                        PlantName = p != null ? p.PlantName : null,
                        ReasonType = r.ReasonType,
                        ReasonCode = r.Code,
                        ReasonName = r.ReasonName,
                        Description = r.Description,
                        IsActive = r.IsActive,
                        CreatedBy = r.CreatedBy,
                        CreatedOn = r.CreatedOn,
                        UpdatedBy = r.UpdatedBy,
                        UpdatedOn = r.UpdatedOn
                    };

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}
