using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;

public record GetPagedSalesOrdersQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    PagedQueryRequest? Paging = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<PagedResult<SalesOrderDto>>;

public class GetPagedSalesOrdersQueryHandler : IRequestHandler<GetPagedSalesOrdersQuery, PagedResult<SalesOrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public GetPagedSalesOrdersQueryHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<PagedResult<SalesOrderDto>> Handle(GetPagedSalesOrdersQuery request, CancellationToken cancellationToken)
    {
        var paging = request.Paging ?? new PagedQueryRequest();
        int pageNumber = paging.NormalizedPageNumber;
        int pageSize = paging.NormalizedPageSize;
        string? search = string.IsNullOrWhiteSpace(paging.SearchTerm) ? null : paging.SearchTerm.Trim();

        var countQuery = _context.SalesOrder.AsNoTracking().Where(o => !o.IsDelete);
        if (request.BranchId > 0) countQuery = countQuery.Where(o => o.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) countQuery = countQuery.Where(o => request.AllowedBranchIds.Contains(o.BranchId));
        if (request.PlantId > 0) countQuery = countQuery.Where(o => o.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) countQuery = countQuery.Where(o => request.AllowedPlantIds.Contains(o.PlantId));
        if (search != null)
            countQuery = countQuery.Where(o => EF.Functions.Like(o.OrderNo, $"{search}%") || (o.CustomerPONo != null && o.CustomerPONo.Contains(search)));

        int totalCount = await countQuery.CountAsync(cancellationToken);
        var items = totalCount == 0
            ? new List<SalesOrderDto>()
            : await _sender.Send(new GetAllSalesOrdersQuery(request.BranchId, request.PlantId, request.AllowedPlantIds, pageNumber, pageSize, search), cancellationToken);

        return new PagedResult<SalesOrderDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}
