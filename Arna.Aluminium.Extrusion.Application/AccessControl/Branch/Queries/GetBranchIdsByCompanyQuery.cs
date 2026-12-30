using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Queries;

public record GetBranchIdsByCompanyQuery(int CompanyId) : IRequest<List<int>>;

public sealed class GetBranchIdsByCompanyQueryHandler : IRequestHandler<GetBranchIdsByCompanyQuery, List<int>>
{
    private readonly IApplicationDbContext _context;

    public GetBranchIdsByCompanyQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<int>> Handle(GetBranchIdsByCompanyQuery request, CancellationToken cancellationToken)
    {
        if (request.CompanyId <= 0)
            return new List<int>();

        return await _context.Branch
            .AsNoTracking()
            .Where(b => !b.IsDelete && b.CompanyId == request.CompanyId)
            .Select(b => b.Id)
            .ToListAsync(cancellationToken);
    }
}
