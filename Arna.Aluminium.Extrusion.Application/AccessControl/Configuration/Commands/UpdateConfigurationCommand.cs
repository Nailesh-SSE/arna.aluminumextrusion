using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;

public class UpdateConfigurationCommand : IRequest<Result>
{
    public UpdateConfigurationDto Dto { get; set; } = new();
}

public class UpdateConfigurationCommandHandler : IRequestHandler<UpdateConfigurationCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateConfigurationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateConfigurationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Configuration.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Configuration not found.");

        var key = request.Dto.Configkey?.Trim() ?? string.Empty;
        var exists = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(
            _context.Configuration,
            c => c.Id != request.Dto.Id &&
                 c.Configkey != null && c.Configkey.ToLower() == key.ToLower() &&
                 c.BranchId == request.Dto.BranchId &&
                 !c.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another configuration with this key already exists for the branch.");

        entity.Configkey = key;
        entity.ConfigName = request.Dto.ConfigName?.Trim() ?? string.Empty;
        entity.ConfigValue = request.Dto.ConfigValue?.Trim() ?? string.Empty;
        entity.Description = request.Dto.Description?.Trim();
        entity.BranchId = request.Dto.BranchId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Configuration updated successfully.");
    }
}
