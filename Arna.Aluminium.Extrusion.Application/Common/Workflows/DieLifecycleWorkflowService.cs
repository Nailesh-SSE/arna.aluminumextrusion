using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

public sealed class DieLifecycleWorkflowService : IDieLifecycleWorkflowService
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService _statusLookup;
    private readonly IDateTimeProvider _dateTime;

    public DieLifecycleWorkflowService(
        IApplicationDbContext context,
        IStatusLookupService statusLookup,
        IDateTimeProvider dateTime)
    {
        _context = context;
        _statusLookup = statusLookup;
        _dateTime = dateTime;
    }

    public async Task<Result> HandleBluePrintReadyForPreparationAsync(
        DieBluePrints bluePrint,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var now = _dateTime.UtcNow;
        var actor = userId > 0 ? userId : 1;
        var completedBpStatusId = await _statusLookup.GetRequiredStatusIdAsync(
            bluePrint.BranchId, StatusConstants.Groups.DieDevelopment, StatusConstants.Codes.Completed, cancellationToken);
        bluePrint.StatusId = completedBpStatusId;
        bluePrint.UpdatedBy = actor;
        bluePrint.UpdatedOn = now;

        // If an existing DiePreparation exists for this DieId (e.g. sent back from Correction), transition Completed -> Correction (no duplicate row)
        var existingPrep = bluePrint.DieId.HasValue
            ? await _context.DiePreparation
                .Where(p => p.DieId == bluePrint.DieId.Value && !p.IsDelete)
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        if (existingPrep != null)
        {
            var existingCode = await _statusLookup.GetStatusCodeAsync(existingPrep.StatusId, cancellationToken);
            if (string.Equals(existingCode, StatusConstants.Codes.Completed, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(existingCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase))
            {
                var correctionPrepStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                    bluePrint.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Correction, cancellationToken);
                existingPrep.StatusId = correctionPrepStatusId;
                existingPrep.HasReadyForTrial = false;
                existingPrep.EndDate = null;
                existingPrep.UpdatedBy = actor;
                existingPrep.UpdatedOn = now;
            }
        }
        else if (bluePrint.DieId.HasValue && bluePrint.DieId.Value > 0)
        {
            var pendingPrepStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                bluePrint.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Pending, cancellationToken);

            var prepCount = await _context.DiePreparation.CountAsync(cancellationToken);
            var prep = new DiePreparation
            {
                BranchId = bluePrint.BranchId,
                PlantId = bluePrint.PlantId,
                PreparationNo = $"DP-{now:yyyyMM}-{(prepCount + 1):D4}",
                DieId = bluePrint.DieId.Value,
                PreparedByUserId = actor,
                StatusId = pendingPrepStatusId,
                PreparationType = "NEW_DIE",
                StartDate = now,
                HasReadyForTrial = false,
                IsBrokenDuringWashing = false,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actor,
                CreatedOn = now,
                UpdatedBy = actor,
                UpdatedOn = now
            };
            _context.DiePreparation.Add(prep);
        }

        return Result.Success();
    }

    public async Task<Result> HandlePreparationReadyForTrialAsync(
        DiePreparation preparation,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var now = _dateTime.UtcNow;
        var actor = userId > 0 ? userId : 1;
        var completedPrepStatusId = await _statusLookup.GetRequiredStatusIdAsync(
            preparation.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Completed, cancellationToken);

        preparation.StatusId = completedPrepStatusId;
        preparation.HasReadyForTrial = true;
        preparation.EndDate ??= now;
        preparation.UpdatedBy = actor;
        preparation.UpdatedOn = now;

        // If an existing DieTrial exists (coming back from Correction or Broken), transition it to RETRIAL with all flags reset
        var existingTrial = await _context.DieTrial
            .Where(t => !t.IsDelete && (t.DiePreparationId == preparation.Id || (preparation.DieId > 0 && t.DieId == preparation.DieId)))
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingTrial != null)
        {
            var retrialStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                preparation.BranchId, StatusConstants.Groups.DieTrial, StatusConstants.Codes.Retrial, cancellationToken);

            existingTrial.ResultStatusId = retrialStatusId;
            existingTrial.CorrectionRequired = false;
            existingTrial.HasPass = false;
            existingTrial.IsDieBroken = false;
            existingTrial.HasBrock = false;
            existingTrial.DirectPreparationRequired = false;
            existingTrial.RemakeRequired = false;
            existingTrial.UpdatedBy = actor;
            existingTrial.UpdatedOn = now;
        }
        else
        {
            var pendingTrialStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                preparation.BranchId, StatusConstants.Groups.DieTrial, StatusConstants.Codes.Pending, cancellationToken);

            var trialCount = await _context.DieTrial.CountAsync(cancellationToken);
            var trial = new DieTrial
            {
                BranchId = preparation.BranchId,
                PlantId = preparation.PlantId,
                TrialNo = $"DT-{now:yyyyMM}-{(trialCount + 1):D4}",
                DieId = preparation.DieId,
                DiePreparationId = preparation.Id,
                PerformedByUserId = actor,
                ResultStatusId = pendingTrialStatusId,
                TrialDate = now,
                IsActive = true,
                IsDelete = false,
                CreatedBy = actor,
                CreatedOn = now,
                UpdatedBy = actor,
                UpdatedOn = now
            };
            _context.DieTrial.Add(trial);
        }

        return Result.Success();
    }

    public async Task<Result> HandleTrialOutcomeAsync(
        DieTrial trial,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var now = _dateTime.UtcNow;
        var actor = userId > 0 ? userId : 1;

        var bp = trial.DieId.HasValue
            ? await _context.DieBluePrints
                .Where(b => b.DieId == trial.DieId.Value && !b.IsDelete)
                .OrderByDescending(b => b.Id)
                .FirstOrDefaultAsync(cancellationToken)
            : null;
        var prep = trial.DiePreparationId > 0
            ? await _context.DiePreparation.FirstOrDefaultAsync(p => p.Id == trial.DiePreparationId && !p.IsDelete, cancellationToken)
            : null;

        if (trial.HasPass)
        {
            trial.ResultStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                trial.BranchId, StatusConstants.Groups.DieTrial, StatusConstants.Codes.Approved, cancellationToken);

            if (bp != null)
            {
                bp.StatusId = await _statusLookup.GetRequiredStatusIdAsync(
                    trial.BranchId, StatusConstants.Groups.DieDevelopment, StatusConstants.Codes.Approved, cancellationToken);
                bp.UpdatedBy = actor;
                bp.UpdatedOn = now;
            }

            if (prep != null)
            {
                prep.StatusId = await _statusLookup.GetRequiredStatusIdAsync(
                    trial.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Approved, cancellationToken);
                prep.UpdatedBy = actor;
                prep.UpdatedOn = now;
            }

            var activeDieStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                trial.BranchId, StatusConstants.Groups.Die, StatusConstants.Codes.Active, cancellationToken);

            var die = trial.DieId.HasValue && trial.DieId.Value > 0
                ? await _context.DieMaster.FirstOrDefaultAsync(d => d.Id == trial.DieId.Value && !d.IsDelete, cancellationToken)
                : null;
            if (die != null)
            {
                die.StatusId = activeDieStatusId;
                die.IsActive = true;
                die.UpdatedBy = actor;
                die.UpdatedOn = now;
            }

            return Result.Success();
        }

        if (trial.IsDieBroken || trial.HasBrock)
        {
            trial.ResultStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                trial.BranchId, StatusConstants.Groups.DieTrial, StatusConstants.Codes.Broken, cancellationToken);

            if (prep != null)
            {
                prep.StatusId = await _statusLookup.GetRequiredStatusIdAsync(
                    trial.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Broken, cancellationToken);
                prep.HasReadyForTrial = false;
                prep.EndDate = null;
                prep.UpdatedBy = actor;
                prep.UpdatedOn = now;
            }

            ResetAllTrialFlags(trial);
            trial.UpdatedBy = actor;
            trial.UpdatedOn = now;
            return Result.Success();
        }

        if (trial.CorrectionRequired)
        {
            trial.ResultStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                trial.BranchId, StatusConstants.Groups.DieTrial, StatusConstants.Codes.Correction, cancellationToken);

            if (bp != null)
            {
                bp.StatusId = await _statusLookup.GetRequiredStatusIdAsync(
                    trial.BranchId, StatusConstants.Groups.DieDevelopment, StatusConstants.Codes.Correction, cancellationToken);
                bp.HasReadyForPreparation = false;
                bp.UpdatedBy = actor;
                bp.UpdatedOn = now;
            }

            ResetAllTrialFlags(trial);
            trial.UpdatedBy = actor;
            trial.UpdatedOn = now;
            return Result.Success();
        }

        return Result.Success();
    }

    public async Task<Result> HandleWashingTransitionAsync(
        DiePreparation preparation,
        bool isBrokenDuringWashing,
        bool markCompleted,
        string? breakdownReason,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var now = _dateTime.UtcNow;
        var actor = userId > 0 ? userId : 1;

        var die = preparation.DieId > 0
            ? await _context.DieMaster.FirstOrDefaultAsync(d => d.Id == preparation.DieId && !d.IsDelete, cancellationToken)
            : null;

        if (isBrokenDuringWashing)
        {
            var brokenPrepStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                preparation.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Broken, cancellationToken);
            var brokenDieStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                preparation.BranchId, StatusConstants.Groups.Die, StatusConstants.Codes.Broken, cancellationToken);

            preparation.StatusId = brokenPrepStatusId;
            preparation.HasReadyForTrial = false;
            preparation.IsBrokenDuringWashing = true;
            preparation.EndDate = null;
            preparation.UpdatedBy = actor;
            preparation.UpdatedOn = now;

            if (die != null)
            {
                die.StatusId = brokenDieStatusId;
                die.IsActive = false;
                if (!string.IsNullOrWhiteSpace(breakdownReason))
                {
                    die.BreakdownReason = breakdownReason.Trim();
                }
                die.UpdatedBy = actor;
                die.UpdatedOn = now;
            }

            return Result.Success("Die marked as broken during washing.");
        }

        if (markCompleted)
        {
            var completedPrepStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                preparation.BranchId, StatusConstants.Groups.DiePreparation, StatusConstants.Codes.Completed, cancellationToken);
            var activeDieStatusId = await _statusLookup.GetRequiredStatusIdAsync(
                preparation.BranchId, StatusConstants.Groups.Die, StatusConstants.Codes.Active, cancellationToken);

            preparation.StatusId = completedPrepStatusId;
            preparation.EndDate ??= now;
            preparation.HasReadyForTrial = false;
            preparation.UpdatedBy = actor;
            preparation.UpdatedOn = now;

            if (die != null)
            {
                die.StatusId = activeDieStatusId;
                die.IsActive = true;
                die.UpdatedBy = actor;
                die.UpdatedOn = now;
            }

            return Result.Success("Die washing completed and die returned to active service.");
        }

        return Result.Success();
    }

    private static void ResetAllTrialFlags(DieTrial trial)
    {
        trial.CorrectionRequired = false;
        trial.HasPass = false;
        trial.IsDieBroken = false;
        trial.HasBrock = false;
        trial.DirectPreparationRequired = false;
        trial.RemakeRequired = false;
    }
}
