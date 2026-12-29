using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Queries;

public record GetFormBusinessRulesByIdQuery(int Id) : IRequest<FormBusinessRulesDto?>;

public class GetFormBusinessRulesByIdQueryHandler : IRequestHandler<GetFormBusinessRulesByIdQuery, FormBusinessRulesDto?>
{
    private readonly IApplicationDbContext _context;

    public GetFormBusinessRulesByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FormBusinessRulesDto?> Handle(GetFormBusinessRulesByIdQuery request, CancellationToken cancellationToken)
    {
        var r = await _context.FormBusinessRules
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDelete && x.IsActive, cancellationToken);
        if (r == null) return null;

        var form = await _context.Forms
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == r.FormId && !x.IsDelete && x.IsActive, cancellationToken);

        return new FormBusinessRulesDto
        {
            Id = r.Id,
            FormId = r.FormId,
            FormName = form?.FormName ?? $"Form {r.FormId}",
            Rules = r.Rules,
            RulesCode = r.RulesCode,
            RulesValue = r.RulesValue,
            IsActive = r.IsActive,
            CreatedBy = r.CreatedBy,
            CreatedOn = r.CreatedOn,
            UpdatedBy = r.UpdatedBy,
            UpdatedOn = r.UpdatedOn
        };
    }
}
