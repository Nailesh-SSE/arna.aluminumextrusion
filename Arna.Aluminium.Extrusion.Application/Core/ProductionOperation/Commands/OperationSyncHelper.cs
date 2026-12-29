using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

internal sealed record OperationSyncRequest(
    int ProductionOperationId,
    bool IsFinalConfirmation,
    int SessionUserId,
    int? MachineId = null,
    DateTime? StartTime = null,
    DateTime? EndTime = null,
    int? SupervisorUserId = null,
    bool HasEndedLog = false,
    bool AllowShortageClosure = false,
    string? ShortageClosureReason = null,
    bool ForceHoldStatus = false);

internal static class OperationSyncHelper
{
    private sealed record StatusInfo(int Id, string StatusGroup, string StatusCode);

    public static async Task<Result> ValidateFinalConfirmationAsync(
        IApplicationDbContext context,
        int productionOperationId,
        bool isFinalConfirmation,
        bool allowShortageClosure,
        string? shortageClosureReason,
        decimal? pendingLogQuantityOrWeight,
        CancellationToken cancellationToken)
    {
        if (!isFinalConfirmation || productionOperationId <= 0)
            return Result.Success();

        var opInfo = await (from op in context.ProductionOperation.AsNoTracking()
                            join poi in context.ProductionOrderItem.AsNoTracking() on op.ProductionOrderItemId equals poi.Id
                            where op.Id == productionOperationId && !op.IsDelete && !poi.IsDelete
                            select new { op.Id, poi.PlannedQuantity })
            .FirstOrDefaultAsync(cancellationToken);

        if (opInfo == null || opInfo.PlannedQuantity <= 0m)
            return Result.Success();

        decimal existingOutputs = await context.ProductionOutput.AsNoTracking()
            .Where(o => o.ProductionOperationId == productionOperationId && !o.IsDelete)
            .SumAsync(o => o.Quantity, cancellationToken);

        decimal existingRejections = await context.ProductionRejection.AsNoTracking()
            .Where(r => r.ProductionOperationId == productionOperationId && !r.IsDelete)
            .SumAsync(r => r.RejectedQuantity, cancellationToken);

        decimal cumulative = existingOutputs + existingRejections + (pendingLogQuantityOrWeight ?? 0m);
        if (cumulative > 0m && cumulative < opInfo.PlannedQuantity && !allowShortageClosure)
        {
            return Result.Failure(
                $"Final confirmation blocked: cumulative quantity ({cumulative:0.###}) is less than Planned Quantity ({opInfo.PlannedQuantity:0.###}). " +
                "Enable 'Authorize Shortage Closure' with a reason to close short.");
        }

        if (allowShortageClosure && string.IsNullOrWhiteSpace(shortageClosureReason))
            return Result.Failure("Shortage Closure Reason is required when authorizing final closure with a shortage.");

        return Result.Success();
    }

