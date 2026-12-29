using AccessControlConfiguration = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Configuration;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;

public class CreateConfigurationCommand : IRequest<Result<int>>
{
    public CreateConfigurationDto Dto { get; set; } = new();
}

public class CreateConfigurationCommandHandler : IRequestHandler<CreateConfigurationCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateConfigurationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateConfigurationCommand request, CancellationToken cancellationToken)
    {
        var key = request.Dto.Configkey?.Trim() ?? string.Empty;
        var exists = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(
            _context.Configuration,
            c => c.Configkey != null && c.Configkey.ToLower() == key.ToLower() &&
                 c.BranchId == request.Dto.BranchId &&
                 !c.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A configuration with this key already exists for the branch.");

        var entity = new AccessControlConfiguration
        {
            Configkey = key,
            ConfigName = request.Dto.ConfigName?.Trim() ?? string.Empty,
            ConfigValue = request.Dto.ConfigValue?.Trim() ?? string.Empty,
            Description = request.Dto.Description?.Trim(),
            BranchId = request.Dto.BranchId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Configuration.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Configuration created successfully.");
    }
}
