using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;

public record CheckDuplicateQuery(int Id, int? BranchId, string ConfigKey, string ConfigValue) : IRequest<bool>;

public class CheckDuplicateQueryHandler : IRequestHandler<CheckDuplicateQuery, bool>
{
    private readonly IApplicationDbContext _context;

    public CheckDuplicateQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(CheckDuplicateQuery request, CancellationToken cancellationToken)
    {
        return await _context.Configuration
            .AsNoTracking()
            .AnyAsync(c =>
                c.Id != request.Id &&
                !c.IsDelete &&
                c.BranchId == request.BranchId &&
                c.Configkey == request.ConfigKey, cancellationToken);
    }
}
