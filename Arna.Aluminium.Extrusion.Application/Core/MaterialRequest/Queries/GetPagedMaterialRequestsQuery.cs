using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Queries;

public record GetPagedMaterialRequestsQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    PagedQueryRequest? Paging = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<PagedResult<MaterialRequestDto>>;

public class GetPagedMaterialRequestsQueryHandler : IRequestHandler<GetPagedMaterialRequestsQuery, PagedResult<MaterialRequestDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public GetPagedMaterialRequestsQueryHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<PagedResult<MaterialRequestDto>> Handle(GetPagedMaterialRequestsQuery request, CancellationToken cancellationToken)
    {
        var paging = request.Paging ?? new PagedQueryRequest();
        int pageNumber = paging.NormalizedPageNumber;
        int pageSize = paging.NormalizedPageSize;
        string? search = string.IsNullOrWhiteSpace(paging.SearchTerm) ? null : paging.SearchTerm.Trim();

        var countQuery = _context.MaterialRequest.AsNoTracking().Where(m => !m.IsDelete);
        if (request.BranchId > 0) countQuery = countQuery.Where(m => m.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) countQuery = countQuery.Where(m => request.AllowedBranchIds.Contains(m.BranchId));
        if (request.PlantId > 0) countQuery = countQuery.Where(m => m.PlantId == request.PlantId);
        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) countQuery = countQuery.Where(m => request.AllowedPlantIds.Contains(m.PlantId));
        if (search != null) countQuery = countQuery.Where(m => EF.Functions.Like(m.RequestNo, $"{search}%"));

        int totalCount = await countQuery.CountAsync(cancellationToken);
        var items = totalCount == 0
            ? new List<MaterialRequestDto>()
            : await _sender.Send(new GetAllMaterialRequestsQuery(request.BranchId, request.PlantId, request.AllowedPlantIds, pageNumber, pageSize, search), cancellationToken);

        return new PagedResult<MaterialRequestDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}
