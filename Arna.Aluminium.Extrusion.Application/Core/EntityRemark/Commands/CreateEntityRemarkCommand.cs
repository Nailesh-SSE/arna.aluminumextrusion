using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;

public record CreateEntityRemarkCommand(CreateEntityRemarkDto Dto) : IRequest<Result<int>>;

public class CreateEntityRemarkCommandHandler : IRequestHandler<CreateEntityRemarkCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateEntityRemarkCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateEntityRemarkCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (string.IsNullOrWhiteSpace(dto.RemarkText))
            return Result<int>.Failure("Remark text is required.");

        if (string.IsNullOrWhiteSpace(dto.ModuleName) || string.IsNullOrWhiteSpace(dto.EntityName) || dto.EntityId <= 0)
            return Result<int>.Failure("Valid module name, entity name, and record ID are required.");

        if (dto.BranchId <= 0)
            return Result<int>.Failure("Branch ID is required for remark logging.");

        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Specified branch does not exist.");

        int effectiveUserId = dto.UserId > 0 ? dto.UserId : 1;
        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == effectiveUserId && !u.IsDelete, cancellationToken);
        if (user == null)
            return Result<int>.Failure("Remark creator user not found.");

        // Enforce organisational scope on backend (never trust caller alone)
        if (!user.IsGlobal)
        {
            var isCompanyScopedMapping = await _context.UsersInRole.AsNoTracking()
                .AnyAsync(ur => ur.UserId == user.Id && ur.IsActive && !ur.IsDelete && ur.AccessScope == Domain.Enums.AccessScope.Company, cancellationToken);

            if ((isCompanyScopedMapping || !user.BranchId.HasValue) && user.CompanyId.HasValue && user.CompanyId.Value > 0)
            {
                if (branch.CompanyId != user.CompanyId.Value)
                    return Result<int>.Failure("You are not authorized to log remarks for a branch outside your Company.");
            }
            else if (user.BranchId.HasValue && user.BranchId.Value != dto.BranchId)
            {
                return Result<int>.Failure("You are not authorized to log remarks outside your branch.");
            }
            else if (user.PlantId.HasValue && user.PlantId.Value > 0 && dto.PlantId.HasValue && dto.PlantId.Value != user.PlantId.Value)
            {
                return Result<int>.Failure("You are not authorized to log remarks outside your plant.");
            }
        }

        if (dto.PlantId.HasValue && dto.PlantId.Value > 0)
        {
            var plantValid = await _context.Plant.AsNoTracking()
                .AnyAsync(p => p.Id == dto.PlantId.Value && p.BranchId == dto.BranchId && !p.IsDelete, cancellationToken);
            if (!plantValid)
                return Result<int>.Failure("Selected plant does not belong to the specified branch.");
        }

        // Snapshot CompanyId from the authoritative Branch record (fallback to DTO only if branch has none)
        int? companyId = branch.CompanyId ?? (dto.CompanyId > 0 ? dto.CompanyId : null);

        var entity = new Domain.Entities.Core.EntityRemark
        {
            RemarkText = dto.RemarkText.Trim(),
            UserId = user.Id,
            CompanyId = companyId,
            BranchId = branch.Id,
            PlantId = dto.PlantId > 0 ? dto.PlantId : null,
            ModuleName = dto.ModuleName.Trim(),
            EntityName = dto.EntityName.Trim(),
            EntityId = dto.EntityId,
            RemarkType = string.IsNullOrWhiteSpace(dto.RemarkType) ? "GENERAL" : dto.RemarkType.Trim().ToUpperInvariant(),
            IsActive = true,
            IsDelete = false,
            CreatedBy = user.Id,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = user.Id,
            UpdatedOn = DateTime.UtcNow
        };

        await _context.EntityRemark.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Remark logged successfully.");
    }
}
