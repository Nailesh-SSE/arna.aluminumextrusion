using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Queries;

public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto?>;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
{
    private readonly IApplicationDbContext _context;

    public GetCategoryByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await (from c in _context.Category.AsNoTracking()
                            join comp in _context.Branch.AsNoTracking() on c.BranchId equals comp.Id into compGroup
                            from comp in compGroup.DefaultIfEmpty()
                            join p in _context.Category.AsNoTracking() on c.ParentId equals p.Id into parentGroup
                            from p in parentGroup.DefaultIfEmpty()
                            where c.Id == request.Id && !c.IsDelete && c.IsActive
                            select new CategoryDto
                            {
                                Id = c.Id,
                                BranchId = c.BranchId,
                                BranchName = comp != null ? comp.Name : string.Empty,
                                CategoryImage = c.CategoryImage,
                                CategoryCode = c.CategoryCode,
                                CategoryName = c.CategoryName,
                                ParentId = c.ParentId,
                                ParentCategoryName = p != null ? p.CategoryName : null,
                                IsActive = c.IsActive,
                                CreatedBy = c.CreatedBy,
                                CreatedOn = c.CreatedOn,
                                UpdatedBy = c.UpdatedBy,
                                UpdatedOn = c.UpdatedOn
                            }).FirstOrDefaultAsync(cancellationToken);

        return result;
    }
}
