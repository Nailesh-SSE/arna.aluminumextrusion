using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Commands;

public record CreateAgeingPlanCommand(CreateAgeingPlanDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingPlanCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingPlanCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingPlanCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.Items.Count == 0) return Result<int>.Failure("At least one WIP batch item is required for an ageing plan.");

        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var openStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.AgeingPlan, StatusConstants.Codes.Open, ct);
        var plan = new Domain.Entities.Core.AgeingPlan
        {
            CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
            PlanNo = DownstreamScopeHelper.GenerateDocNo("AGP", request.PlantId),
            AgeingType = dto.AgeingType, ProfileId = dto.ProfileId, TemperId = dto.TemperId,
            MachineProcessMappingId = dto.MachineProcessMappingId, TargetTemperature = dto.TargetTemperature,
            SoakTimeMinutes = dto.SoakTimeMinutes, PlanDate = dto.PlanDate, RampRate = dto.RampRate, CoolingMethod = dto.CoolingMethod,
            StatusId = openStatus, IsActive = true, IsDelete = false,
            CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.AgeingPlan.Add(plan);
        await context.SaveChangesAsync(ct);

        foreach (var item in dto.Items)
        {
            var wip = await context.WIPBatch.AsNoTracking().FirstOrDefaultAsync(w => w.Id == item.SourceWIPBatchId && w.BranchId == request.BranchId && !w.IsDelete, ct);
            if (wip == null) return Result<int>.Failure($"WIPBatch #{item.SourceWIPBatchId} not found.");
            context.AgeingPlanItem.Add(new Domain.Entities.Core.AgeingPlanItem
            {
                CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                AgeingPlanId = plan.Id, ProductionBatchId = wip.ProductionBatchId, SourceWIPBatchId = wip.Id,
                TemperId = item.TemperId ?? dto.TemperId, PlannedQuantity = item.PlannedQuantity, PlannedWeight = item.PlannedWeight,
                UomId = wip.UomId, IsActive = true, IsDelete = false,
                CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            });
        }
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(plan.Id, $"Ageing plan {plan.PlanNo} created.");
    }
}
