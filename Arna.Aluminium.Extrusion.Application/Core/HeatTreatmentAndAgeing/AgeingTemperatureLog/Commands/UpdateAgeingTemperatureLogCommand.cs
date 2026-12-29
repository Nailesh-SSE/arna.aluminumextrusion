using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;

public record UpdateAgeingTemperatureLogCommand(AgeingTemperatureLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateAgeingTemperatureLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateAgeingTemperatureLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateAgeingTemperatureLogCommand request, CancellationToken ct)
    {
        var entity = await context.AgeingTemperatureLog
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("AgeingTemperatureLog record not found in your scope.");

        entity.AgeingBatchId = request.Dto.AgeingBatchId;
        entity.RecordedAt = request.Dto.RecordedAt;
        entity.ZoneNo = request.Dto.ZoneNo;
        entity.Temperature = request.Dto.Temperature;
        entity.TargetTemperature = request.Dto.TargetTemperature;
        entity.RecordedByUserId = request.Dto.RecordedByUserId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingTemperatureLog updated successfully.");
    }
}