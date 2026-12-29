using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Commands;

public record UpdateAgeingPlanCommand(AgeingPlanRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateAgeingPlanCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateAgeingPlanCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateAgeingPlanCommand request, CancellationToken ct)
    {
        var entity = await context.AgeingPlan
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("AgeingPlan record not found in your scope.");

        entity.PlanNo = request.Dto.PlanNo;
        entity.ProfileId = request.Dto.ProfileId;
        entity.TemperId = request.Dto.TemperId;
        entity.MachineProcessMappingId = request.Dto.MachineProcessMappingId;
        entity.TargetTemperature = request.Dto.TargetTemperature;
        entity.SoakTimeMinutes = request.Dto.SoakTimeMinutes;
        entity.PlanDate = request.Dto.PlanDate;
        entity.StatusId = request.Dto.StatusId;
        entity.AgeingType = request.Dto.AgeingType;
        entity.RampRate = request.Dto.RampRate;
        entity.CoolingMethod = request.Dto.CoolingMethod;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingPlan updated successfully.");
    }
}