using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Commands;

public class UpdateCategoryCommand : IRequest<Result>
{
    public UpdateCategoryDto Dto { get; set; } = new();

    public UpdateCategoryCommand() { }
    public UpdateCategoryCommand(UpdateCategoryDto dto) => Dto = dto;
}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateCategoryCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Category
            .FirstOrDefaultAsync(c => c.Id == request.Dto.Id && !c.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Category not found.");

        var exists = await _context.Category
            .AnyAsync(c => c.BranchId == request.Dto.BranchId &&
                           c.CategoryCode.ToLower() == request.Dto.CategoryCode.Trim().ToLower() &&
                           c.Id != request.Dto.Id &&
                           !c.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another category with this code already exists for the branch.");

        if (request.Dto.ParentId.HasValue && request.Dto.ParentId.Value > 0)
        {
            if (request.Dto.ParentId.Value == request.Dto.Id)
                return Result.Failure("A category cannot be its own parent.");

            var parent = await _context.Category.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.ParentId.Value && !c.IsDelete, cancellationToken);

            if (parent == null)
                return Result.Failure("Selected parent category does not exist.");

            if (parent.BranchId != request.Dto.BranchId)
                return Result.Failure("Parent category must belong to the same branch.");

            // Cycle detection: traverse ancestors of the proposed parent. If we reach request.Dto.Id, it's a cycle!
            int? currentAncestorId = parent.ParentId;
            var visited = new HashSet<int> { request.Dto.Id, parent.Id };
            while (currentAncestorId.HasValue && currentAncestorId.Value > 0)
            {
                if (currentAncestorId.Value == request.Dto.Id)
                    return Result.Failure("Circular category hierarchy detected (cycle): the selected parent is a descendant of this category.");

                if (!visited.Add(currentAncestorId.Value))
                    break; // prevent infinite loop if existing corrupt data

                var ancestor = await _context.Category.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == currentAncestorId.Value && !c.IsDelete, cancellationToken);
                currentAncestorId = ancestor?.ParentId;
            }
        }

        entity.BranchId = request.Dto.BranchId;
        entity.CategoryImage = request.Dto.CategoryImage?.Trim();
        entity.CategoryCode = request.Dto.CategoryCode.Trim().ToUpper();
        entity.CategoryName = request.Dto.CategoryName.Trim();
        entity.ParentId = request.Dto.ParentId > 0 ? request.Dto.ParentId : null;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Category updated successfully.");
    }
}
