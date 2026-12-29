using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;

public record SearchKeysQuery(string Search) : IRequest<string[]>;

public class SearchKeysQueryHandler : IRequestHandler<SearchKeysQuery, string[]>
{
    private readonly IApplicationDbContext _context;

    public SearchKeysQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<string[]> Handle(SearchKeysQuery request, CancellationToken cancellationToken)
    {
        return await _context.Configuration
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive && c.Configkey != null && c.Configkey.Contains(request.Search))
            .Select(c => c.Configkey!)
            .Distinct()
            .Take(10)
            .ToArrayAsync(cancellationToken);
    }
}
