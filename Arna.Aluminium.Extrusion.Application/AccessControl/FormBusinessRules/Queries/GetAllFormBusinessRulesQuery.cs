using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Queries;

public record GetAllFormBusinessRulesQuery(int FormId = 0) : IRequest<List<FormBusinessRulesDto>>;

public class GetAllFormBusinessRulesQueryHandler : IRequestHandler<GetAllFormBusinessRulesQuery, List<FormBusinessRulesDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllFormBusinessRulesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FormBusinessRulesDto>> Handle(GetAllFormBusinessRulesQuery request, CancellationToken cancellationToken)
    {
        var forms = await _context.Forms.AsNoTracking().Where(f => !f.IsDelete && f.IsActive).ToDictionaryAsync(f => f.Id, f => f.FormName, cancellationToken);

        var query = _context.FormBusinessRules.AsNoTracking().Where(r => !r.IsDelete && r.IsActive).AsQueryable();
        if (request.FormId > 0)
        {
            query = query.Where(r => r.FormId == request.FormId);
        }

        var list = await query
            .OrderBy(r => r.FormId)
            .ThenBy(r => r.RulesCode)
            .ToListAsync(cancellationToken);

        return list.Select(r => new FormBusinessRulesDto
        {
            Id = r.Id,
            FormId = r.FormId,
            FormName = forms.TryGetValue(r.FormId, out var fName) ? fName : $"Form {r.FormId}",
            Rules = r.Rules,
            RulesCode = r.RulesCode,
            RulesValue = r.RulesValue,
            IsActive = r.IsActive,
            CreatedBy = r.CreatedBy,
            CreatedOn = r.CreatedOn,
            UpdatedBy = r.UpdatedBy,
            UpdatedOn = r.UpdatedOn
        }).ToList();
    }
}
