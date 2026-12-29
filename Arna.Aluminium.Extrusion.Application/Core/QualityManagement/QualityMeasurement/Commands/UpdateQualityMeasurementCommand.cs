using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Commands;

public record UpdateQualityMeasurementCommand(QualityMeasurementRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityMeasurementCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityMeasurementCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityMeasurementCommand request, CancellationToken ct)
    {
        var entity = await context.QualityMeasurement
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityMeasurement record not found in your scope.");

        entity.QualityInspectionResultId = request.Dto.QualityInspectionResultId;
        entity.MeasurementPoint = request.Dto.MeasurementPoint;
        entity.ReadingSequence = request.Dto.ReadingSequence;
        entity.Value = request.Dto.Value;
        entity.MeasuredAt = request.Dto.MeasuredAt;
        entity.MeasuredByUserId = request.Dto.MeasuredByUserId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityMeasurement updated successfully.");
    }
}