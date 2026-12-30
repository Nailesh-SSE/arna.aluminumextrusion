using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;

public record GetPagedProductionOrdersQuery(
    int BranchId = 0,
    int PlantId = 0,
    IReadOnlyCollection<int>? AllowedPlantIds = null,
    PagedQueryRequest? Paging = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<PagedResult<ProductionOrderDto>>;

public class GetPagedProductionOrdersQueryHandler : IRequestHandler<GetPagedProductionOrdersQuery, PagedResult<ProductionOrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public GetPagedProductionOrdersQueryHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<PagedResult<ProductionOrderDto>> Handle(GetPagedProductionOrdersQuery request, CancellationToken cancellationToken)
    {
        var paging = request.Paging ?? new PagedQueryRequest();
        int pageNumber = paging.NormalizedPageNumber;
        int pageSize = paging.NormalizedPageSize;
        string? search = string.IsNullOrWhiteSpace(paging.SearchTerm) ? null : paging.SearchTerm.Trim();

        var countQuery = _context.ProductionOrder.AsNoTracking().Where(p => !p.IsDelete);
        if (request.BranchId > 0) countQuery = countQuery.Where(p => p.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) countQuery = countQuery.Where(p => request.AllowedBranchIds.Contains(p.BranchId));
        if (request.PlantId > 0) countQuery = countQuery.Where(p => p.PlantId == request.PlantId);
        if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) countQuery = countQuery.Where(p => request.AllowedPlantIds.Contains(p.PlantId));
        if (search != null) countQuery = countQuery.Where(p => EF.Functions.Like(p.ProductionOrderNo, $"{search}%") || (p.OrderType != null && p.OrderType.Contains(search)));

        int totalCount = await countQuery.CountAsync(cancellationToken);
        var items = totalCount == 0
            ? new List<ProductionOrderDto>()
            : await _sender.Send(new GetAllProductionOrdersQuery(request.BranchId, request.PlantId, request.AllowedPlantIds, pageNumber, pageSize, search), cancellationToken);

        return new PagedResult<ProductionOrderDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}
