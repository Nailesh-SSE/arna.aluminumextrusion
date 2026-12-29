using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;

public record GetConfigurationByIdQuery(int Id) : IRequest<ConfigurationDto?>;

public class GetConfigurationByIdQueryHandler : IRequestHandler<GetConfigurationByIdQuery, ConfigurationDto?>
{
    private readonly IApplicationDbContext _context;

    public GetConfigurationByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ConfigurationDto?> Handle(GetConfigurationByIdQuery request, CancellationToken cancellationToken)
    {
        var c = await _context.Configuration
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && x.IsActive, cancellationToken);
        if (c == null) return null;

        string? cName = null;
        if (c.BranchId.HasValue)
        {
            var comp = await _context.Branch.AsNoTracking().FirstOrDefaultAsync(co => co.Id == c.BranchId.Value, cancellationToken);
            cName = comp?.Name;
        }

        return new ConfigurationDto
        {
            Id = c.Id,
            Configkey = c.Configkey,
            ConfigName = c.ConfigName,
            ConfigValue = c.ConfigValue,
            Description = c.Description,
            BranchId = c.BranchId,
            BranchName = cName ?? "All Branches",
            IsActive = c.IsActive,
            UpdatedBy = c.UpdatedBy,
            UpdatedOn = c.UpdatedOn
        };
    }
}
