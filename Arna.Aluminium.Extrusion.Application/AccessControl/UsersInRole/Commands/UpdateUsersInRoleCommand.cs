using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;

public class UpdateUsersInRoleCommand : IRequest<Result>
{
    public UpdateUsersInRoleDto Dto { get; set; } = new();

    public UpdateUsersInRoleCommand() { }
    public UpdateUsersInRoleCommand(UpdateUsersInRoleDto dto) => Dto = dto;
}

public class UpdateUsersInRoleCommandHandler : IRequestHandler<UpdateUsersInRoleCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateUsersInRoleCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateUsersInRoleCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.UsersInRole.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("User role mapping not found.");

        var sessionId = (request.Dto.UpdatedBy.HasValue && request.Dto.UpdatedBy.Value > 0) ? request.Dto.UpdatedBy.Value : 1;
        var scope = (Domain.Enums.AccessScope)request.Dto.AccessScope;

        string? plantIdsJson = null;

        if (scope == Domain.Enums.AccessScope.Plant)
        {
            var validPlantIds = request.Dto.SelectedPlantIds != null
                ? request.Dto.SelectedPlantIds.Where(id => id > 0).Distinct().ToList()
                : new List<int>();

            if (!validPlantIds.Any())
            {
                return Result.Failure("Please select at least one plant when access scope is Plant.");
            }

            plantIdsJson = JsonSerializer.Serialize(validPlantIds);
        }

        entity.UserId = request.Dto.UserId;
        entity.RoleId = request.Dto.RoleId;
        entity.CompanyId = request.Dto.CompanyId > 0 ? request.Dto.CompanyId : null;
        entity.BranchId = request.Dto.BranchId > 0 ? request.Dto.BranchId : null;
        entity.AccessScope = scope;
        entity.PlantIds = plantIdsJson;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = sessionId;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("User role mapping updated successfully.");
    }
}
