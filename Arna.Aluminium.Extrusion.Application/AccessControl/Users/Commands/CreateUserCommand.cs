using AccessControlUsers = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Users;
using AccessControlUsersInRole = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.UsersInRole;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class CreateUserCommand : IRequest<Result<int>>
{
    public CreateUserDto Dto { get; set; } = new();

    public CreateUserCommand() { }
    public CreateUserCommand(CreateUserDto dto) => Dto = dto;
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Enforce that only Global Administrators can create Global user accounts
        if (request.Dto.IsGlobal)
        {
            var isCreatorGlobal = request.Dto.CreatedBy > 0 && await _context.Users.AsNoTracking()
                .Where(u => u.Id == request.Dto.CreatedBy && !u.IsDelete && u.IsActive)
                .Select(u => u.IsGlobal)
                .FirstOrDefaultAsync(cancellationToken);

            if (!isCreatorGlobal)
            {
                return Result<int>.Failure("Only Global Administrators can create Global user accounts.");
            }
        }

        var userExists = await _context.Users.AnyAsync(u => u.UserName == request.Dto.UserName && !u.IsDelete, cancellationToken);
        if (userExists)
            return Result<int>.Failure("A user with this username already exists.");

        int branchId = (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value > 0) ? request.Dto.BranchId.Value : 1;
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
                    return Result<int>.Failure("Selected branch does not belong to the selected company.");

                resolvedCompanyId ??= branchInfo.CompanyId;
            }
        }

        var entity = new AccessControlUsers
        {
            FirstName = request.Dto.FirstName.Trim(),
            LastName = request.Dto.LastName.Trim(),
            UserName = request.Dto.UserName.Trim(),
            EmailId = request.Dto.EmailId.Trim(),
            Password = request.Dto.Password.Trim(),
            ContactNo = request.Dto.ContactNo?.Trim() ?? string.Empty,
            IsLoginAllowed = request.Dto.IsLoginAllowed,
            UserTypeId = request.Dto.RoleId,
            UserType = request.Dto.UserType ?? "User",
            IsGlobal = request.Dto.IsGlobal,
            CompanyId = resolvedCompanyId,
            BranchId = request.Dto.BranchId,
            PlantId = null, // resolved below after computing primaryPlantId
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Users.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        // Resolve AccessScope and PlantIds — prefer the explicit multi-plant list from DTO;
        // fall back to the single PlantId for backward compatibility.
        var explicitPlantIds = request.Dto.PlantIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (!explicitPlantIds.Any() && request.Dto.PlantId.HasValue && request.Dto.PlantId.Value > 0)
            explicitPlantIds.Add(request.Dto.PlantId.Value);

        // If caller passed AccessScope explicitly use it; otherwise derive from Company/plant list.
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

        // Primary/default plant = first in explicit list or the direct PlantId
        int? primaryPlantId = explicitPlantIds.FirstOrDefault() is int pid && pid > 0 ? pid : request.Dto.PlantId;
        entity.PlantId = primaryPlantId;

        // Assign Role and Branch mapping
        if (request.Dto.RoleId > 0)
        {
            int? mappingCompanyId = entity.CompanyId;
            if (!mappingCompanyId.HasValue && branchId > 0)
            {
                mappingCompanyId = await _context.Branch.AsNoTracking()
                    .Where(b => b.Id == branchId && !b.IsDelete)
                    .Select(b => b.CompanyId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            _context.UsersInRole.Add(new AccessControlUsersInRole
            {
                UserId = entity.Id,
                RoleId = request.Dto.RoleId,
                CompanyId = mappingCompanyId,
                BranchId = branchId,
                AccessScope = accessScope,
                PlantIds = plantIdsJson,
                IsActive = true,
                IsDelete = false,
                CreatedBy = entity.CreatedBy,
                CreatedOn = DateTime.Now,
                UpdatedBy = entity.UpdatedBy,
                UpdatedOn = DateTime.Now
            });
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Result<int>.Success(entity.Id, "User created successfully.");
    }
}
