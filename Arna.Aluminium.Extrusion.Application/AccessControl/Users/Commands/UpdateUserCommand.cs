using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class UpdateUserCommand : IRequest<Result>
{
    public UpdateUserDto Dto { get; set; } = new();

    public UpdateUserCommand() { }
    public UpdateUserCommand(UpdateUserDto dto) => Dto = dto;
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Users.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("User not found.");

        // Enforce that only Global Administrators can modify Global user accounts
        if (entity.IsGlobal || request.Dto.IsGlobal)
        {
            var isUpdaterGlobal = request.Dto.UpdatedBy > 0 && await _context.Users.AsNoTracking()
                .Where(u => u.Id == request.Dto.UpdatedBy && !u.IsDelete && u.IsActive)
                .Select(u => u.IsGlobal)
                .FirstOrDefaultAsync(cancellationToken);

            if (!isUpdaterGlobal)
            {
                return Result.Failure("Only Global Administrators can modify Global user accounts.");
            }
        }

        // Username duplicate check — only run if a new username was explicitly provided
        if (!string.IsNullOrWhiteSpace(request.Dto.UserName))
        {
            var exists = await _context.Users.AnyAsync(u => u.UserName == request.Dto.UserName && u.Id != request.Dto.Id && !u.IsDelete, cancellationToken);
            if (exists)
                return Result.Failure("A user with this username already exists.");
        }

        entity.FirstName = request.Dto.FirstName.Trim();
        entity.LastName = request.Dto.LastName.Trim();
        // Only update UserName if explicitly provided (edit form disables this field)
        if (!string.IsNullOrWhiteSpace(request.Dto.UserName))
            entity.UserName = request.Dto.UserName.Trim();
        entity.EmailId = request.Dto.EmailId.Trim();
        entity.ContactNo = request.Dto.ContactNo?.Trim() ?? string.Empty;
        entity.IsLoginAllowed = request.Dto.IsLoginAllowed;
        entity.UserTypeId = request.Dto.RoleId;
        entity.UserType = request.Dto.UserType ?? "User";
        entity.IsGlobal = request.Dto.IsGlobal;
        int? resolvedCompanyId = request.Dto.IsGlobal
            ? null
            : (request.Dto.CompanyId > 0 ? request.Dto.CompanyId : null);

        if (!request.Dto.IsGlobal && request.Dto.BranchId.HasValue && request.Dto.BranchId.Value > 0)
        {
            var branchInfo = await _context.Branch.AsNoTracking()
                .Where(b => b.Id == request.Dto.BranchId.Value && !b.IsDelete)
                .Select(b => new { b.CompanyId })
                .FirstOrDefaultAsync(cancellationToken);

            if (branchInfo != null)
            {
                if (resolvedCompanyId.HasValue && branchInfo.CompanyId.HasValue && branchInfo.CompanyId.Value != resolvedCompanyId.Value)
                    return Result.Failure("Selected branch does not belong to the selected company.");

                resolvedCompanyId ??= branchInfo.CompanyId;
            }
        }

        entity.CompanyId = resolvedCompanyId;
        entity.BranchId = request.Dto.BranchId;
        // PlantId is computed below after resolving the full plant list
        entity.IsActive = request.Dto.IsActive;

        if (!string.IsNullOrWhiteSpace(request.Dto.Password))
        {
            entity.Password = request.Dto.Password.Trim();
        }

        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        // Resolve multi-plant scope from explicit list or fallback to single PlantId
        var explicitPlantIds = request.Dto.PlantIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (!explicitPlantIds.Any() && request.Dto.PlantId.HasValue && request.Dto.PlantId.Value > 0)
            explicitPlantIds.Add(request.Dto.PlantId.Value);

        // Cast to int to avoid Domain.Enums vs Share.Enums namespace mismatch.
        bool dtoWantsCompanyScope = (int)request.Dto.AccessScope == (int)Domain.Enums.AccessScope.Company;
        bool dtoWantsPlantScope = (int)request.Dto.AccessScope == (int)Domain.Enums.AccessScope.Plant;
        var accessScope = dtoWantsCompanyScope && request.Dto.CompanyId.HasValue && request.Dto.CompanyId.Value > 0
            ? Domain.Enums.AccessScope.Company
            : (dtoWantsPlantScope || explicitPlantIds.Any()
                ? Domain.Enums.AccessScope.Plant
                : Domain.Enums.AccessScope.Branch);

        if (accessScope == Domain.Enums.AccessScope.Company)
        {
            explicitPlantIds.Clear();
        }

        string? plantIdsJson = explicitPlantIds.Any() ? JsonSerializer.Serialize(explicitPlantIds) : null;

        // Update primary plant on the Users entity
        entity.PlantId = explicitPlantIds.FirstOrDefault() is int pid && pid > 0 ? pid : request.Dto.PlantId;

        if (request.Dto.RoleId > 0)
        {
            int effectiveBranchId = (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value > 0) ? request.Dto.BranchId.Value : 1;
            int? mappingCompanyId = entity.CompanyId;
            if (!mappingCompanyId.HasValue && effectiveBranchId > 0)
            {
                mappingCompanyId = await _context.Branch.AsNoTracking()
                    .Where(b => b.Id == effectiveBranchId && !b.IsDelete)
                    .Select(b => b.CompanyId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var userInRole = await _context.UsersInRole
                .FirstOrDefaultAsync(ur => ur.UserId == entity.Id && !ur.IsDelete, cancellationToken);

            if (userInRole != null)
            {
                userInRole.RoleId = request.Dto.RoleId;
                if (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value > 0)
                    userInRole.BranchId = request.Dto.BranchId.Value;
                userInRole.CompanyId = mappingCompanyId;
                userInRole.AccessScope = accessScope;
                userInRole.PlantIds = plantIdsJson;
                userInRole.IsActive = request.Dto.IsActive;
                userInRole.UpdatedBy = entity.UpdatedBy ?? 1;
                userInRole.UpdatedOn = DateTime.Now;
            }
            else
            {
                _context.UsersInRole.Add(new Domain.Entities.AccessControl.UsersInRole
                {
                    UserId = entity.Id,
                    RoleId = request.Dto.RoleId,
                    CompanyId = mappingCompanyId,
                    BranchId = effectiveBranchId,
                    AccessScope = accessScope,
                    PlantIds = plantIdsJson,
                    IsActive = request.Dto.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.UpdatedBy ?? 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.UpdatedBy ?? 1,
                    UpdatedOn = DateTime.Now
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("User updated successfully.");
    }
}
