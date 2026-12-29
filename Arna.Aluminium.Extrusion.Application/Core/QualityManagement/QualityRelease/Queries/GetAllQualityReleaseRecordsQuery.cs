using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Queries;

public record GetAllQualityReleaseRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityReleaseRecordDto>>;

public sealed class GetAllQualityReleaseRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityReleaseRecordsQuery, List<QualityReleaseRecordDto>>
{
    public async Task<List<QualityReleaseRecordDto>> Handle(GetAllQualityReleaseRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityRelease.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new QualityReleaseRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ProductionBatchId = e.ProductionBatchId,
                ReleaseNo = e.ReleaseNo,
                ReleaseDate = e.ReleaseDate,
                ReleasedByUserId = e.ReleasedByUserId,
                ReleasedQuantity = e.ReleasedQuantity,
                ReleasedWeight = e.ReleasedWeight,
                StatusId = e.StatusId,
                QualityCheckId = e.QualityCheckId,
                WIPBatchId = e.WIPBatchId,
                UomId = e.UomId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}