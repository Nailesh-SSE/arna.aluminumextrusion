using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Remarks;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Queries;

public record GetPagedEntityRemarksQuery(
    PagedQueryRequest Paging,
    int ScopeBranchId = 0,
    int ScopePlantId = 0,
    int ScopeCompanyId = 0,
    bool IsGlobal = false,
    bool IsCompanyScoped = false,
    List<int>? AllowedBranchIds = null,
    List<int>? AllowedPlantIds = null,
    string? ModuleName = null,
    int? EntityId = null,
    string? EntityName = null,
    string? RemarkType = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null) : IRequest<PagedResult<EntityRemarkDto>>;

public class GetPagedEntityRemarksQueryHandler : IRequestHandler<GetPagedEntityRemarksQuery, PagedResult<EntityRemarkDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPagedEntityRemarksQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<PagedResult<EntityRemarkDto>> Handle(GetPagedEntityRemarksQuery request, CancellationToken cancellationToken)
    {
        var query = _context.EntityRemark.AsNoTracking().Where(r => !r.IsDelete);

        if (!request.IsGlobal)
        {
            if (request.IsCompanyScoped && request.ScopeCompanyId > 0)
            {
                query = query.Where(r => r.CompanyId == request.ScopeCompanyId);
                if (request.AllowedBranchIds != null && request.AllowedBranchIds.Count > 0)
                    query = query.Where(r => request.AllowedBranchIds.Contains(r.BranchId));
                if (request.ScopeBranchId > 0 && (request.AllowedBranchIds == null || !request.AllowedBranchIds.Any() || request.AllowedBranchIds.Contains(request.ScopeBranchId)))
                    query = query.Where(r => r.BranchId == request.ScopeBranchId);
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
        else
        {
            if (request.ScopeCompanyId > 0)
                query = query.Where(r => r.CompanyId == request.ScopeCompanyId);
            if (request.ScopeBranchId > 0)
                query = query.Where(r => r.BranchId == request.ScopeBranchId);
            if (request.ScopePlantId > 0)
                query = query.Where(r => r.PlantId == request.ScopePlantId);
        }

        if (!string.IsNullOrWhiteSpace(request.ModuleName))
        {
            var mod = request.ModuleName.Trim();
            query = query.Where(r => r.ModuleName == mod);
        }

        if (!string.IsNullOrWhiteSpace(request.EntityName))
        {
            var ent = request.EntityName.Trim();
            query = query.Where(r => r.EntityName == ent);
        }

        if (request.EntityId.HasValue && request.EntityId.Value > 0)
        {
            query = query.Where(r => r.EntityId == request.EntityId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.RemarkType))
        {
            var rt = request.RemarkType.Trim().ToUpperInvariant();
            query = query.Where(r => r.RemarkType == rt);
        }

        if (request.FromDate.HasValue)
        {
            var fromUtc = DateTime.SpecifyKind(request.FromDate.Value.Date, DateTimeKind.Utc);
            query = query.Where(r => r.CreatedOn >= fromUtc);
        }

        if (request.ToDate.HasValue)
        {
            var toUtcExclusive = DateTime.SpecifyKind(request.ToDate.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(r => r.CreatedOn < toUtcExclusive);
        }

        var search = request.Paging.SearchTerm?.Trim();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r =>
                r.RemarkText.Contains(search) ||
                r.ModuleName.Contains(search) ||
                r.EntityName.Contains(search) ||
                (r.EntityReferenceNo != null && r.EntityReferenceNo.Contains(search)) ||
                r.RemarkType.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var pageNumber = request.Paging.PageNumber < 1 ? 1 : request.Paging.PageNumber;
        var pageSize = Math.Clamp(request.Paging.PageSize, 1, 200);

        var items = await (from r in query.OrderByDescending(x => x.CreatedOn).ThenByDescending(x => x.Id)
                               .Skip((pageNumber - 1) * pageSize).Take(pageSize)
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

        var deletedKeys = await RemarkEntityResolver.GetDeletedKeysCoreAsync(
            _context,
            items.Select(i => (i.EntityName, i.EntityId)),
            cancellationToken);

        foreach (var item in items)
        {
            var def = RemarkRegistry.FindByEntity(item.EntityName) ?? RemarkRegistry.FindByModule(item.ModuleName);
            item.ModuleDisplayName = def?.DisplayName ?? item.ModuleName;
            item.ViewUrl = RemarkRegistry.BuildViewUrl(item.ModuleName, item.EntityName, item.EntityId);
            item.IsEntityDeleted = deletedKeys.Contains($"{item.EntityName}:{item.EntityId}");
        }

        return new PagedResult<EntityRemarkDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}
