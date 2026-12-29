using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Commands;

public class CreateCategoryCommand : IRequest<Result<int>>
{
    public CreateCategoryDto Dto { get; set; } = new();

    public CreateCategoryCommand() { }
    public CreateCategoryCommand(CreateCategoryDto dto) => Dto = dto;
}

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateCategoryCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var exists = await _context.Category
            .AnyAsync(c => c.BranchId == request.Dto.BranchId &&
                           c.CategoryCode.ToLower() == request.Dto.CategoryCode.Trim().ToLower() &&
                           !c.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A category with this code already exists for the branch.");

        if (request.Dto.ParentId.HasValue && request.Dto.ParentId.Value > 0)
        {
            var parent = await _context.Category.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.ParentId.Value && !c.IsDelete, cancellationToken);

            if (parent == null)
                return Result<int>.Failure("Selected parent category does not exist.");

            if (parent.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Parent category must belong to the same branch.");
        }

        var entity = new Domain.Entities.Core.Category
        {
            BranchId = request.Dto.BranchId,
            CategoryImage = request.Dto.CategoryImage?.Trim(),
            CategoryCode = request.Dto.CategoryCode.Trim().ToUpper(),
            CategoryName = request.Dto.CategoryName.Trim(),
            ParentId = request.Dto.ParentId > 0 ? request.Dto.ParentId : null,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Category.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Category created successfully.");
    }
}
