using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;

public record GetFormByIdQuery(int Id) : IRequest<FormDto?>;

public class GetFormByIdQueryHandler : IRequestHandler<GetFormByIdQuery, FormDto?>
{
    private readonly IApplicationDbContext _context;

    public GetFormByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FormDto?> Handle(GetFormByIdQuery request, CancellationToken cancellationToken)
    {
        var f = await _context.Forms
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && x.IsActive, cancellationToken);
        if (f == null) return null;

        string? parentName = null;
        if (f.ParentId.HasValue && f.ParentId.Value > 0)
        {
            var parent = await _context.Forms
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == f.ParentId.Value && !x.IsDelete && x.IsActive, cancellationToken);
            parentName = parent?.FormName;
        }

        return new FormDto
        {
            Id = f.Id,
            FormCode = f.FormCode,
            FormName = f.FormName,
            ParentId = f.ParentId,
            ParentFormName = parentName,
            FormUrl = f.FormUrl,
            MenuIconClass = f.MenuIconClass,
            ShowInMenu = f.ShowInMenu,
            IsAddEdit = f.IsAddEdit,
            IsView = f.IsView,
            DisplayIndex = f.DisplayIndex,
            IsActive = f.IsActive,
            CreatedBy = f.CreatedBy,
            CreatedOn = f.CreatedOn,
            UpdatedBy = f.UpdatedBy,
            UpdatedOn = f.UpdatedOn
        };
    }
}
