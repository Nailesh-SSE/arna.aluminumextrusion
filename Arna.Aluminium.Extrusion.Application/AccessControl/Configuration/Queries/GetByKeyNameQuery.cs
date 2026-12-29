using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;

public record GetByKeyNameQuery(string ConfigKey, string ConfigName, int? BranchId = null) : IRequest<List<ConfigurationDto>>;

public class GetByKeyNameQueryHandler : IRequestHandler<GetByKeyNameQuery, List<ConfigurationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetByKeyNameQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ConfigurationDto>> Handle(GetByKeyNameQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Configuration
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive);

        if (!string.IsNullOrWhiteSpace(request.ConfigKey))
            query = query.Where(c => c.Configkey == request.ConfigKey);

        if (!string.IsNullOrWhiteSpace(request.ConfigName))
            query = query.Where(c => c.ConfigName == request.ConfigName);

        if (request.BranchId.HasValue && request.BranchId > 0)
            query = query.Where(c => c.BranchId == null || c.BranchId == request.BranchId);

        return await query.Select(c => new ConfigurationDto
        {
            Id = c.Id,
            Configkey = c.Configkey,
            ConfigName = c.ConfigName,
            ConfigValue = c.ConfigValue,
            Description = c.Description,
            BranchId = c.BranchId,
            IsActive = c.IsActive
        }).ToListAsync(cancellationToken);
    }
}
