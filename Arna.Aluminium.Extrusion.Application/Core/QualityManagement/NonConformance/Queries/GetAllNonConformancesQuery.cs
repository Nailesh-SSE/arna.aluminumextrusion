using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Queries;

public record GetAllNonConformancesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<NonConformanceDto>>;

public sealed class GetAllNonConformancesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllNonConformancesQuery, List<NonConformanceDto>>
{
    public async Task<List<NonConformanceDto>> Handle(GetAllNonConformancesQuery request, CancellationToken ct)
    {
        var query = context.NonConformance.AsNoTracking().Where(n => !n.IsDelete);
        if (request.CompanyId > 0) query = query.Where(n => n.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(n => n.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(n => n.PlantId == request.PlantId);

        return await query.OrderByDescending(n => n.Id)
            .Select(n => new NonConformanceDto
            {
                Id = n.Id,
                NCRNo = n.NCRNo,
                ProductionBatchId = n.ProductionBatchId,
                WIPBatchId = n.WIPBatchId,
                QualityCheckId = n.QualityCheckId,
                ReasonCodeId = n.ReasonCodeId,
                Severity = n.Severity,
                Disposition = n.Disposition,
                AffectedQuantity = n.AffectedQuantity,
                AffectedWeight = n.AffectedWeight,
                StatusId = n.StatusId
            }).Take(200).ToListAsync(ct);
    }
}
