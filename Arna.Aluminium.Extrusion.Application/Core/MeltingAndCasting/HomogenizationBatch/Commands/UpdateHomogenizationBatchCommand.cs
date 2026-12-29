using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Commands;

public record UpdateHomogenizationBatchCommand(HomogenizationBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateHomogenizationBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateHomogenizationBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateHomogenizationBatchCommand request, CancellationToken ct)
    {
        var entity = await context.HomogenizationBatch
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("HomogenizationBatch record not found in your scope.");

        entity.BatchNo = request.Dto.BatchNo;
        entity.FurnaceMachineProcessId = request.Dto.FurnaceMachineProcessId;
        entity.TargetTemperature = request.Dto.TargetTemperature;
        entity.TargetSoakTimeMinutes = request.Dto.TargetSoakTimeMinutes;
        entity.ActualPeakTemperature = request.Dto.ActualPeakTemperature;
        entity.ActualSoakTimeMinutes = request.Dto.ActualSoakTimeMinutes;
        entity.StartTime = request.Dto.StartTime;
        entity.EndTime = request.Dto.EndTime;
        entity.OperatorUserId = request.Dto.OperatorUserId;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "HomogenizationBatch updated successfully.");
    }
}