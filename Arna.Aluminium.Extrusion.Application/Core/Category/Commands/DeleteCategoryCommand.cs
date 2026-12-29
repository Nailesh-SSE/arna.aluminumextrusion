using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Commands;

public record DeleteCategoryCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteCategoryCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Category
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Category not found.");

        var hasChildren = await _context.Category
            .AnyAsync(c => c.ParentId == request.Id && !c.IsDelete, cancellationToken);

        if (hasChildren)
            return Result.Failure("Cannot delete Category as it has active child categories.");

        var hasItems = await _context.ItemMaster
            .AnyAsync(i => i.CategoryId == request.Id && !i.IsDelete, cancellationToken);

        if (hasItems)
            return Result.Failure("Cannot delete Category as active Items are assigned to it.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Category deleted successfully.");
    }
}
