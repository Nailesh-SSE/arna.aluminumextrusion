using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Queries;

public record GetAllCategoriesQuery(int BranchId = 0) : IRequest<List<CategoryDto>>;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCategoriesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var query = from c in _context.Category.AsNoTracking()
                    join comp in _context.Branch.AsNoTracking() on c.BranchId equals comp.Id into compGroup
                    from comp in compGroup.DefaultIfEmpty()
                    join p in _context.Category.AsNoTracking() on c.ParentId equals p.Id into parentGroup
                    from p in parentGroup.DefaultIfEmpty()
                    where !c.IsDelete && c.IsActive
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
                    };

        if (request.BranchId > 0)
        {
            query = query.Where(c => c.BranchId == request.BranchId);
        }

        return await query.OrderBy(c => c.CategoryCode).ToListAsync(cancellationToken);
    }
}
