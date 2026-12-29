using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Queries;

public record GetQualityInspectionSampleByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityInspectionSampleRecordDto>>;

public sealed class GetQualityInspectionSampleByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityInspectionSampleByIdQuery, Result<QualityInspectionSampleRecordDto>>
{
    public async Task<Result<QualityInspectionSampleRecordDto>> Handle(GetQualityInspectionSampleByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityInspectionSample.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityInspectionSampleRecordDto>.Success(dto)
            : Result<QualityInspectionSampleRecordDto>.Failure("QualityInspectionSample record not found.");
    }
}