    public static async Task SyncOperationAndJobCardAsync(
        IApplicationDbContext context,
        OperationSyncRequest req,
        CancellationToken cancellationToken)
    {
        if (req.ProductionOperationId <= 0) return;

        var op = await context.ProductionOperation
            .FirstOrDefaultAsync(o => o.Id == req.ProductionOperationId && !o.IsDelete, cancellationToken);
        if (op == null) return;

        var statuses = await LoadExecutionStatusesAsync(context, cancellationToken);
        var opCurrentCode = statuses.FirstOrDefault(s => s.Id == op.StatusId)?.StatusCode;
        if (opCurrentCode is "CANCELLED") return;

        var opNotStartedId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "NOT_STARTED")?.Id;
        var opInProgressId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "IN_PROGRESS")?.Id;
        var opPartialId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "PARTIALLY_COMPLETED")?.Id ?? opInProgressId;
        var opHoldId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "HOLD")?.Id;
        var opCompletedId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "COMPLETED")?.Id;

        var nowUtc = DateTime.UtcNow;
        int actorId = req.SessionUserId > 0 ? req.SessionUserId : 1;

        var window = await ComputeOperationActualWindowAsync(context, op.Id, op.ProcessId, cancellationToken);
        bool hasPendingWork = await HasIncompleteTasksForOperationAsync(context, op.Id, cancellationToken);
        bool isCompleted = (req.IsFinalConfirmation || window.HasFinalLog) && !hasPendingWork;
        bool hasQualityHold = req.ForceHoldStatus || window.HasQualityHold;

        if (hasQualityHold && opHoldId.HasValue)
        {
            op.StatusId = opHoldId.Value;
        }
        else if (isCompleted && opCompletedId.HasValue)
        {
            op.StatusId = opCompletedId.Value;
        }
        else if ((req.HasEndedLog || window.HasAnyEndedLog || (hasPendingWork && (req.IsFinalConfirmation || window.HasFinalLog))) && opPartialId.HasValue)
        {
            op.StatusId = opPartialId.Value;
        }
        else if ((window.HasAnyLog || req.StartTime.HasValue) && opInProgressId.HasValue)
        {
            op.StatusId = opInProgressId.Value;
        }
        else if (opNotStartedId.HasValue)
        {
            op.StatusId = opNotStartedId.Value;
        }

        if ((!op.MachineId.HasValue || op.MachineId.Value <= 0) && req.MachineId is > 0)
            op.MachineId = req.MachineId.Value;

        op.ActualStart = window.MinStart ?? req.StartTime;
        // ActualEnd is ONLY set when the operation is finally completed
        op.ActualEnd = isCompleted
            ? (window.MaxEnd ?? req.EndTime ?? nowUtc)
            : null;

        ApplyScheduleVariance(op);

        op.UpdatedBy = actorId;
        op.UpdatedOn = nowUtc;

        if (window.HasAnyLog || req.StartTime.HasValue)
        {
            await UpsertOperationOperatorAsync(
                context, op.BranchId, op.PlantId, op.Id, actorId, "PRIMARY_OPERATOR",
                req.StartTime ?? op.ActualStart, isCompleted ? op.ActualEnd : req.EndTime, nowUtc, cancellationToken);

            if (req.SupervisorUserId is > 0 && req.SupervisorUserId.Value != actorId)
            {
                await UpsertOperationOperatorAsync(
                    context, op.BranchId, op.PlantId, op.Id, req.SupervisorUserId.Value, "SUPERVISOR",
                    req.StartTime ?? op.ActualStart, isCompleted ? op.ActualEnd : req.EndTime, nowUtc, cancellationToken);
            }
        }

        await SyncJobCardsInternalAsync(context, op.Id, op.StatusId, actorId, statuses, nowUtc, cancellationToken);
        await SyncProductionOrderInternalAsync(context, op.ProductionOrderItemId, actorId, statuses, nowUtc, cancellationToken);
    }

    public static Task RecalculateAfterLogChangeAsync(
        IApplicationDbContext context,
        int? productionOperationId,
        int userId,
        CancellationToken cancellationToken)
    {
        if (!productionOperationId.HasValue || productionOperationId.Value <= 0)
            return Task.CompletedTask;

        return SyncOperationAndJobCardAsync(
            context,
            new OperationSyncRequest(productionOperationId.Value, false, userId),
            cancellationToken);
    }

    public static async Task SyncJobCardsFromOperationAsync(
        IApplicationDbContext context,
        int productionOperationId,
        int operationStatusId,
        int userId,
        CancellationToken cancellationToken)
    {
        if (productionOperationId <= 0) return;

        var statuses = await LoadExecutionStatusesAsync(context, cancellationToken);
        var nowUtc = DateTime.UtcNow;
        int actorId = userId > 0 ? userId : 1;

        var op = await context.ProductionOperation
            .FirstOrDefaultAsync(o => o.Id == productionOperationId && !o.IsDelete, cancellationToken);
        if (op != null)
        {
            ApplyScheduleVariance(op);
            await SyncJobCardsInternalAsync(context, productionOperationId, operationStatusId, actorId, statuses, nowUtc, cancellationToken);
            await SyncProductionOrderInternalAsync(context, op.ProductionOrderItemId, actorId, statuses, nowUtc, cancellationToken);
        }
    }

    private sealed record OperationWindow(
        DateTime? MinStart,
        DateTime? MaxEnd,
        bool HasAnyLog,
        bool HasAnyEndedLog,
        bool HasFinalLog,
        bool HasQualityHold);

    private static async Task<OperationWindow> ComputeOperationActualWindowAsync(
        IApplicationDbContext context,
        int operationId,
        int processId,
        CancellationToken cancellationToken)
    {
        var starts = new List<DateTime>();
        var ends = new List<DateTime>();
        bool hasAnyLog = false;
        bool hasAnyEndedLog = false;
        bool hasFinalLog = false;
        bool hasQualityHold = false;

        var procLabel = processId > 0
            ? await context.ProcessMaster.AsNoTracking()
                .Where(p => p.Id == processId)
                .Select(p => ((p.ProcessCode ?? "") + " " + (p.ProcessName ?? "")).ToUpperInvariant())
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        bool isHeating = procLabel.Contains("HEAT");
        bool isExtrusion = procLabel.Contains("EXTRU") || procLabel.Contains("PRESS");
        bool isCooling = procLabel.Contains("COOL") || procLabel.Contains("QUENCH");
        bool isStretching = procLabel.Contains("STRETCH");
        bool isCutting = procLabel.Contains("CUT") || procLabel.Contains("OUTPUT") || procLabel.Contains("PACK") || procLabel.Contains("INSPECT");
        bool queryAll = !(isHeating || isExtrusion || isCooling || isStretching || isCutting);

        if (queryAll || isHeating)
        {
            var heatingTimes = await context.BilletHeatingCharge.AsNoTracking()
                .Where(h => h.ProductionOperationId == operationId && !h.IsDelete)
                .Select(h => new { h.StartTime, h.EndTime, h.IsFinalConfirmation })
                .ToListAsync(cancellationToken);
            foreach (var h in heatingTimes)
            {
                hasAnyLog = true;
                if (h.StartTime.HasValue) starts.Add(h.StartTime.Value);
                if (h.EndTime.HasValue) { ends.Add(h.EndTime.Value); hasAnyEndedLog = true; }
                if (h.IsFinalConfirmation) hasFinalLog = true;
            }
        }

        if (queryAll || isExtrusion)
        {
            var extrusionRuns = await context.ExtrusionRun.AsNoTracking()
                .Where(r => r.ProductionOperationId == operationId && !r.IsDelete)
                .Select(r => new { r.Id, r.IsFinalConfirmation })
                .ToListAsync(cancellationToken);
            if (extrusionRuns.Count > 0) hasAnyLog = true;
            if (extrusionRuns.Any(r => r.IsFinalConfirmation)) hasFinalLog = true;

            var extrusionTimes = await (from it in context.ExtrusionRunItem.AsNoTracking()
                                        join r in context.ExtrusionRun.AsNoTracking() on it.ExtrusionRunId equals r.Id
                                        where r.ProductionOperationId == operationId && !r.IsDelete && !it.IsDelete
                                        select new { it.StartTime, it.EndTime })
                .ToListAsync(cancellationToken);
            foreach (var e in extrusionTimes)
            {
                hasAnyLog = true;
                if (e.StartTime.HasValue) starts.Add(e.StartTime.Value);
                if (e.EndTime.HasValue) { ends.Add(e.EndTime.Value); hasAnyEndedLog = true; }
            }
        }

        if (queryAll || isCooling)
        {
            var coolingTimes = await context.CoolingLog.AsNoTracking()
                .Where(c => c.ProductionOperationId == operationId && !c.IsDelete)
                .Select(c => new { c.StartTime, c.EndTime, c.IsFinalConfirmation })
                .ToListAsync(cancellationToken);
            foreach (var c in coolingTimes)
            {
                hasAnyLog = true;
                if (c.StartTime.HasValue) starts.Add(c.StartTime.Value);
                if (c.EndTime.HasValue) { ends.Add(c.EndTime.Value); hasAnyEndedLog = true; }
                if (c.IsFinalConfirmation) hasFinalLog = true;
            }
        }

        if (queryAll || isStretching)
        {
            var stretchingTimes = await context.StretchingLog.AsNoTracking()
                .Where(s => s.ProductionOperationId == operationId && !s.IsDelete)
                .Select(s => new { s.StartTime, s.EndTime, s.IsFinalConfirmation })
                .ToListAsync(cancellationToken);
            foreach (var s in stretchingTimes)
            {
                hasAnyLog = true;
                if (s.StartTime.HasValue) starts.Add(s.StartTime.Value);
                if (s.EndTime.HasValue) { ends.Add(s.EndTime.Value); hasAnyEndedLog = true; }
                if (s.IsFinalConfirmation) hasFinalLog = true;
            }
        }

        if (queryAll || isCutting)
        {
            var cuttingTimes = await context.CuttingLog.AsNoTracking()
                .Where(c => c.ProductionOperationId == operationId && !c.IsDelete)
                .Select(c => new { c.StartTime, c.EndTime, c.IsFinalConfirmation })
                .ToListAsync(cancellationToken);
            foreach (var c in cuttingTimes)
            {
                hasAnyLog = true;
                if (c.StartTime.HasValue) starts.Add(c.StartTime.Value);
                if (c.EndTime.HasValue) { ends.Add(c.EndTime.Value); hasAnyEndedLog = true; }
                if (c.IsFinalConfirmation) hasFinalLog = true;
            }

            var outputTimes = await context.ProductionOutput.AsNoTracking()
                .Where(o => o.ProductionOperationId == operationId && !o.IsDelete)
                .Select(o => o.OutputDateTime)
                .ToListAsync(cancellationToken);
            foreach (var o in outputTimes)
            {
                hasAnyLog = true;
                hasAnyEndedLog = true;
                starts.Add(o);
                ends.Add(o);
            }

            var rejections = await context.ProductionRejection.AsNoTracking()
                .Where(r => r.ProductionOperationId == operationId && !r.IsDelete)
                .Select(r => new { r.RejectionDateTime, r.DispositionType })
                .ToListAsync(cancellationToken);
            hasQualityHold = rejections.Any(r => string.Equals(r.DispositionType, "QUALITY_HOLD", StringComparison.OrdinalIgnoreCase));
            foreach (var r in rejections)
            {
                hasAnyLog = true;
                starts.Add(r.RejectionDateTime);
                ends.Add(r.RejectionDateTime);
            }
        }

        return new OperationWindow(
            starts.Count > 0 ? starts.Min() : null,
            ends.Count > 0 ? ends.Max() : null,
            hasAnyLog,
            hasAnyEndedLog,
            hasFinalLog,
            hasQualityHold);
    }

    private static async Task<bool> HasIncompleteTasksForOperationAsync(
        IApplicationDbContext context,
        int operationId,
        CancellationToken cancellationToken)
    {
        bool openHeating = await context.BilletHeatingCharge.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), h => h.StatusId, s => s.Id, (h, s) => new { h, s.StatusCode })
            .AnyAsync(x => x.h.ProductionOperationId == operationId && !x.h.IsDelete && x.h.IsActive
                           && (x.StatusCode == "DRAFT" || x.StatusCode == "HEATING"), cancellationToken);
        if (openHeating) return true;

        bool openRuns = await context.ExtrusionRun.AsNoTracking()
            .Join(context.StatusMaster.AsNoTracking(), r => r.StatusId, s => s.Id, (r, s) => new { r, s.StatusCode })
            .AnyAsync(x => x.r.ProductionOperationId == operationId && !x.r.IsDelete && x.r.IsActive
                           && (x.StatusCode == "DRAFT" || x.StatusCode == "RUNNING"), cancellationToken);
        if (openRuns) return true;

        bool openCooling = await context.CoolingLog.AsNoTracking()
            .AnyAsync(c => c.ProductionOperationId == operationId && !c.IsDelete && c.IsActive && !c.EndTime.HasValue && !c.IsFinalConfirmation, cancellationToken);
        if (openCooling) return true;

        bool openStretching = await context.StretchingLog.AsNoTracking()
            .AnyAsync(s => s.ProductionOperationId == operationId && !s.IsDelete && s.IsActive && !s.EndTime.HasValue && !s.IsFinalConfirmation, cancellationToken);
        if (openStretching) return true;

        bool openCutting = await context.CuttingLog.AsNoTracking()
            .AnyAsync(c => c.ProductionOperationId == operationId && !c.IsDelete && c.IsActive && !c.EndTime.HasValue && !c.IsFinalConfirmation, cancellationToken);
        if (openCutting) return true;

        // Mode B check: if workers have explicit AllocatedQuantity quotas, ensure all assigned quota workers have started/finished
        var quotaWorkers = await context.JobCardWorker.AsNoTracking()
            .Where(w => w.ProductionOperationId == operationId && !w.IsDelete && w.IsActive && w.AllocatedQuantity > 0m)
            .Select(w => w.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (quotaWorkers.Count > 1)
        {
            var heatingUsers = await context.BilletHeatingCharge.AsNoTracking()
                .Where(h => h.ProductionOperationId == operationId && !h.IsDelete && h.IsActive)
                .Select(h => h.OperatorUserId).Distinct().ToListAsync(cancellationToken);
            var runUsers = await context.ExtrusionRun.AsNoTracking()
                .Where(r => r.ProductionOperationId == operationId && !r.IsDelete && r.IsActive && r.OperatorUserId.HasValue)
                .Select(r => r.OperatorUserId!.Value).Distinct().ToListAsync(cancellationToken);
            var coolUsers = await context.CoolingLog.AsNoTracking()
                .Where(c => c.ProductionOperationId == operationId && !c.IsDelete && c.IsActive)
                .Select(c => c.OperatorUserId).Distinct().ToListAsync(cancellationToken);
            var stretchUsers = await context.StretchingLog.AsNoTracking()
                .Where(s => s.ProductionOperationId == operationId && !s.IsDelete && s.IsActive)
                .Select(s => s.OperatorUserId).Distinct().ToListAsync(cancellationToken);
            var cutUsers = await context.CuttingLog.AsNoTracking()
                .Where(c => c.ProductionOperationId == operationId && !c.IsDelete && c.IsActive && c.OperatorUserId.HasValue)
                .Select(c => c.OperatorUserId!.Value).Distinct().ToListAsync(cancellationToken);

            var activeUsers = heatingUsers.Concat(runUsers).Concat(coolUsers).Concat(stretchUsers).Concat(cutUsers).ToHashSet();
            if (activeUsers.Count > 0 && quotaWorkers.Any(wu => !activeUsers.Contains(wu)))
                return true;
        }

        return false;
    }

    public static async Task<(Result ClaimResult, bool IsSupervisorOrAdmin)> ValidateWorkerClaimAsync(
        IApplicationDbContext context,
        int? claimedByUserId,
        int actingUserId,
        CancellationToken cancellationToken)
    {
        bool isSupervisorOrAdmin = actingUserId <= 1;
        if (actingUserId > 1)
        {
            isSupervisorOrAdmin = await (from ur in context.UsersInRole.AsNoTracking()
                                         join r in context.Role.AsNoTracking() on ur.RoleId equals r.Id
                                         where ur.UserId == actingUserId && !ur.IsDelete && ur.IsActive && !r.IsDelete && r.IsActive
                                               && (r.BranchId == null || r.Id == 1 || r.RoleName.Contains("Admin") || r.RoleName.Contains("Supervisor") || r.RoleName.Contains("Head"))
                                         select ur.Id)
                .AnyAsync(cancellationToken);
        }

        if (claimedByUserId.HasValue && claimedByUserId.Value > 0 && claimedByUserId.Value != actingUserId)
        {
            var claimerName = await context.Users.AsNoTracking()
                .Where(u => u.Id == claimedByUserId.Value)
                .Select(u => (u.FirstName + " " + (u.LastName ?? "")).Trim())
                .FirstOrDefaultAsync(cancellationToken);
            return (Result.Failure($"This task is currently claimed and in progress by {(string.IsNullOrWhiteSpace(claimerName) ? $"User #{claimedByUserId.Value}" : claimerName)}."), isSupervisorOrAdmin);
        }

        return (Result.Success(), isSupervisorOrAdmin);
    }

    private static void ApplyScheduleVariance(Domain.Entities.Core.ProductionOperation op)
    {
        if (op.ActualStart.HasValue && op.PlannedStart.HasValue)
        {
            op.StartVarianceMinutes = (int)Math.Round((op.ActualStart.Value - op.PlannedStart.Value).TotalMinutes);
            op.StartScheduleStatus = op.StartVarianceMinutes < 0
                ? "EARLY_START"
                : (op.StartVarianceMinutes > 0 ? "LATE_START" : "ON_TIME");
        }
        else
        {
            op.StartVarianceMinutes = null;
            op.StartScheduleStatus = null;
        }

        if (op.ActualEnd.HasValue && op.PlannedEnd.HasValue)
        {
            op.FinishVarianceMinutes = (int)Math.Round((op.ActualEnd.Value - op.PlannedEnd.Value).TotalMinutes);
            op.FinishScheduleStatus = op.FinishVarianceMinutes < 0
                ? "EARLY_FINISH"
                : (op.FinishVarianceMinutes > 0 ? "LATE_FINISH" : "ON_TIME");
        }
        else
        {
            op.FinishVarianceMinutes = null;
            op.FinishScheduleStatus = null;
        }

        if (op.FinishScheduleStatus != null)
        {
            op.VarianceMinutes = op.FinishVarianceMinutes;
            op.ScheduleStatus = (op.StartScheduleStatus, op.FinishScheduleStatus) switch
            {
                ("LATE_START", "EARLY_FINISH") => "LATE_START / EARLY_FINISH",
                ("EARLY_START", "LATE_FINISH") => "EARLY_START / LATE_FINISH",
                (_, "LATE_FINISH") => "COMPLETED_LATE",
                (_, "EARLY_FINISH") => "COMPLETED_EARLY",
                _ => "ON_TIME"
            };
        }
        else if (op.StartScheduleStatus != null)
        {
            op.VarianceMinutes = op.StartVarianceMinutes;
            op.ScheduleStatus = op.StartScheduleStatus;
        }
        else
        {
            op.VarianceMinutes = null;
            op.ScheduleStatus = null;
        }
    }

    private static async Task UpsertOperationOperatorAsync(
        IApplicationDbContext context,
        int branchId,
        int plantId,
        int operationId,
        int userId,
        string roleType,
        DateTime? startTime,
        DateTime? endTime,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var existing = await context.ProductionOperationOperator
            .FirstOrDefaultAsync(o => o.ProductionOperationId == operationId
                                      && o.UserId == userId
                                      && o.RoleType == roleType
                                      && !o.IsDelete, cancellationToken);

        if (existing == null)
        {
            context.ProductionOperationOperator.Add(new ProductionOperationOperator
            {
                BranchId = branchId,
                PlantId = plantId,
                ProductionOperationId = operationId,
                UserId = userId,
                RoleType = roleType,
                StartTime = startTime ?? nowUtc,
                EndTime = endTime,
                IsActive = true,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = nowUtc,
                UpdatedBy = userId,
                UpdatedOn = nowUtc
            });
        }
        else
        {
            if (startTime.HasValue)
                existing.StartTime = startTime.Value;
            else if (!existing.StartTime.HasValue)
                existing.StartTime = nowUtc;

            existing.EndTime = endTime;
            existing.IsActive = true;
            existing.UpdatedBy = userId;
            existing.UpdatedOn = nowUtc;
        }
    }

    private static Task<List<StatusInfo>> LoadExecutionStatusesAsync(
        IApplicationDbContext context,
        CancellationToken cancellationToken) =>
        context.StatusMaster.AsNoTracking()
            .Where(s => !s.IsDelete && s.IsActive &&
                        (s.StatusGroup == "PRODUCTION_OPERATION" ||
                         s.StatusGroup == "JOB_CARD" ||
                         s.StatusGroup == "PRODUCTION_ORDER"))
            .Select(s => new StatusInfo(s.Id, s.StatusGroup, s.StatusCode))
            .ToListAsync(cancellationToken);

    private static async Task SyncJobCardsInternalAsync(
        IApplicationDbContext context,
        int productionOperationId,
        int operationStatusId,
        int actorUserId,
        List<StatusInfo> statuses,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var opCode = statuses.FirstOrDefault(s => s.Id == operationStatusId)?.StatusCode;
        var targetJcStatusCode = opCode switch
        {
            "COMPLETED" => "COMPLETED",
            "PARTIALLY_COMPLETED" => "PARTIALLY_COMPLETED",
            "IN_PROGRESS" or "HOLD" => "IN_PROGRESS",
            "CANCELLED" => "CANCELLED",
            "NOT_STARTED" => "ASSIGNED",
            _ => null
        };

        var targetJcStatusId = targetJcStatusCode != null
            ? (statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == targetJcStatusCode)?.Id
               ?? statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "IN_PROGRESS")?.Id)
            : null;

        var jcDraftId = statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "DRAFT")?.Id;
        var jcAssignedId = statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "ASSIGNED")?.Id ?? jcDraftId;
        var jcInProgressId = statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "IN_PROGRESS")?.Id;
        var jcPartialId = statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "PARTIALLY_COMPLETED")?.Id ?? jcInProgressId;
        var jcCompletedId = statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "COMPLETED")?.Id;
        var jcCancelledId = statuses.FirstOrDefault(s => s.StatusGroup == "JOB_CARD" && s.StatusCode == "CANCELLED")?.Id;

        var matchingJco = await context.JobCardOperation
            .Where(j => j.ProductionOperationId == productionOperationId && !j.IsDelete && j.IsActive)
            .ToListAsync(cancellationToken);

        if (targetJcStatusId.HasValue && matchingJco.Count > 0)
        {
            foreach (var jco in matchingJco)
            {
                if (jco.StatusId == jcCancelledId) continue;
                if (jco.StatusId != targetJcStatusId.Value)
                {
                    jco.StatusId = targetJcStatusId.Value;
                    jco.UpdatedBy = actorUserId;
                    jco.UpdatedOn = nowUtc;
                }
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        var affectedJobCardIds = matchingJco.Select(j => j.JobCardId).Distinct().ToList();
        if (affectedJobCardIds.Count == 0 || !jcCompletedId.HasValue || !jcInProgressId.HasValue)
            return;

        var jobCards = await context.JobCard
            .Where(jc => affectedJobCardIds.Contains(jc.Id) && !jc.IsDelete)
            .ToListAsync(cancellationToken);

        var allOpsForCards = (await context.JobCardOperation.AsNoTracking()
            .Where(j => affectedJobCardIds.Contains(j.JobCardId) && !j.IsDelete && j.IsActive)
            .Select(j => new { j.JobCardId, j.StatusId })
            .ToListAsync(cancellationToken))
            .ToLookup(j => j.JobCardId);

        bool anyJcUpdated = false;
        foreach (var jc in jobCards)
        {
            if (jc.StatusId == jcCancelledId) continue;

            if (!jc.AssignedUserId.HasValue || jc.AssignedUserId.Value <= 0)
            {
                jc.AssignedUserId = actorUserId;
                anyJcUpdated = true;
            }

            var ops = allOpsForCards[jc.Id].ToList();
            if (ops.Count == 0) continue;

            bool allDone = ops.All(o => o.StatusId == jcCompletedId.Value || o.StatusId == jcCancelledId);
            bool anyPartial = jcPartialId.HasValue && ops.Any(o => o.StatusId == jcPartialId.Value);
            bool anyActive = ops.Any(o => o.StatusId == jcInProgressId.Value || o.StatusId == jcPartialId || o.StatusId == jcCompletedId.Value);

            if (allDone && jc.StatusId != jcCompletedId.Value)
            {
                jc.StatusId = jcCompletedId.Value;
                anyJcUpdated = true;
            }
            else if (!allDone && anyPartial && jcPartialId.HasValue && jc.StatusId != jcPartialId.Value)
            {
                jc.StatusId = jcPartialId.Value;
                anyJcUpdated = true;
            }
            else if (!allDone && anyActive && jc.StatusId != jcInProgressId.Value)
            {
                jc.StatusId = jcInProgressId.Value;
                anyJcUpdated = true;
            }
            else if (!allDone && !anyActive && jcAssignedId.HasValue && jc.StatusId != jcAssignedId.Value)
            {
                jc.StatusId = jcAssignedId.Value;
                anyJcUpdated = true;
            }

            if (anyJcUpdated)
            {
                jc.UpdatedBy = actorUserId;
                jc.UpdatedOn = nowUtc;
            }
        }

        if (anyJcUpdated)
            await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SyncProductionOrderInternalAsync(
        IApplicationDbContext context,
        int productionOrderItemId,
        int actorUserId,
        List<StatusInfo> statuses,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var orderId = await context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.Id == productionOrderItemId && !i.IsDelete)
            .Select(i => (int?)i.ProductionOrderId)
            .FirstOrDefaultAsync(cancellationToken);
        if (!orderId.HasValue) return;

        var order = await context.ProductionOrder
            .FirstOrDefaultAsync(p => p.Id == orderId.Value && !p.IsDelete, cancellationToken);
        if (order == null) return;

        var poStatusCode = statuses.FirstOrDefault(s => s.Id == order.StatusId)?.StatusCode;
        if (poStatusCode is "CANCELLED" or "CLOSED") return;

        var orderItemIds = await context.ProductionOrderItem.AsNoTracking()
            .Where(i => i.ProductionOrderId == order.Id && !i.IsDelete)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);

        var ops = await context.ProductionOperation.AsNoTracking()
            .Where(o => orderItemIds.Contains(o.ProductionOrderItemId) && !o.IsDelete && o.IsActive)
            .Select(o => o.StatusId)
            .ToListAsync(cancellationToken);
        if (ops.Count == 0) return;

        var opInProgressId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "IN_PROGRESS")?.Id;
        var opPartialId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "PARTIALLY_COMPLETED")?.Id;
        var opCompletedId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "COMPLETED")?.Id;
        var opCancelledId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_OPERATION" && s.StatusCode == "CANCELLED")?.Id;

        var poReleasedId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "RELEASED")?.Id;
        var poInProgressId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "IN_PROGRESS")?.Id;
        var poCompletedId = statuses.FirstOrDefault(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "COMPLETED")?.Id;

        bool allCompleted = opCompletedId.HasValue &&
                            ops.Any(id => id == opCompletedId.Value) &&
                            ops.All(id => id == opCompletedId.Value || id == opCancelledId);
        bool anyStarted = ops.Any(id => id == opInProgressId || id == opPartialId || id == opCompletedId);

        if (allCompleted)
        {
            if (poCompletedId.HasValue && order.StatusId != poCompletedId.Value)
            {
                order.StatusId = poCompletedId.Value;
                order.UpdatedBy = actorUserId;
                order.UpdatedOn = nowUtc;
                await context.SaveChangesAsync(cancellationToken);
            }
        }
        else if (anyStarted)
        {
            if (poInProgressId.HasValue && order.StatusId != poInProgressId.Value)
            {
                order.StatusId = poInProgressId.Value;
                order.UpdatedBy = actorUserId;
                order.UpdatedOn = nowUtc;
                await context.SaveChangesAsync(cancellationToken);
            }
        }
        else if (poReleasedId.HasValue && poStatusCode is "IN_PROGRESS" or "COMPLETED")
        {
            order.StatusId = poReleasedId.Value;
            order.UpdatedBy = actorUserId;
            order.UpdatedOn = nowUtc;
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
