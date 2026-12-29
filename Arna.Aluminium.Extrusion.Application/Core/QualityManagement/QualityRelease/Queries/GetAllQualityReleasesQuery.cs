using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Queries;

public record GetAllQualityReleasesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityReleaseDto>>;

public sealed class GetAllQualityReleasesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityReleasesQuery, List<QualityReleaseDto>>
{
    public async Task<List<QualityReleaseDto>> Handle(GetAllQualityReleasesQuery request, CancellationToken ct)
    {
        var query = context.QualityRelease.AsNoTracking().Where(q => !q.IsDelete);
        if (request.CompanyId > 0) query = query.Where(q => q.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(q => q.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(q => q.PlantId == request.PlantId);

        return await query.OrderByDescending(q => q.Id)
            .Select(q => new QualityReleaseDto
            {
                Id = q.Id,
                ReleaseNo = q.ReleaseNo,
                QualityCheckId = q.QualityCheckId,
                ProductionBatchId = q.ProductionBatchId,
                WIPBatchId = q.WIPBatchId,
                ReleasedQuantity = q.ReleasedQuantity,
                ReleasedWeight = q.ReleasedWeight,
                UomId = q.UomId,
                ReleaseDate = q.ReleaseDate,
                StatusId = q.StatusId
            }).Take(200).ToListAsync(ct);
    }
}
