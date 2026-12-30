using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public record ReleaseProductionOrderCommand(int Id, int ReleasedByUserId) : IRequest<Result>;

public class ReleaseProductionOrderCommandHandler : IRequestHandler<ReleaseProductionOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService? _statusLookup;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public ReleaseProductionOrderCommandHandler(IApplicationDbContext context, IStatusLookupService? statusLookup = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _statusLookup = statusLookup;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(ReleaseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var order = await _context.ProductionOrder
                .FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDelete, ct);

            if (order == null)
                return Result.Failure("Production order not found.");

            var orderStatuses = await _context.StatusMaster.AsNoTracking()
                .Where(s => !s.IsDelete && s.IsActive &&
                            ((s.StatusGroup == "PRODUCTION_ORDER" && (s.Id == order.StatusId || s.StatusCode == "RELEASED")) ||
                             (s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "SUBMITTED") ||
                             (s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "NOT_STARTED") ||
                             (s.StatusGroup == "JOB_CARD" && s.StatusCode == "DRAFT")))
                .ToListAsync(ct);

            var currentOrderStatus = orderStatuses.FirstOrDefault(s => s.Id == order.StatusId);
            if (currentOrderStatus?.StatusCode is "RELEASED" or "COMPLETED" or "CANCELLED")
                return Result.Failure($"Production order #{order.ProductionOrderNo} cannot be released because its status is '{currentOrderStatus.StatusName}'.");

            var releaseStatus = orderStatuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "RELEASED");
            if (releaseStatus != null)
                order.StatusId = releaseStatus.Id;

            order.ReleasedByUserId = request.ReleasedByUserId > 0 ? request.ReleasedByUserId : 1;
            order.ReleasedOn = DateTime.UtcNow;
            order.UpdatedBy = order.ReleasedByUserId;
            order.UpdatedOn = DateTime.Now;

            // Auto-generation / reuse: Material Request & Pending MaterialReservation (no duplicates)
            string message = $"Production order #{order.ProductionOrderNo} released successfully.";

            var poItems = await _context.ProductionOrderItem.AsNoTracking()
                .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete && i.IsActive)
                .OrderBy(i => i.LineNo)
                .ToListAsync(ct);

            await _context.SaveChangesAsync(ct);

            var (matReq, createdNewReq) = await ProductionOrderMaterialHelper.EnsurePendingMaterialRequestAndReservationAsync(
                _context, _statusLookup, order, order.ReleasedByUserId ?? 1, ct, _docNoGenerator);

            if (createdNewReq && matReq != null)
            {
                message = $"Production order #{order.ProductionOrderNo} released successfully. Material Indent #{matReq.RequestNo} queued for reservation.";
            }

            var opNotStartedStatus = orderStatuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "NOT_STARTED");
            var jcDraftStatus = orderStatuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "DRAFT");

            var autoExecMsg = await AutoGenerateOperationsAndJobCardAsync(order, poItems, opNotStartedStatus?.Id, jcDraftStatus?.Id, ct);
            if (!string.IsNullOrWhiteSpace(autoExecMsg))
                message = $"{message} {autoExecMsg}";

            return Result.Success(message);
        }, cancellationToken);
    }

    private async Task<string> AutoGenerateOperationsAndJobCardAsync(
        Domain.Entities.Core.ProductionOrder order,
        List<ProductionOrderItem> poItems,
        int? opNotStartedStatusId,
        int? jcDraftStatusId,
        CancellationToken cancellationToken)
    {
        if (!opNotStartedStatusId.HasValue || !jcDraftStatusId.HasValue || poItems.Count == 0)
            return string.Empty;

        int userId = order.ReleasedByUserId ?? 1;
        var poItemIds = poItems.Select(i => i.Id).ToList();

        var existingOpItemIds = (await _context.ProductionOperation.AsNoTracking()
            .Where(op => poItemIds.Contains(op.ProductionOrderItemId) && !op.IsDelete)
            .Select(op => op.ProductionOrderItemId)
            .Distinct()
            .ToListAsync(cancellationToken)).ToHashSet();

        var routeIds = poItems
            .Where(i => !existingOpItemIds.Contains(i.Id) && i.ProcessRouteId > 0)
            .Select(i => i.ProcessRouteId)
            .Distinct()
            .ToList();

        var stepsLookup = routeIds.Count > 0
            ? (await _context.ProcessRouteStep.AsNoTracking()
                .Where(s => routeIds.Contains(s.ProcessRouteMasterId) && !s.IsDelete && s.IsActive)
                .OrderBy(s => s.SequenceNo)
                .ToListAsync(cancellationToken))
                .ToLookup(s => s.ProcessRouteMasterId)
            : Enumerable.Empty<Domain.Entities.Core.ProcessRouteStep>().ToLookup(s => s.ProcessRouteMasterId);

        var nowUtc = DateTime.UtcNow;
        var newOperations = poItems
            .Where(i => !existingOpItemIds.Contains(i.Id) && i.ProcessRouteId > 0)
            .SelectMany(poItem =>
            {
                var steps = stepsLookup[poItem.ProcessRouteId].OrderBy(s => s.SequenceNo).ToList();
                var scheduleStart = order.PlannedStartDateTime ?? nowUtc;
                var scheduleEnd = order.PlannedFinishDateTime ?? scheduleStart.AddHours(Math.Max(1, steps.Count * 2));
                if (scheduleEnd < scheduleStart) scheduleEnd = scheduleStart.AddHours(Math.Max(1, steps.Count * 2));

                var totalMinutes = Math.Max(steps.Count * 60m, (decimal)(scheduleEnd - scheduleStart).TotalMinutes);
                bool hasExplicitDurations = steps.Any(s => (s.SetupTimeMinutes ?? 0m) + (s.RunTimeMinutes ?? 0m) > 0m);
                decimal defaultStepMinutes = steps.Count > 0 ? totalMinutes / steps.Count : 60m;

                var cursor = scheduleStart;
                var ops = new System.Collections.Generic.List<Domain.Entities.Core.ProductionOperation>(steps.Count);
                foreach (var step in steps)
                {
                    var stepMinutes = hasExplicitDurations
                        ? ((step.SetupTimeMinutes ?? 0m) + ((step.RunTimeMinutes ?? 0m) * Math.Max(1m, poItem.PlannedQuantity)) > 0m
                            ? (step.SetupTimeMinutes ?? 0m) + ((step.RunTimeMinutes ?? 0m) * Math.Max(1m, poItem.PlannedQuantity))
                            : 60m)
                        : defaultStepMinutes;

                    var opStart = cursor;
                    var opEnd = opStart.AddMinutes((double)stepMinutes);
                    cursor = opEnd;

                    ops.Add(new Domain.Entities.Core.ProductionOperation
                    {
                        BranchId = order.BranchId,
                        PlantId = order.PlantId,
                        ProductionOrderItemId = poItem.Id,
                        ProcessRouteStepId = step.Id,
                        SequenceNo = step.SequenceNo,
                        ProcessId = step.ProcessId,
                        MachineId = step.MachineId,
                        StatusId = opNotStartedStatusId.Value,
                        PlannedStart = opStart,
                        PlannedEnd = opEnd,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = userId,
                        CreatedOn = nowUtc,
                        UpdatedBy = userId,
                        UpdatedOn = nowUtc
                    });
                }
                return ops;
            })
            .ToList();

        if (newOperations.Count > 0)
        {
            _context.ProductionOperation.AddRange(newOperations);
            await _context.SaveChangesAsync(cancellationToken);
        }

        bool hasJobCard = await _context.JobCard.AsNoTracking()
            .AnyAsync(jc => jc.ProductionOrderId == order.Id && !jc.IsDelete, cancellationToken);

        if (hasJobCard)
            return newOperations.Count > 0 ? $"Generated {newOperations.Count} work step(s)." : string.Empty;

        var allOrderOpIds = await _context.ProductionOperation.AsNoTracking()
            .Where(op => poItemIds.Contains(op.ProductionOrderItemId) && !op.IsDelete && op.IsActive)
            .OrderBy(op => op.SequenceNo)
            .Select(op => op.Id)
            .ToListAsync(cancellationToken);

        if (allOrderOpIds.Count == 0)
            return string.Empty;

        string jcNo;
        if (_docNoGenerator != null)
        {
            jcNo = await _docNoGenerator.NextAsync(order.BranchId, order.PlantId, "JC", nowUtc.ToString("yyyyMM"), 4, cancellationToken);
        }
        else
        {
            var maxJcId = await _context.JobCard.AsNoTracking()
                .Where(jc => jc.BranchId == order.BranchId && jc.PlantId == order.PlantId)
                .MaxAsync(jc => (int?)jc.Id, cancellationToken) ?? 0;
            jcNo = $"JC-{nowUtc:yyyyMM}-{maxJcId + 1:D4}";
        }

        var jobCard = new Domain.Entities.Core.JobCard
        {
            BranchId = order.BranchId,
            PlantId = order.PlantId,
            ProductionOrderId = order.Id,
            JobCardNo = jcNo,
            AssignedUserId = null,
            StatusId = jcDraftStatusId.Value,
            IsActive = true,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = nowUtc,
            UpdatedBy = userId,
            UpdatedOn = nowUtc
        };

        _context.JobCard.Add(jobCard);
        await _context.SaveChangesAsync(cancellationToken);

        var jobCardOps = allOrderOpIds.Select(opId => new Domain.Entities.Core.JobCardOperation
        {
            JobCardId = jobCard.Id,
            ProductionOperationId = opId,
            StatusId = jcDraftStatusId.Value,
            IsActive = true,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = nowUtc,
            UpdatedBy = userId,
            UpdatedOn = nowUtc
        }).ToList();

        _context.JobCardOperation.AddRange(jobCardOps);
        await _context.SaveChangesAsync(cancellationToken);

        return $"Generated {newOperations.Count} work step(s) and Draft Job Card #{jcNo}.";
    }
}


