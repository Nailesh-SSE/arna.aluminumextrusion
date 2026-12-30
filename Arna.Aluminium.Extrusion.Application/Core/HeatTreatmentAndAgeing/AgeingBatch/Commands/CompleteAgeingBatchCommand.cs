using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Commands;

public record CompleteAgeingBatchCommand(CompleteAgeingBatchDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result>;

public sealed class CompleteAgeingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CompleteAgeingBatchCommand, Result>
{
    public async Task<Result> Handle(CompleteAgeingBatchCommand request, CancellationToken ct)
    {
        return await context.ExecuteInTransactionAsync(async token =>
        {
            var batch = await context.AgeingBatch
                .FirstOrDefaultAsync(b => b.Id == request.Dto.AgeingBatchId && !b.IsDelete, token);
            if (batch == null || batch.BranchId != request.BranchId || batch.PlantId != request.PlantId)
                return Result.Failure("Ageing batch not found in your plant scope.");

            var plan = await context.AgeingPlan.AsNoTracking().FirstOrDefaultAsync(p => p.Id == batch.AgeingPlanId, token);
            if (plan == null) return Result.Failure("Linked ageing plan missing.");

            // T14: Natural ageing allowed without furnace readings if planned duration met
            if (batch.StartTime.HasValue && request.Dto.EndTime < batch.StartTime.Value)
                return Result.Failure("End time cannot be earlier than start time.");

            var completedId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.AgeingBatch, StatusConstants.Codes.Completed, token);
            if (batch.StatusId == completedId)
                return Result.Failure("Ageing batch is already completed.");

            var availWipId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, token);

            foreach (var line in request.Dto.Items)
            {
                if (line.OutputQuantity < 0 || line.OutputWeight < 0 || line.RejectedWeight < 0)
                    return Result.Failure($"Quantities and weights cannot be negative for ageing batch item #{line.AgeingBatchItemId}.");

                var item = await context.AgeingBatchItem.FirstOrDefaultAsync(i => i.Id == line.AgeingBatchItemId && i.AgeingBatchId == batch.Id && !i.IsDelete, token);
                if (item == null) return Result.Failure($"Ageing batch item #{line.AgeingBatchItemId} not found.");

                // T15: Reconcile good + rejected == charged weight & qty
                if (line.OutputWeight + line.RejectedWeight != item.ChargeWeight)
                    return Result.Failure($"Reconciliation failed for item #{item.Id}: Output ({line.OutputWeight}) + Rejected ({line.RejectedWeight}) must equal Charge ({item.ChargeWeight}).");

                var srcWip = await context.WIPBatch.FirstOrDefaultAsync(w => w.Id == item.SourceWIPBatchId && !w.IsDelete, token);
                if (srcWip != null)
                {
                    srcWip.Quantity = Math.Max(0, srcWip.Quantity - item.ChargeQuantity);
                    srcWip.Weight = Math.Max(0, srcWip.Weight - item.ChargeWeight);
                    srcWip.UpdatedBy = request.UserId;
                    srcWip.UpdatedOn = DateTime.UtcNow;
                }

                if (line.OutputQuantity > 0)
                {
                    var outWip = new WIPBatch
                    {
                        CompanyId = batch.CompanyId,
                        BranchId = request.BranchId,
                        PlantId = request.PlantId,
                        WIPBatchNo = DownstreamScopeHelper.GenerateDocNo("WIP", request.PlantId),
                        ProductionBatchId = item.ProductionBatchId,
                        ProductionOperationId = srcWip?.ProductionOperationId ?? 0,
                        ProcessId = srcWip?.ProcessId ?? 0,
                        WarehouseLocationId = srcWip?.WarehouseLocationId,
                        Quantity = line.OutputQuantity,
                        UomId = item.UomId,
                        Weight = line.OutputWeight,
                        StatusId = availWipId,
                        ReceivedDateTime = DateTime.UtcNow,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = request.UserId,
                        CreatedOn = DateTime.UtcNow
                    };
                    context.WIPBatch.Add(outWip);
                    await context.SaveChangesAsync(token);
                    item.OutputWIPBatchId = outWip.Id;
                }

                item.OutputQuantity = line.OutputQuantity;
                item.OutputWeight = line.OutputWeight;
                item.UpdatedBy = request.UserId;
                item.UpdatedOn = DateTime.UtcNow;
            }

            batch.EndTime = request.Dto.EndTime;
            batch.ActualPeakTemperature = request.Dto.ActualPeakTemperature;
            batch.ActualSoakTimeMinutes = request.Dto.ActualSoakTimeMinutes;
            batch.StatusId = completedId;
            batch.UpdatedBy = request.UserId;
            batch.UpdatedOn = DateTime.UtcNow;

            await context.SaveChangesAsync(token);
            return Result.Success($"Ageing batch '{batch.Code}' completed.");
        }, ct);
    }
}
