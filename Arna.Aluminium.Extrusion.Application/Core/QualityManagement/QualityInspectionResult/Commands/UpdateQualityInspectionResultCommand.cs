using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Commands;

public record UpdateQualityInspectionResultCommand(QualityInspectionResultRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityInspectionResultCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityInspectionResultCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityInspectionResultCommand request, CancellationToken ct)
    {
        var entity = await context.QualityInspectionResult
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityInspectionResult record not found in your scope.");

        entity.QualityCheckId = request.Dto.QualityCheckId;
        entity.TestCode = request.Dto.TestCode;
        entity.MeasuredValue = request.Dto.MeasuredValue;
        entity.TextValue = request.Dto.TextValue;
        entity.UomId = request.Dto.UomId;
        entity.LowerLimit = request.Dto.LowerLimit;
        entity.UpperLimit = request.Dto.UpperLimit;
        entity.ResultStatus = request.Dto.ResultStatus;
        entity.QualityParameterId = request.Dto.QualityParameterId;
        entity.QualityInspectionSampleId = request.Dto.QualityInspectionSampleId;
        entity.QualityPlanCheckpointParameterId = request.Dto.QualityPlanCheckpointParameterId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityInspectionResult updated successfully.");
    }
}