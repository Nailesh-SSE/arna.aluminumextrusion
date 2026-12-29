using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Queries;

public record GetQualityReleaseByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityReleaseRecordDto>>;

public sealed class GetQualityReleaseByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityReleaseByIdQuery, Result<QualityReleaseRecordDto>>
{
    public async Task<Result<QualityReleaseRecordDto>> Handle(GetQualityReleaseByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityRelease.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityReleaseRecordDto>.Success(dto)
            : Result<QualityReleaseRecordDto>.Failure("QualityRelease record not found.");
    }
}