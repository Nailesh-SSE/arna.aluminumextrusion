using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Queries;

public record GetPagedTechnicalReviewsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    PagedQueryRequest? Paging = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<PagedResult<TechnicalFeasibilityReviewDto>>;

public class GetPagedTechnicalReviewsQueryHandler : IRequestHandler<GetPagedTechnicalReviewsQuery, PagedResult<TechnicalFeasibilityReviewDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _sender;

    public GetPagedTechnicalReviewsQueryHandler(IApplicationDbContext context, ISender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<PagedResult<TechnicalFeasibilityReviewDto>> Handle(GetPagedTechnicalReviewsQuery request, CancellationToken cancellationToken)
    {
        var paging = request.Paging ?? new PagedQueryRequest();
        int pageNumber = paging.NormalizedPageNumber;
        int pageSize = paging.NormalizedPageSize;
        string? search = string.IsNullOrWhiteSpace(paging.SearchTerm) ? null : paging.SearchTerm.Trim();

        var countQuery = _context.TechnicalFeasibilityReview.AsNoTracking().Where(r => !r.IsDelete);
        if (request.BranchId > 0) countQuery = countQuery.Where(r => r.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) countQuery = countQuery.Where(r => request.AllowedBranchIds.Contains(r.BranchId));
        if (request.PlantId > 0) countQuery = countQuery.Where(r => r.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) countQuery = countQuery.Where(r => request.AllowedPlantIds.Contains(r.PlantId));
        if (search != null) countQuery = countQuery.Where(r => EF.Functions.Like(r.ReviewNo, $"{search}%"));

        int totalCount = await countQuery.CountAsync(cancellationToken);
        var items = totalCount == 0
            ? new List<TechnicalFeasibilityReviewDto>()
            : await _sender.Send(new GetAllTechnicalReviewsQuery(request.BranchId, request.PlantId, request.AllowedPlantIds, pageNumber, pageSize, search), cancellationToken);

        return new PagedResult<TechnicalFeasibilityReviewDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}
