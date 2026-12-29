using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;

public record GetAllFormQuery : IRequest<List<FormDto>>;

public class GetAllFormQueryHandler : IRequestHandler<GetAllFormQuery, List<FormDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllFormQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FormDto>> Handle(GetAllFormQuery request, CancellationToken cancellationToken)
    {
        var forms = await _context.Forms
            .AsNoTracking()
            .Where(f => !f.IsDelete && f.IsActive)
            .OrderBy(f => f.DisplayIndex)
            .ToListAsync(cancellationToken);

        var formDict = forms.ToDictionary(f => f.Id, f => f.FormName);

        return forms.Select(f => new FormDto
        {
            Id = f.Id,
            FormCode = f.FormCode,
            FormName = f.FormName,
            ParentId = f.ParentId,
            ParentFormName = f.ParentId.HasValue && f.ParentId.Value > 0 && formDict.TryGetValue(f.ParentId.Value, out var pName) ? pName : null,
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
        }).ToList();
    }
}
