using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;

public record UpdateAgeingBatchCommand(AgeingBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateAgeingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateAgeingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateAgeingBatchCommand request, CancellationToken ct)
    {
        var entity = await context.AgeingBatch
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("AgeingBatch record not found in your scope.");

        entity.Code = request.Dto.Code;
        entity.FurnaceId = request.Dto.FurnaceId;
        entity.ChargeDate = request.Dto.ChargeDate;
        entity.ChargeShiftId = request.Dto.ChargeShiftId;
        entity.StartTime = request.Dto.StartTime;
        entity.EndTime = request.Dto.EndTime;
        entity.StatusId = request.Dto.StatusId;
        entity.AgeingPlanId = request.Dto.AgeingPlanId;
        entity.TargetTemperature = request.Dto.TargetTemperature;
        entity.TargetSoakTimeMinutes = request.Dto.TargetSoakTimeMinutes;
        entity.ActualPeakTemperature = request.Dto.ActualPeakTemperature;
        entity.ActualSoakTimeMinutes = request.Dto.ActualSoakTimeMinutes;
        entity.OperatorUserId = request.Dto.OperatorUserId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingBatch updated successfully.");
    }
}