using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Queries;

public record GetPagedCoolingLogsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    PagedQueryRequest? Paging = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<PagedResult<CoolingLogDto>>;

public class GetPagedCoolingLogsQueryHandler : IRequestHandler<GetPagedCoolingLogsQuery, PagedResult<CoolingLogDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public GetPagedCoolingLogsQueryHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<PagedResult<CoolingLogDto>> Handle(GetPagedCoolingLogsQuery request, CancellationToken cancellationToken)
    {
        var paging = request.Paging ?? new PagedQueryRequest();
        int pageNumber = paging.NormalizedPageNumber;
        int pageSize = paging.NormalizedPageSize;
        string? search = string.IsNullOrWhiteSpace(paging.SearchTerm) ? null : paging.SearchTerm.Trim();

        var countQuery = _context.CoolingLog.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) countQuery = countQuery.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) countQuery = countQuery.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) countQuery = countQuery.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) countQuery = countQuery.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
        {
            countQuery = countQuery.Where(e => e.IsActive && (e.OperatorUserId == uid || e.ClaimedByUserId == uid || e.CreatedBy == uid
                || _context.JobCardWorker.AsNoTracking().Any(w => !w.IsDelete && w.IsActive && w.ProductionOperationId == e.ProductionOperationId && w.UserId == uid && !w.AllocatedQuantity.HasValue)));
        }

        int totalCount = await countQuery.CountAsync(cancellationToken);
        var items = totalCount == 0
            ? new List<CoolingLogDto>()
            : await _sender.Send(new GetAllCoolingLogsQuery(request.BranchId, request.PlantId, request.AllowedPlantIds, request.FilterByUserId, pageNumber, pageSize, search), cancellationToken);

        return new PagedResult<CoolingLogDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}
