using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Queries;

public record GetQualityPlanCheckpointByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityPlanCheckpointRecordDto>>;

public sealed class GetQualityPlanCheckpointByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityPlanCheckpointByIdQuery, Result<QualityPlanCheckpointRecordDto>>
{
    public async Task<Result<QualityPlanCheckpointRecordDto>> Handle(GetQualityPlanCheckpointByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityPlanCheckpoint.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityPlanCheckpointRecordDto>.Success(dto)
            : Result<QualityPlanCheckpointRecordDto>.Failure("QualityPlanCheckpoint record not found.");
    }
}