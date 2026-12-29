using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Queries;

public record GetAllQualityInspectionSampleRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityInspectionSampleRecordDto>>;

public sealed class GetAllQualityInspectionSampleRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityInspectionSampleRecordsQuery, List<QualityInspectionSampleRecordDto>>
{
    public async Task<List<QualityInspectionSampleRecordDto>> Handle(GetAllQualityInspectionSampleRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityInspectionSample.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new QualityInspectionSampleRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                QualityCheckId = e.QualityCheckId,
                SampleNo = e.SampleNo,
                SampleIdentifier = e.SampleIdentifier,
                Quantity = e.Quantity,
                UomId = e.UomId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}