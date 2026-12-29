using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Commands;

public record CreateAgeingBatchCommand(CreateAgeingBatchDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingBatchCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.Items.Count == 0) return Result<int>.Failure("At least one ageing plan item must be charged.");

        var plan = await context.AgeingPlan.AsNoTracking().FirstOrDefaultAsync(p => p.Id == dto.AgeingPlanId && p.BranchId == request.BranchId && !p.IsDelete, ct);
        if (plan == null) return Result<int>.Failure("Ageing plan not found in your scope.");

        if (dto.FurnaceId.HasValue && dto.EndTime.HasValue)
        {
            var overlap = await context.AgeingBatch.AsNoTracking().AnyAsync(b =>
                b.FurnaceId == dto.FurnaceId && !b.IsDelete && b.StartTime != null && b.EndTime != null &&
                b.StartTime < dto.EndTime && b.EndTime > dto.StartTime, ct);
            if (overlap) return Result<int>.Failure("Furnace is already scheduled during this time window.");
        }

        var runningStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.AgeingBatch, StatusConstants.Codes.InProcess, ct);
        var batch = new Domain.Entities.Core.AgeingBatch
        {
            CompanyId = plan.CompanyId, BranchId = plan.BranchId, PlantId = plan.PlantId,
            Code = DownstreamScopeHelper.GenerateDocNo("AGB", plan.PlantId), AgeingPlanId = plan.Id,
            FurnaceId = dto.FurnaceId, StartTime = dto.StartTime, EndTime = dto.EndTime,
            TargetTemperature = dto.TargetTemperature ?? plan.TargetTemperature,
            TargetSoakTimeMinutes = dto.TargetSoakTimeMinutes ?? plan.SoakTimeMinutes,
            OperatorUserId = request.UserId, StatusId = runningStatus,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.AgeingBatch.Add(batch);
        await context.SaveChangesAsync(ct);

        foreach (var item in dto.Items)
        {
            var pi = await context.AgeingPlanItem.AsNoTracking().FirstOrDefaultAsync(i => i.Id == item.AgeingPlanItemId && !i.IsDelete, ct);
            if (pi == null) return Result<int>.Failure($"AgeingPlanItem #{item.AgeingPlanItemId} not found.");
            context.AgeingBatchItem.Add(new Domain.Entities.Core.AgeingBatchItem
            {
                CompanyId = plan.CompanyId, BranchId = plan.BranchId, PlantId = plan.PlantId,
                AgeingBatchId = batch.Id, AgeingPlanItemId = pi.Id, ProductionBatchId = pi.ProductionBatchId,
                SourceWIPBatchId = pi.SourceWIPBatchId, TemperId = pi.TemperId, ChargeQuantity = item.ChargeQuantity,
                ChargeWeight = item.ChargeWeight, UomId = pi.UomId,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            });
        }
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(batch.Id, $"Ageing batch {batch.Code} started.");
    }
}
