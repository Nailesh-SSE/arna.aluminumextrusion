using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;

public record CheckFormCodeQuery(string FormCode) : IRequest<FormDto?>;

public class CheckFormCodeQueryHandler : IRequestHandler<CheckFormCodeQuery, FormDto?>
{
    private readonly IApplicationDbContext _context;

    public CheckFormCodeQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FormDto?> Handle(CheckFormCodeQuery request, CancellationToken cancellationToken)
    {
        var f = await _context.Forms
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.FormCode == request.FormCode && x.IsActive, cancellationToken);
        if (f == null) return null;

        return new FormDto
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
        };
    }
}
