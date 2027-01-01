using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;

public class UpdateDiePreparationCommand : IRequest<Result>
{
    public UpdateDiePreparationDto Dto { get; set; } = new();

    public UpdateDiePreparationCommand() { }
    public UpdateDiePreparationCommand(UpdateDiePreparationDto dto) => Dto = dto;
}

public class UpdateDiePreparationCommandHandler : IRequestHandler<UpdateDiePreparationCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public UpdateDiePreparationCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateDiePreparationCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await _context.DiePreparation
                .FirstOrDefaultAsync(d => d.Id == request.Dto.Id && !d.IsDelete, ct);
            if (entity == null)
                return Result.Failure("Die Preparation record not found.");

            if (_guardService != null)
            {
                var cap = await _guardService.GetDiePreparationCapabilityAsync(entity.Id, ct);
                if (!cap.CanEdit)
                    return Result.Failure(cap.ActionLockReason ?? "This Die Preparation record is locked and cannot be edited.");
                if (entity.IsActive && !request.Dto.IsActive && !cap.CanToggleActive)
                    return Result.Failure(cap.ActionLockReason ?? "Cannot deactivate Die Preparation in its current status.");
            }

            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected plant does not belong to the selected branch.");

            var die = await _context.DieMaster
                .FirstOrDefaultAsync(d => d.Id == request.Dto.DieId && !d.IsDelete, ct);
            if (die == null || die.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected die does not belong to the selected branch.");

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.Dto.PreparedByUserId && !u.IsDelete, ct);
            if (user == null)
                return Result.Failure("Assigned engineer/technician does not exist.");

            var status = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, ct);
            if (status == null)
                return Result.Failure("Selected status does not exist.");

            if (request.Dto.EndDate.HasValue && request.Dto.EndDate.Value < request.Dto.StartDate)
                return Result.Failure("End date cannot be prior to the start date.");

            var exists = await _context.DiePreparation
                .AnyAsync(d => d.Id != request.Dto.Id &&
                               d.BranchId == request.Dto.BranchId &&
                               d.PreparationNo.ToLower() == request.Dto.PreparationNo.Trim().ToLower() &&
                               !d.IsDelete, ct);
            if (exists)
                return Result.Failure($"Preparation No '{request.Dto.PreparationNo}' already exists in this branch.");

            var existingStatusCode = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == entity.StatusId && !s.IsDelete)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(ct);

            bool isExistingWashing = string.Equals(existingStatusCode, StatusConstants.Codes.Washing, StringComparison.OrdinalIgnoreCase);

            if (!request.Dto.IsActive && request.Dto.HasReadyForTrial)
                return Result.Failure("Activate preparation before releasing a trial.");
            if (isExistingWashing && request.Dto.HasReadyForTrial)
            {
                return Result.Failure("Cannot mark 'Ready for Trial' while Die Preparation is in WASHING status.");
            }

            bool wasBrokenDuringWashing = isExistingWashing && request.Dto.IsBrokenDuringWashing;
            bool isBroken = wasBrokenDuringWashing ||
                            (!request.Dto.HasReadyForTrial &&
                             (string.Equals(status.StatusCode, StatusConstants.Codes.Broken, StringComparison.OrdinalIgnoreCase) ||
                              status.StatusName.IndexOf("Broken", StringComparison.OrdinalIgnoreCase) >= 0));

            string prepTypeUpper = request.Dto.PreparationType.Trim().ToUpper();
            if (!request.Dto.IsActive &&
                (string.Equals(existingStatusCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existingStatusCode, StatusConstants.Codes.UnderCorrection, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existingStatusCode, StatusConstants.Codes.Washing, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existingStatusCode, StatusConstants.Codes.Broken, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.UnderCorrection, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.Washing, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.Broken, StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Failure("Cannot mark Die Preparation as Inactive while the die is in Correction, Washing, or Broken state.");
            }

            bool isBrokenTransition = wasBrokenDuringWashing || (!request.Dto.HasReadyForTrial && isBroken);
            // wasBrokenDuringWashing already computed above using existingStatusCode == WASHING && request.Dto.IsBrokenDuringWashing

            if (isBrokenTransition)
            {
                if (string.IsNullOrWhiteSpace(request.Dto.BreakdownReason))
                {
                    return Result.Failure("Breakdown reason note is compulsory when die preparation status is set to BROKEN.");
                }

                die.IsActive = false;
                die.BreakdownReason = request.Dto.BreakdownReason.Trim();
                die.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                die.UpdatedOn = DateTime.UtcNow;

                if (!wasBrokenDuringWashing && request.Dto.SendToRepair)
                {
                    var repairingStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == StatusConstants.Groups.Die && s.StatusCode == StatusConstants.Codes.Repairing && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct)
                        ?? await _context.StatusMaster.AsNoTracking()
                            .FirstOrDefaultAsync(s => s.StatusGroup == StatusConstants.Groups.Die && s.StatusCode == StatusConstants.Codes.Correction && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                    if (repairingStatus != null)
                    {
                        die.StatusId = repairingStatus.Id;
                    }
                }
                else
                {
                    var brokenDieStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == StatusConstants.Groups.Die && s.StatusCode == StatusConstants.Codes.Broken && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                    if (brokenDieStatus != null)
                    {
                        die.StatusId = brokenDieStatus.Id;
                    }
                }
                var brokenPrepStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.Broken && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                if (brokenPrepStatus != null)
                {
                    entity.StatusId = brokenPrepStatus.Id;
                    status = brokenPrepStatus;
                }
            }
            else if (prepTypeUpper == "CLEANING")
            {
                if (!string.Equals(status.StatusCode, "COMPLETED", StringComparison.OrdinalIgnoreCase))
                {
                    var washingStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "WASHING" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                    if (washingStatus != null)
                    {
                        die.StatusId = washingStatus.Id;
                    }
                    die.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                    die.UpdatedOn = DateTime.UtcNow;
                }
            }
            else if (prepTypeUpper == "REPAIR" || prepTypeUpper == "MODIFICATION")
            {
                var repairingStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "REPAIRING" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                if (repairingStatus == null)
                {
                    repairingStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "CORRECTION" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                }
                if (repairingStatus != null)
                {
                    die.StatusId = repairingStatus.Id;
                }
                die.IsActive = false;
                die.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                die.UpdatedOn = DateTime.UtcNow;
            }

            entity.BranchId = request.Dto.BranchId;
            entity.PlantId = request.Dto.PlantId;
            entity.DieId = request.Dto.DieId;
            entity.PreparationNo = request.Dto.PreparationNo.Trim();
            entity.PreparedByUserId = request.Dto.PreparedByUserId;
            entity.WorkDescription = request.Dto.WorkDescription.Trim();
            entity.StartDate = request.Dto.StartDate;
            entity.EndDate = request.Dto.EndDate;
            entity.PreparationType = request.Dto.PreparationType.Trim().ToUpper();
            entity.ProofReference = request.Dto.ProofReference;
            entity.BreakdownReason = request.Dto.BreakdownReason?.Trim();
            entity.DieType = !string.IsNullOrWhiteSpace(request.Dto.DieType) ? request.Dto.DieType.Trim().ToUpper() : entity.DieType;
            entity.CavityCount = request.Dto.CavityCount > 0 ? request.Dto.CavityCount : (entity.CavityCount > 0 ? entity.CavityCount : 1);
            entity.HasReadyForTrial = isBroken ? false : request.Dto.HasReadyForTrial;
            entity.IsBrokenDuringWashing = isBroken ? request.Dto.IsBrokenDuringWashing : (request.Dto.HasReadyForTrial ? false : request.Dto.IsBrokenDuringWashing);
            entity.IsActive = request.Dto.IsActive;
            entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            entity.UpdatedOn = DateTime.UtcNow;

            // Auto-promote status to COMPLETED (fallback TRIAL_READY) when HasReadyForTrial is set; never overwrite BROKEN status back to WASHING
            if (request.Dto.HasReadyForTrial && !isBroken)
            {
                var completedReadyStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.Completed
                             && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(ct)
                    ?? await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.TrialReady
                                 && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                        .OrderByDescending(s => s.BranchId == entity.BranchId)
                        .FirstOrDefaultAsync(ct);
                if (completedReadyStatus != null)
                {
                    entity.StatusId = completedReadyStatus.Id;
                    status = completedReadyStatus;
                }
                else
                {
                    entity.StatusId = request.Dto.StatusId;
                }
            }
            else if (!isBroken)
            {
                entity.StatusId = request.Dto.StatusId;
            }

            // Sync user-entered DieType and CavityCount to DieMaster
            if (!string.IsNullOrWhiteSpace(entity.DieType))
            {
                die.DieType = entity.DieType;
            }
            if (entity.CavityCount > 0)
            {
                die.CavityCount = entity.CavityCount;
            }
            die.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            die.UpdatedOn = DateTime.UtcNow;

            // Auto-create toolroom repair preparation ONLY for non-washing breakages when SendToRepair is requested
            if (isBroken && !wasBrokenDuringWashing && request.Dto.SendToRepair)
            {
                var existingChildRepair = await _context.DiePreparation.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.DieId == entity.DieId && p.ProofReference == entity.PreparationNo && !p.IsDelete, ct);

                if (existingChildRepair == null)
                {
                    var pendingPrepStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" && s.StatusCode == "PENDING" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);

                    string repairPrepNo;
                    if (_docNoGenerator != null)
                    {
                        repairPrepNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, ct);
                    }
                    else
                    {
                        var prepCount = await _context.DiePreparation.CountAsync(p => p.BranchId == entity.BranchId, ct);
                        repairPrepNo = $"PREP-{DateTime.UtcNow:yyyyMM}-{prepCount + 1:D4}";
                    }

                    var repairPrep = new Domain.Entities.Core.DiePreparation
                    {
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        DieId = entity.DieId,
                        PreparationNo = repairPrepNo,
                        PreparedByUserId = entity.PreparedByUserId,
                        WorkDescription = $"Toolroom repair & re-manufacture after breakage: {request.Dto.BreakdownReason?.Trim()}",
                        StartDate = DateTime.UtcNow,
                        PreparationType = "REPAIR",
                        ProofReference = entity.PreparationNo,
                        BreakdownReason = request.Dto.BreakdownReason?.Trim(),
                        DieType = entity.DieType,
                        CavityCount = entity.CavityCount,
                        StatusId = pendingPrepStatus?.Id ?? 1,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        UpdatedOn = DateTime.UtcNow
                    };

                    _context.DiePreparation.Add(repairPrep);
                    await _context.SaveChangesAsync(ct);
                }
            }

            // Routine Die Cleaning: If washing/cleaning completes without damage, reactivate DieMaster directly without press trial
            bool isCompleted = string.Equals(status.StatusCode, "COMPLETED", StringComparison.OrdinalIgnoreCase);
            if (isCompleted && string.Equals(entity.PreparationType, "CLEANING", StringComparison.OrdinalIgnoreCase) && !isBroken)
            {
                var activeStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "ACTIVE" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                if (activeStatus != null)
                {
                    die.StatusId = activeStatus.Id;
                }
                die.IsActive = true;
                die.BreakdownReason = null;
                die.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                die.UpdatedOn = DateTime.UtcNow;
            }

            // Automated Workflow: When Die Preparation reaches TRIAL_READY (driven by HasReadyForTrial flag or status), auto-queue into DieTrial
            bool isTrialReady = !isBroken && !isExistingWashing &&
                                (entity.HasReadyForTrial ||
                                 string.Equals(status.StatusCode, "TRIAL_READY", StringComparison.OrdinalIgnoreCase) ||
                                 (isCompleted && !string.Equals(entity.PreparationType, "CLEANING", StringComparison.OrdinalIgnoreCase)) ||
                                 string.Equals(status.StatusName, "Trial Ready", StringComparison.OrdinalIgnoreCase));

            if (isTrialReady && entity.IsActive)
            {
                var preTrialCfg = await _context.Configuration.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.BranchId == entity.BranchId && c.Configkey == "ENABLE_PRE_TRIAL_DIE_QA" && !c.IsDelete && c.IsActive, ct);
                if (preTrialCfg != null && string.Equals(preTrialCfg.ConfigValue, "true", StringComparison.OrdinalIgnoreCase) && !die.IsQaVerified)
                {
                    return Result.Failure($"Die '{die.DieCode}' requires Stage-1 Pre-Trial QA clearance before moving to Trial Ready.");
                }

                // Update DieMaster status to TRIAL when preparation is ready for trial
                var trialStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "TRIAL" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                if (trialStatus != null)
                {
                    die.IsActive = false;
                    die.StatusId = trialStatus.Id;
                    die.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                    die.UpdatedOn = DateTime.UtcNow;
                }

                var retrialStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DieTrial &&
                                s.StatusCode == StatusConstants.Codes.Retrial && s.IsActive &&
                                !s.IsDelete &&
                                (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(ct);

                var pendingTrialStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DieTrial &&
                                s.StatusCode == StatusConstants.Codes.Pending &&
                                !s.IsDelete &&
                                (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(ct);

                // Transition existing trial (e.g. from Correction or Broken) to RETRIAL with ALL trial flags reset to false
                var existingTrialToRetest = await _context.DieTrial
                    .Where(dt => !dt.IsDelete && (dt.DiePreparationId == entity.Id || (entity.DieId > 0 && dt.DieId == entity.DieId)))
                    .OrderByDescending(dt => dt.Id)
                    .FirstOrDefaultAsync(ct);

                // Re-saving an already released preparation must not consume the first trial
                // or erase notes on a queued retrial. Restart holds its trial inactive until release.
                if (existingTrialToRetest is { IsActive: true, RecoveryToken: null } &&
                    existingTrialToRetest.DiePreparationId == entity.Id &&
                    (existingTrialToRetest.ResultStatusId == pendingTrialStatus?.Id ||
                     existingTrialToRetest.ResultStatusId == retrialStatus?.Id) &&
                    existingStatusCode is "COMPLETED" or "TRIAL_READY")
                {
                    await _context.SaveChangesAsync(ct);
                    return Result.Success();
                }
                if (existingTrialToRetest != null && existingTrialToRetest.HasPass && !existingTrialToRetest.IsDieBroken && !existingTrialToRetest.HasBrock)
                {
                    if (existingTrialToRetest.DiePreparationId == entity.Id)
                        return Result.Failure("This preparation already passed trial. Use Revert or Restart on the trial.");
                    existingTrialToRetest = null;
                }
                if (existingTrialToRetest != null)
                {
                    if (retrialStatus == null)
                        return Result.Failure("Configure an active DIE_TRIAL / RETRIAL status before releasing the repaired die.");
                    existingTrialToRetest.ResultStatusId = retrialStatus.Id;
                    existingTrialToRetest.IsActive = true;
                    existingTrialToRetest.RecoveryData = null;
                    existingTrialToRetest.RecoveryToken = null;
                    existingTrialToRetest.DiePreparationId = entity.Id;
                    existingTrialToRetest.CorrectionRequired = false;
                    existingTrialToRetest.IsDieBroken = false;
                    existingTrialToRetest.HasBrock = false;
                    existingTrialToRetest.HasPass = false;
                    existingTrialToRetest.DirectPreparationRequired = false;
                    existingTrialToRetest.RemakeRequired = false;
                    existingTrialToRetest.Remarks = $"Re-queued for retrial following toolroom preparation {entity.PreparationNo}.";
                    existingTrialToRetest.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                    existingTrialToRetest.UpdatedOn = DateTime.UtcNow;
                }
                else
                {
                    if (pendingTrialStatus == null)
                        return Result.Failure($"Status '{StatusConstants.Groups.DieTrial}/{StatusConstants.Codes.Pending}' is missing in StatusMaster.");
                    int? resolvedTfrId = null;
                    if (string.Equals(entity.PreparationType, "NEW_MANUFACTURE", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!string.IsNullOrWhiteSpace(entity.ProofReference))
                        {
                            var bpByRef = await _context.DieBluePrints.AsNoTracking()
                                .Where(b => b.DevelopmentNo == entity.ProofReference && !b.IsDelete)
                                .FirstOrDefaultAsync(ct);
                            if (bpByRef != null && bpByRef.TechnicalFeasibilityReviewId > 0)
                            {
                                resolvedTfrId = bpByRef.TechnicalFeasibilityReviewId;
                            }
                        }

                        if (!resolvedTfrId.HasValue)
                        {
                            var bp = await _context.DieBluePrints.AsNoTracking()
                                .Where(b => b.DieId == entity.DieId && !b.IsDelete)
                                .OrderByDescending(b => b.Id)
                                .FirstOrDefaultAsync(ct);
                            if (bp != null && bp.TechnicalFeasibilityReviewId > 0)
                            {
                                resolvedTfrId = bp.TechnicalFeasibilityReviewId;
                            }
                            else
                            {
                                var tfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                                    .Where(t => t.RequiredDieId == entity.DieId && !t.IsDelete)
                                    .OrderByDescending(t => t.Id)
                                    .FirstOrDefaultAsync(ct);
                                if (tfr != null)
                                {
                                    resolvedTfrId = tfr.Id;
                                }
                                else if (die.ProfileId > 0)
                                {
                                    var bpByProfile = await _context.DieBluePrints.AsNoTracking()
                                        .Where(b => b.ProfileId == die.ProfileId && !b.IsDelete)
                                        .OrderByDescending(b => b.Id)
                                        .FirstOrDefaultAsync(ct);
                                    if (bpByProfile != null && bpByProfile.TechnicalFeasibilityReviewId > 0)
                                    {
                                        resolvedTfrId = bpByProfile.TechnicalFeasibilityReviewId;
                                    }
                                }
                            }
                        }
                    }

                    int? retestOfTrialId = null;
                    retestOfTrialId = await _context.DieTrial.AsNoTracking()
                        .Where(t => (t.DieId == entity.DieId || t.DiePreparationId == entity.Id) && !t.IsDelete)
                        .OrderByDescending(t => t.Id)
                        .Select(t => (int?)t.Id)
                        .FirstOrDefaultAsync(ct);

                    string trialNo;
                    if (_docNoGenerator != null)
                    {
                        trialNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "TRL", DateTime.UtcNow.ToString("yyyyMM"), 4, ct);
                    }
                    else
                    {
                        var trialCount = await _context.DieTrial.CountAsync(t => t.BranchId == entity.BranchId, ct);
                        trialNo = $"TRL-{DateTime.UtcNow:yyyyMM}-{trialCount + 1:D4}";
                    }

                    var createdTrial = new Domain.Entities.Core.DieTrial
                    {
                        TrialNo = trialNo,
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        DieId = entity.DieId,
                        DiePreparationId = entity.Id,
                        TechnicalFeasibilityReviewId = resolvedTfrId,
                        TrialDate = DateTime.UtcNow,
                        PerformedByUserId = entity.PreparedByUserId > 0 ? entity.PreparedByUserId : (request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1),
                        ResultStatusId = pendingTrialStatus.Id,
                        RetestOfDieTrialId = retestOfTrialId,
                        CorrectionRequired = false,
                        Remarks = $"Auto-generated press trial queue from Die Preparation {entity.PreparationNo} (Trial Ready).",
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        UpdatedOn = DateTime.UtcNow
                    };

                    _context.DieTrial.Add(createdTrial);
                }
            }

            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }, cancellationToken);
    }
}