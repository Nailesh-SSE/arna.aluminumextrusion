using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;

public record GetAllConfigurationQuery(int? BranchId = null) : IRequest<List<ConfigurationDto>>;

public class GetAllConfigurationQueryHandler : IRequestHandler<GetAllConfigurationQuery, List<ConfigurationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllConfigurationQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ConfigurationDto>> Handle(GetAllConfigurationQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Configuration
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive);

        if (request.BranchId.HasValue && request.BranchId > 0)
        {
            query = query.Where(c => c.BranchId == null || c.BranchId == request.BranchId);
        }

        var list = await query
            .OrderBy(c => c.Configkey)
            .ToListAsync(cancellationToken);

        var branches = await _context.Branch.AsNoTracking().ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        return list.Select(c => new ConfigurationDto
        {
            Id = c.Id,
            Configkey = c.Configkey,
            ConfigName = c.ConfigName,
            ConfigValue = c.ConfigValue,
            Description = c.Description,
            BranchId = c.BranchId,
            BranchName = c.BranchId.HasValue && branches.TryGetValue(c.BranchId.Value, out var cName) ? cName : "All Branches",
            IsActive = c.IsActive,
            UpdatedBy = c.UpdatedBy,
            UpdatedOn = c.UpdatedOn
        }).ToList();
    }
}
