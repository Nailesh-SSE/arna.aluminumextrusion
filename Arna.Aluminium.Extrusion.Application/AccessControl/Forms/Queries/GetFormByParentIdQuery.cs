using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;

public record GetFormByParentIdQuery(int ParentId) : IRequest<List<FormDto>>;

public class GetFormByParentIdQueryHandler : IRequestHandler<GetFormByParentIdQuery, List<FormDto>>
{
    private readonly IApplicationDbContext _context;

    public GetFormByParentIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FormDto>> Handle(GetFormByParentIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Forms
            .AsNoTracking()
            .Where(f => f.ParentId == request.ParentId && !f.IsDelete && f.IsActive)
            .OrderBy(f => f.DisplayIndex)
            .Select(f => new FormDto
            {
                Id = f.Id,
                FormCode = f.FormCode,
                FormName = f.FormName,
                ParentId = f.ParentId,
                FormUrl = f.FormUrl,
                MenuIconClass = f.MenuIconClass,
                ShowInMenu = f.ShowInMenu,
                IsAddEdit = f.IsAddEdit,
                IsView = f.IsView,
                DisplayIndex = f.DisplayIndex,
                IsActive = f.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
