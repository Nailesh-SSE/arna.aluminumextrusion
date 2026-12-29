using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;
using System.Linq;

namespace Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Queries;

public record GetAllReasonCodesQuery(int BranchId = 0, int PlantId = 0, string? ReasonType = null, IReadOnlyCollection<int>? AllowedPlantIds = null) : IRequest<List<ReasonCodeDto>>;

public class GetAllReasonCodesQueryHandler : IRequestHandler<GetAllReasonCodesQuery, List<ReasonCodeDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllReasonCodesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ReasonCodeDto>> Handle(GetAllReasonCodesQuery request, CancellationToken cancellationToken)
    {
        var query = from r in _context.ReasonCode.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into compGroup
                    from c in compGroup.DefaultIfEmpty()
                    join p in _context.Plant.AsNoTracking() on r.PlantId equals p.Id into plantGroup
                    from p in plantGroup.DefaultIfEmpty()
                    where !r.IsDelete && r.IsActive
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

        if (request.BranchId > 0)
        {
            query = query.Where(r => r.BranchId == request.BranchId);
        }

        if (request.PlantId > 0)
        {
            query = query.Where(r => r.PlantId == null || r.PlantId == request.PlantId);
        }

        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
        {
            query = query.Where(r => r.PlantId == null || request.AllowedPlantIds.Contains(r.PlantId.Value));
        }

        if (!string.IsNullOrWhiteSpace(request.ReasonType))
        {
            var rt = request.ReasonType.Trim();
            query = query.Where(r => r.ReasonType == rt);
        }

        return await query.OrderBy(r => r.ReasonType).ThenBy(r => r.ReasonName).ToListAsync(cancellationToken);
    }
}
