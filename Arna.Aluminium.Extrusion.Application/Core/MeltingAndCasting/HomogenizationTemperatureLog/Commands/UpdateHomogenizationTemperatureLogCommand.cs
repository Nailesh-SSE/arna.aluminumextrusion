using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;

public record UpdateHomogenizationTemperatureLogCommand(HomogenizationTemperatureLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateHomogenizationTemperatureLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateHomogenizationTemperatureLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateHomogenizationTemperatureLogCommand request, CancellationToken ct)
    {
        var entity = await context.HomogenizationTemperatureLog
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("HomogenizationTemperatureLog record not found in your scope.");

        entity.HomogenizationBatchId = request.Dto.HomogenizationBatchId;
        entity.RecordedAt = request.Dto.RecordedAt;
        entity.ZoneNo = request.Dto.ZoneNo;
        entity.Temperature = request.Dto.Temperature;
        entity.TargetTemperature = request.Dto.TargetTemperature;
        entity.RecordedByUserId = request.Dto.RecordedByUserId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "HomogenizationTemperatureLog updated successfully.");
    }
}