using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Queries;

public record GetPagedDieBluePrintsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    PagedQueryRequest? Paging = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<PagedResult<DieBluePrintsDto>>;

public class GetPagedDieBluePrintsQueryHandler : IRequestHandler<GetPagedDieBluePrintsQuery, PagedResult<DieBluePrintsDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public GetPagedDieBluePrintsQueryHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<PagedResult<DieBluePrintsDto>> Handle(GetPagedDieBluePrintsQuery request, CancellationToken cancellationToken)
    {
        var paging = request.Paging ?? new PagedQueryRequest();
        int pageNumber = paging.NormalizedPageNumber;
        int pageSize = paging.NormalizedPageSize;
        string? search = string.IsNullOrWhiteSpace(paging.SearchTerm) ? null : paging.SearchTerm.Trim();

        var countQuery = _context.DieBluePrints.AsNoTracking().Where(d => !d.IsDelete);
        if (request.BranchId > 0) countQuery = countQuery.Where(d => d.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) countQuery = countQuery.Where(d => request.AllowedBranchIds.Contains(d.BranchId));
        if (request.PlantId > 0) countQuery = countQuery.Where(d => d.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) countQuery = countQuery.Where(d => request.AllowedPlantIds.Contains(d.PlantId));
        if (search != null) countQuery = countQuery.Where(d => EF.Functions.Like(d.DevelopmentNo, $"{search}%") || (d.Remarks != null && d.Remarks.Contains(search)));

        int totalCount = await countQuery.CountAsync(cancellationToken);
        var items = totalCount == 0
            ? new List<DieBluePrintsDto>()
            : await _sender.Send(new GetAllDieBluePrintsQuery(request.BranchId, request.PlantId, request.AllowedPlantIds, pageNumber, pageSize, search), cancellationToken);

        return new PagedResult<DieBluePrintsDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}
