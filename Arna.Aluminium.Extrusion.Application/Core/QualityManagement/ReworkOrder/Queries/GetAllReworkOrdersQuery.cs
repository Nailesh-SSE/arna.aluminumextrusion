using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Queries;

public record GetAllReworkOrdersQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<ReworkOrderDto>>;

public sealed class GetAllReworkOrdersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllReworkOrdersQuery, List<ReworkOrderDto>>
{
    public async Task<List<ReworkOrderDto>> Handle(GetAllReworkOrdersQuery request, CancellationToken ct)
    {
        var query = context.ReworkOrder.AsNoTracking().Where(r => !r.IsDelete);
        if (request.CompanyId > 0) query = query.Where(r => r.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(r => r.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(r => r.PlantId == request.PlantId);

        return await query.OrderByDescending(r => r.Id)
            .Select(r => new ReworkOrderDto
            {
                Id = r.Id,
                ReworkNo = r.ReworkNo,
                NonConformanceId = r.NonConformanceId,
                ProductionBatchId = r.ProductionBatchId,
                SourceWIPBatchId = r.SourceWIPBatchId,
                ReworkProcessId = r.ReworkProcessId,
                PlannedQuantity = r.PlannedQuantity,
                PlannedWeight = r.PlannedWeight,
                StatusId = r.StatusId
            }).Take(200).ToListAsync(ct);
    }
}
