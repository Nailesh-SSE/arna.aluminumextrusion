using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Queries;

public record GetAllQualityPlanCheckpointRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityPlanCheckpointRecordDto>>;

public sealed class GetAllQualityPlanCheckpointRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityPlanCheckpointRecordsQuery, List<QualityPlanCheckpointRecordDto>>
{
    public async Task<List<QualityPlanCheckpointRecordDto>> Handle(GetAllQualityPlanCheckpointRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityPlanCheckpoint.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new QualityPlanCheckpointRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                QualityPlanId = e.QualityPlanId,
                SequenceNo = e.SequenceNo,
                ProcessId = e.ProcessId,
                CheckpointCode = e.CheckpointCode,
                CheckpointName = e.CheckpointName,
                InspectionType = e.InspectionType,
                IsMandatory = e.IsMandatory,
                SamplingMethod = e.SamplingMethod,
                Description = e.Description,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}