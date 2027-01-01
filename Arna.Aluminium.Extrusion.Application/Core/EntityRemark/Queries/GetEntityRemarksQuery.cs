using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Queries;

public record GetEntityRemarksQuery(
    string ModuleName,
    int EntityId,
    int ScopeBranchId = 0,
    int ScopePlantId = 0,
    int ScopeCompanyId = 0,
    bool IsGlobal = false,
    bool IsCompanyScoped = false,
    List<int>? AllowedBranchIds = null,
    List<int>? AllowedPlantIds = null,
    string? EntityName = null) : IRequest<List<EntityRemarkDto>>;

public class GetEntityRemarksQueryHandler : IRequestHandler<GetEntityRemarksQuery, List<EntityRemarkDto>>
{
    private readonly IApplicationDbContext _context;

    public GetEntityRemarksQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<EntityRemarkDto>> Handle(GetEntityRemarksQuery request, CancellationToken cancellationToken)
    {
        var moduleName = request.ModuleName.Trim();
        var entityName = !string.IsNullOrWhiteSpace(request.EntityName)
            ? request.EntityName.Trim()
            : RemarkRegistry.FindByModule(moduleName)?.EntityName;

        var query = _context.EntityRemark.AsNoTracking()
            .Where(r => !r.IsDelete && r.ModuleName == moduleName && r.EntityId == request.EntityId);

        if (!string.IsNullOrWhiteSpace(entityName))
            query = query.Where(r => r.EntityName == entityName);

        if (!request.IsGlobal)
        {
            if (request.IsCompanyScoped && request.ScopeCompanyId > 0)
            {
                query = query.Where(r => r.CompanyId == request.ScopeCompanyId);
                if (request.AllowedBranchIds != null && request.AllowedBranchIds.Count > 0)
                    query = query.Where(r => request.AllowedBranchIds.Contains(r.BranchId));
            }
            else if (request.ScopeBranchId > 0)
            {
                query = query.Where(r => r.BranchId == request.ScopeBranchId);
            }

            if (request.AllowedPlantIds != null && request.AllowedPlantIds.Count > 0)
            {
                query = query.Where(r => !r.PlantId.HasValue || request.AllowedPlantIds.Contains(r.PlantId.Value));
            }
            else if (request.ScopePlantId > 0)
            {
                query = query.Where(r => !r.PlantId.HasValue || r.PlantId.Value == request.ScopePlantId);
            }
        }

        var items = await (from r in query
                           join u in _context.Users.AsNoTracking() on r.UserId equals u.Id into userGroup
                           from u in userGroup.DefaultIfEmpty()
                           join ho in _context.Company.AsNoTracking() on r.CompanyId equals ho.Id into hoGroup
                           from ho in hoGroup.DefaultIfEmpty()
                           join c in _context.Branch.AsNoTracking() on r.BranchId equals c.Id into compGroup
                           from c in compGroup.DefaultIfEmpty()
                           join p in _context.Plant.AsNoTracking() on r.PlantId equals p.Id into plantGroup
                           from p in plantGroup.DefaultIfEmpty()
                           orderby r.CreatedOn descending, r.Id descending
                           select new EntityRemarkDto
                           {
                               Id = r.Id,
                               RemarkText = r.RemarkText,
                               UserId = r.UserId,
                               UserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                               CompanyId = r.CompanyId,
                               CompanyName = ho != null ? ho.CompanyName : string.Empty,
                               BranchId = r.BranchId,
                               BranchName = c != null ? c.Name : string.Empty,
                               PlantId = r.PlantId,
                               PlantName = p != null ? p.PlantName : string.Empty,
                               ModuleName = r.ModuleName,
                               EntityName = r.EntityName,
                               EntityId = r.EntityId,
                               EntityReferenceNo = r.EntityReferenceNo,
                               RemarkType = r.RemarkType,
                               CreatedOn = r.CreatedOn
                           })
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            var def = RemarkRegistry.FindByEntity(item.EntityName) ?? RemarkRegistry.FindByModule(item.ModuleName);
            item.ModuleDisplayName = def?.DisplayName ?? item.ModuleName;
            item.ViewUrl = RemarkRegistry.BuildViewUrl(item.ModuleName, item.EntityName, item.EntityId);
        }

        return items;
    }
}
