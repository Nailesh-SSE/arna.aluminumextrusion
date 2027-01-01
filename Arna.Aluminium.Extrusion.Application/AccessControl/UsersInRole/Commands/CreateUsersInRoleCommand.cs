using AccessControlUsersInRole = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.UsersInRole;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;

public class CreateUsersInRoleCommand : IRequest<Result<int>>
{
    public CreateUsersInRoleDto Dto { get; set; } = new();

    public CreateUsersInRoleCommand() { }
    public CreateUsersInRoleCommand(CreateUsersInRoleDto dto) => Dto = dto;
}

public class CreateUsersInRoleCommandHandler : IRequestHandler<CreateUsersInRoleCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateUsersInRoleCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateUsersInRoleCommand request, CancellationToken cancellationToken)
    {
        var sessionId = (request.Dto.CreatedBy.HasValue && request.Dto.CreatedBy.Value > 0) ? request.Dto.CreatedBy.Value : 1;
        var scope = (Domain.Enums.AccessScope)request.Dto.AccessScope;

        string? plantIdsJson = null;

        if (scope == Domain.Enums.AccessScope.Plant)
        {
            var validPlantIds = request.Dto.SelectedPlantIds != null
                ? request.Dto.SelectedPlantIds.Where(id => id > 0).Distinct().ToList()
                : new List<int>();

            if (!validPlantIds.Any())
            {
                return Result<int>.Failure("Please select at least one plant when access scope is Plant.");
            }

            plantIdsJson = JsonSerializer.Serialize(validPlantIds);
        }

        int? targetBranchId = request.Dto.BranchId > 0 ? request.Dto.BranchId : null;

        // Check if mapping exists for this user and branch
        var existing = await _context.UsersInRole.FirstOrDefaultAsync(ur =>
            ur.UserId == request.Dto.UserId &&
            ur.BranchId == targetBranchId &&
            !ur.IsDelete, cancellationToken);

        if (existing != null)
        {
            existing.RoleId = request.Dto.RoleId;
            existing.CompanyId = request.Dto.CompanyId > 0 ? request.Dto.CompanyId : null;
            existing.AccessScope = scope;
            existing.PlantIds = plantIdsJson;
            existing.IsActive = request.Dto.IsActive;
            existing.UpdatedBy = sessionId;
            existing.UpdatedOn = DateTime.Now;
            await _context.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(existing.Id, "User role mapping updated.");
        }

        var entity = new AccessControlUsersInRole
        {
            UserId = request.Dto.UserId,
            RoleId = request.Dto.RoleId,
            CompanyId = request.Dto.CompanyId > 0 ? request.Dto.CompanyId : null,
            BranchId = targetBranchId,
            AccessScope = scope,
            PlantIds = plantIdsJson,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = sessionId,
            CreatedOn = DateTime.Now,
            UpdatedBy = sessionId,
            UpdatedOn = DateTime.Now
        };

        _context.UsersInRole.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "User assigned to role successfully.");
    }
}
