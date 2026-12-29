using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;

public record SearchNamesQuery(string Search) : IRequest<string[]>;

public class SearchNamesQueryHandler : IRequestHandler<SearchNamesQuery, string[]>
{
    private readonly IApplicationDbContext _context;

    public SearchNamesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<string[]> Handle(SearchNamesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Configuration
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive && c.ConfigName != null && c.ConfigName.Contains(request.Search))
            .Select(c => c.ConfigName!)
            .Distinct()
            .Take(10)
            .ToArrayAsync(cancellationToken);
    }
}
