using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Constants;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial;

/// <summary>
/// Shared helper for applying die trial PASS, CORRECTION, DIRECT PREPARATION, REMAKE, and RETIRE outcomes without overwriting
/// manual extrusion die selection on TechnicalFeasibilityReview.
/// </summary>
internal static class DieTrialWorkflowHelper
{
    public static async Task ApplyTrialOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int? dieId,
        bool isPass,
        bool correctionRequired,
        int userId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        int effectiveUserId = userId > 0 ? userId : 1;

        var resultStatus = await context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.ResultStatusId && !s.IsDelete, cancellationToken);
        bool isFail = resultStatus != null &&
                      (string.Equals(resultStatus.StatusCode, "FAIL", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(resultStatus.StatusCode, "RETEST_REQUIRED", StringComparison.OrdinalIgnoreCase));

        bool effectivePass = isPass || entity.HasPass;
        bool effectiveBroken = entity.HasBrock || entity.IsDieBroken;
        bool effectiveCorrection = correctionRequired || entity.CorrectionRequired;

        if (effectivePass)
        {
            await HandlePassOutcomeAsync(context, entity, dieId, effectiveUserId, cancellationToken, docNoGenerator);
        }
        else if (effectiveBroken)
        {
            await HandleBrokenOutcomeAsync(context, entity, dieId, effectiveUserId, cancellationToken);
        }
        else if (entity.DirectPreparationRequired && dieId.HasValue && dieId.Value > 0)
        {
            await HandleDirectPreparationOutcomeAsync(context, entity, dieId.Value, effectiveUserId, cancellationToken, docNoGenerator);
        }
        else if (entity.RemakeRequired)
        {
            await HandleRemakeOutcomeAsync(context, entity, dieId, effectiveUserId, cancellationToken, docNoGenerator);
        }
        else if (effectiveCorrection)
        {
            await HandleCorrectionOutcomeAsync(context, entity, dieId, effectiveUserId, cancellationToken);
        }
        else if (isFail && !effectiveCorrection && !entity.RemakeRequired && dieId.HasValue && dieId.Value > 0)
        {
            // Inspect if this trial was for an existing die repair / modification cycle or if die is in repair
            Domain.Entities.Core.DiePreparation? origPrep = null;
            if (entity.DiePreparationId > 0)
            {
                origPrep = await context.DiePreparation.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == entity.DiePreparationId && !p.IsDelete, cancellationToken);
            }

            var die = await context.DieMaster.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == dieId.Value, cancellationToken);
            string? dieStatusCode = null;
            if (die != null)
            {
                dieStatusCode = await context.StatusMaster.AsNoTracking()
                    .Where(s => s.Id == die.StatusId)
                    .Select(s => s.StatusCode)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            bool isRepairCycle = (origPrep != null && (origPrep.PreparationType == "REPAIR" || origPrep.PreparationType == "MODIFICATION" || origPrep.PreparationType == "REMAKE")) ||
                                 string.Equals(dieStatusCode, "REPAIRING", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(dieStatusCode, "CORRECTION", StringComparison.OrdinalIgnoreCase);

            if (isRepairCycle)
            {
                // Repaired / modified die failed trial: automatically loop back to DiePreparation in PENDING status for re-repair
                await HandleDirectPreparationOutcomeAsync(context, entity, dieId.Value, effectiveUserId, cancellationToken, docNoGenerator);
            }
            else
            {
                await HandlePermanentFailOutcomeAsync(context, entity, dieId.Value, effectiveUserId, cancellationToken);
            }
        }
    }

    private static async Task HandlePassOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int? dieId,
        int effectiveUserId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        // 1. Locate matching DieBluePrints first
        Domain.Entities.Core.DieBluePrints? bp = null;
        if (dieId.HasValue && dieId.Value > 0)
        {
            bp = await context.DieBluePrints
                .FirstOrDefaultAsync(b => b.DieId == dieId.Value && !b.IsDelete, cancellationToken);
        }
        if (bp == null && entity.TechnicalFeasibilityReviewId.HasValue && entity.TechnicalFeasibilityReviewId.Value > 0)
        {
            bp = await context.DieBluePrints
                .FirstOrDefaultAsync(b => b.TechnicalFeasibilityReviewId == entity.TechnicalFeasibilityReviewId.Value && (!b.DieId.HasValue || !dieId.HasValue || b.DieId == dieId.Value) && !b.IsDelete, cancellationToken);
        }
        if (bp == null && entity.DiePreparationId > 0)
        {
            var prepRef = await context.DiePreparation.AsNoTracking()
                .Where(p => p.Id == entity.DiePreparationId && !p.IsDelete)
                .Select(p => p.ProofReference)
                .FirstOrDefaultAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(prepRef))
            {
                bp = await context.DieBluePrints
                    .FirstOrDefaultAsync(b => b.DevelopmentNo == prepRef && !b.IsDelete, cancellationToken);
            }
        }

        var activeDieStatus = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == StatusConstants.Groups.Die && s.StatusCode == StatusConstants.Codes.Active && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1))
            .OrderByDescending(s => s.BranchId == entity.BranchId)
            .FirstOrDefaultAsync(cancellationToken);
        if (activeDieStatus == null)
        {
            throw new InvalidOperationException($"Status '{StatusConstants.Groups.Die}/{StatusConstants.Codes.Active}' is missing in StatusMaster.");
        }

        int activeDieId = dieId.HasValue && dieId.Value > 0 ? dieId.Value : 0;
        Domain.Entities.Core.DieMaster? activeDie = null;

        if (activeDieId > 0)
        {
            // Case A: Existing Die (from repair, washing re-qualification, or production trial)
            activeDie = await context.DieMaster
                .FirstOrDefaultAsync(d => d.Id == activeDieId, cancellationToken);
            if (activeDie != null)
            {
                if (activeDieStatus != null)
                {
                    activeDie.StatusId = activeDieStatus.Id;
                }
                activeDie.IsQaVerified = true;
                activeDie.IsActive = true;
                activeDie.BreakdownReason = null;
                if (entity.LocationId.HasValue && entity.LocationId.Value > 0)
                {
                    activeDie.LocationId = entity.LocationId.Value;
                }
                activeDie.UpdatedBy = effectiveUserId;
                activeDie.UpdatedOn = DateTime.UtcNow;
            }
        }
        else
        {
            // Case B: Brand New Die — auto-create new entry in DieMaster
            int resolvedProfileId = bp?.ProfileId ?? 0;
            if (resolvedProfileId <= 0 && entity.TechnicalFeasibilityReviewId.HasValue && entity.TechnicalFeasibilityReviewId.Value > 0)
            {
                var tfr = await context.TechnicalFeasibilityReview.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == entity.TechnicalFeasibilityReviewId.Value, cancellationToken);
                if (tfr != null && tfr.SalesOrderItemId > 0)
                {
                    var soi = await context.SalesOrderItem.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.Id == tfr.SalesOrderItemId, cancellationToken);
                    resolvedProfileId = soi?.ProfileId ?? 0;
                }
            }

            var profile = resolvedProfileId > 0
                ? await context.ProfileMaster.AsNoTracking().FirstOrDefaultAsync(p => p.Id == resolvedProfileId, cancellationToken)
                : null;

            string profilePrefix = profile != null && !string.IsNullOrWhiteSpace(profile.ProfileCode) ? profile.ProfileCode.Trim() : "PRF";
            string dieCode;
            if (docNoGenerator != null)
            {
                dieCode = await docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, $"DIE-{profilePrefix}", "GEN", 3, cancellationToken);
            }
            else
            {
                var existingDieCount = await context.DieMaster.CountAsync(d => d.BranchId == entity.BranchId, cancellationToken);
                dieCode = $"DIE-{profilePrefix}-{existingDieCount + 1:D3}";
            }

            activeDie = new Domain.Entities.Core.DieMaster
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                DieCode = dieCode,
                DieName = $"{profile?.ProfileName ?? profilePrefix} Extrusion Die Tooling",
                ProfileId = resolvedProfileId,
                DieType = "SOLID",
                CavityCount = 1,
                IsCustomDie = true,
                LocationId = entity.LocationId > 0 ? entity.LocationId : null,
                StatusId = activeDieStatus.Id,
                IsQaVerified = true,
                BreakdownReason = null,
                IsActive = true,
                IsDelete = false,
                CreatedBy = effectiveUserId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = effectiveUserId,
                UpdatedOn = DateTime.UtcNow
            };

            context.DieMaster.Add(activeDie);
            await context.SaveChangesAsync(cancellationToken);

            activeDieId = activeDie.Id;
            entity.DieId = activeDieId;
        }

        // 2. BOM is NOT auto-created on trial pass; users add/link BOM manually in Die Master / BOM module if needed.

        // 3. If TechnicalFeasibilityReview already has this die selected and BOM is approved, promote review if ready
        int tfrId = entity.TechnicalFeasibilityReviewId ?? bp?.TechnicalFeasibilityReviewId ?? 0;
        if (tfrId > 0)
        {
            var tfr = await context.TechnicalFeasibilityReview
                .FirstOrDefaultAsync(t => t.Id == tfrId && !t.IsDelete, cancellationToken);
            if (tfr != null && tfr.RequiredDieId.HasValue && tfr.RequiredDieId.Value == activeDieId && tfr.RequiredBOMId.HasValue)
            {
                var bomIsApproved = await context.BillOfMaterial.AsNoTracking()
                    .AnyAsync(b => b.Id == tfr.RequiredBOMId.Value && b.IsActive && !b.IsDelete &&
                                   (context.StatusMaster.Any(s => s.Id == b.StatusId && s.StatusCode == "APPROVED")), cancellationToken);
                if (bomIsApproved)
                {
                    var approvedTfrStatus = await context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "TECHNICAL_REVIEW" && s.StatusCode == "APPROVED" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                    if (approvedTfrStatus != null)
                    {
                        tfr.StatusId = approvedTfrStatus.Id;
                    }
                    tfr.UpdatedBy = effectiveUserId;
                    tfr.UpdatedOn = DateTime.UtcNow;
                }
            }
        }

        // 4. Synchronize matching DieBluePrints to APPROVED (fallback COMPLETED)
        if (bp != null)
        {
            var approvedBpStatus = await context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == StatusConstants.Groups.DieDevelopment && s.StatusCode == StatusConstants.Codes.Approved && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1))
                .OrderByDescending(s => s.BranchId == entity.BranchId)
                .FirstOrDefaultAsync(cancellationToken)
                ?? await context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DieDevelopment && s.StatusCode == StatusConstants.Codes.Completed && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1))
                    .OrderByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(cancellationToken);
            if (approvedBpStatus != null)
            {
                bp.StatusId = approvedBpStatus.Id;
            }
            if (activeDieId > 0)
            {
                bp.DieId = activeDieId;
            }
            bp.HasReadyForPreparation = true;
            bp.UpdatedBy = effectiveUserId;
            bp.UpdatedOn = DateTime.UtcNow;
        }

        // 5. Synchronize matching DiePreparation to APPROVED (fallback COMPLETED)
        if (entity.DiePreparationId > 0)
        {
            var prep = await context.DiePreparation
                .FirstOrDefaultAsync(p => p.Id == entity.DiePreparationId && !p.IsDelete, cancellationToken);
            if (prep != null)
            {
                var approvedPrepStatus = await context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.Approved && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1))
                    .OrderByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? await context.StatusMaster.AsNoTracking()
                        .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.Completed && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1))
                        .OrderByDescending(s => s.BranchId == entity.BranchId)
                        .FirstOrDefaultAsync(cancellationToken);
                if (approvedPrepStatus != null)
                {
                    prep.StatusId = approvedPrepStatus.Id;
                }
                if (activeDieId > 0 && prep.DieId == 0)
                {
                    prep.DieId = activeDieId;
                }
                prep.HasReadyForTrial = true;
                prep.UpdatedBy = effectiveUserId;
                prep.UpdatedOn = DateTime.UtcNow;

                // Sync CavityCount and DieType to DieMaster if available
                if (activeDie != null)
                {
                    if (entity.LocationId.HasValue && entity.LocationId.Value > 0) activeDie.LocationId = entity.LocationId.Value;
                    if (prep.CavityCount > 0) activeDie.CavityCount = prep.CavityCount;
                    if (!string.IsNullOrWhiteSpace(prep.DieType)) activeDie.DieType = prep.DieType;
                }
            }
        }
    }

    private static async Task HandleDirectPreparationOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int dieId,
        int effectiveUserId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        var dieToCorrect = await context.DieMaster
            .FirstOrDefaultAsync(d => d.Id == dieId, cancellationToken);
        if (dieToCorrect != null)
        {
            var repairStatus = await context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "REPAIRING" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
            if (repairStatus == null)
            {
                repairStatus = await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && (s.StatusCode == "CORRECTION" || s.StatusCode == "UNDER_CORRECTION") && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
            }
            if (repairStatus != null)
            {
                dieToCorrect.StatusId = repairStatus.Id;
            }
            dieToCorrect.IsActive = false;
            dieToCorrect.BreakdownReason = entity.Remarks;
            dieToCorrect.UpdatedBy = effectiveUserId;
            dieToCorrect.UpdatedOn = DateTime.UtcNow;
        }

        var pendingPrepStatus = await context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" &&
                                     s.StatusCode == "PENDING" &&
                                     !s.IsDelete &&
                                     (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);

        string prepNo;
        if (docNoGenerator != null)
        {
            prepNo = await docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
        }
        else
        {
            var prepCount = await context.DiePreparation.CountAsync(p => p.BranchId == entity.BranchId, cancellationToken);
            prepNo = $"PREP-{DateTime.UtcNow:yyyyMM}-{prepCount + 1:D4}";
        }
        string defectRemarks = !string.IsNullOrWhiteSpace(entity.Remarks) ? entity.Remarks.Trim() : "Direct toolroom bench correction requested.";

        var newCorrPrep = new Domain.Entities.Core.DiePreparation
        {
            BranchId = entity.BranchId,
            PlantId = entity.PlantId,
            DieId = dieId,
            PreparationNo = prepNo,
            PreparedByUserId = entity.PerformedByUserId > 0 ? entity.PerformedByUserId : 1,
            WorkDescription = $"Direct toolroom bench correction from Trial {entity.TrialNo}: {defectRemarks}",
            StartDate = DateTime.UtcNow,
            PreparationType = "REPAIR",
            ProofReference = entity.TrialNo,
            DieType = dieToCorrect?.DieType ?? "SOLID",
            CavityCount = dieToCorrect?.CavityCount ?? 1,
            StatusId = pendingPrepStatus?.Id ?? 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = effectiveUserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = effectiveUserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.DiePreparation.Add(newCorrPrep);
    }

    private static async Task HandleRemakeOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int? dieId,
        int effectiveUserId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        string notes = !string.IsNullOrWhiteSpace(entity.Remarks) ? entity.Remarks.Trim() : "New die broke during trial beyond repair. Remake required from steel blank.";

        Domain.Entities.Core.DieMaster? brokenDie = null;
        if (dieId.HasValue && dieId.Value > 0)
        {
            brokenDie = await context.DieMaster.FirstOrDefaultAsync(d => d.Id == dieId.Value, cancellationToken);
            if (brokenDie != null)
            {
                var brokenStatus = await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "BROKEN" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                if (brokenStatus == null)
                {
                    brokenStatus = await context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "RETIRED" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                }
                if (brokenStatus != null)
                {
                    brokenDie.StatusId = brokenStatus.Id;
                }
                brokenDie.IsActive = false;
                brokenDie.BreakdownReason = notes;
                brokenDie.UpdatedBy = effectiveUserId;
                brokenDie.UpdatedOn = DateTime.UtcNow;
            }
        }

        var pendingPrepStatus = await context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" &&
                                     s.StatusCode == "PENDING" &&
                                     !s.IsDelete &&
                                     (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);

        string prepNoRemake;
        if (docNoGenerator != null)
        {
            prepNoRemake = await docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
        }
        else
        {
            var prepCount = await context.DiePreparation.CountAsync(p => p.BranchId == entity.BranchId, cancellationToken);
            prepNoRemake = $"PREP-{DateTime.UtcNow:yyyyMM}-{prepCount + 1:D4}";
        }

        var remakePrep = new Domain.Entities.Core.DiePreparation
        {
            BranchId = entity.BranchId,
            PlantId = entity.PlantId,
            DieId = dieId ?? 0,
            PreparationNo = prepNoRemake,
            PreparedByUserId = entity.PerformedByUserId > 0 ? entity.PerformedByUserId : 1,
            WorkDescription = $"Toolroom remake from fresh steel blank after Trial {entity.TrialNo} failure. Defect notes: {notes}",
            BreakdownReason = notes,
            StartDate = DateTime.UtcNow,
            PreparationType = "REMAKE",
            ProofReference = entity.TrialNo,
            DieType = brokenDie?.DieType ?? "SOLID",
            CavityCount = brokenDie?.CavityCount ?? 1,
            StatusId = pendingPrepStatus?.Id ?? 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = effectiveUserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = effectiveUserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.DiePreparation.Add(remakePrep);
    }

    private static async Task HandleBrokenOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int? dieId,
        int effectiveUserId,
        CancellationToken cancellationToken)
    {
        string notes = !string.IsNullOrWhiteSpace(entity.Remarks)
            ? entity.Remarks.Trim()
            : $"Die broke during Trial {entity.TrialNo}.";

        // 1. Update the associated DiePreparation record to BROKEN with the breakage remark and reset readiness flag
        if (entity.DiePreparationId > 0)
        {
            var prep = await context.DiePreparation
                .FirstOrDefaultAsync(p => p.Id == entity.DiePreparationId && !p.IsDelete, cancellationToken);
            if (prep != null)
            {
                var brokenPrepStatus = await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" &&
                                             s.StatusCode == "BROKEN" &&
                                             !s.IsDelete &&
                                             (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);

                if (brokenPrepStatus != null)
                {
                    prep.StatusId = brokenPrepStatus.Id;
                }
                prep.HasReadyForTrial = false;
                prep.BreakdownReason = notes;
                prep.WorkDescription = $"[BROKEN IN TRIAL {entity.TrialNo}]: {notes}";
                prep.UpdatedBy = effectiveUserId;
                prep.UpdatedOn = DateTime.UtcNow;
            }
        }

        // 2. If existing die in DieMaster, set its status to BROKEN and deactivate
        if (dieId.HasValue && dieId.Value > 0)
        {
            var brokenDie = await context.DieMaster
                .FirstOrDefaultAsync(d => d.Id == dieId.Value && !d.IsDelete, cancellationToken);
            if (brokenDie != null)
            {
                var brokenDieStatus = await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" &&
                                             s.StatusCode == "BROKEN" &&
                                             !s.IsDelete &&
                                             (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);

                if (brokenDieStatus != null)
                {
                    brokenDie.StatusId = brokenDieStatus.Id;
                }
                brokenDie.IsActive = false;
                brokenDie.BreakdownReason = notes;
                brokenDie.UpdatedBy = effectiveUserId;
                brokenDie.UpdatedOn = DateTime.UtcNow;
            }
        }
    }

    private static async Task HandleCorrectionOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int? dieId,
        int effectiveUserId,
        CancellationToken cancellationToken)
    {
        Domain.Entities.Core.DieMaster? dieToCorrect = null;
        if (dieId.HasValue && dieId.Value > 0)
        {
            dieToCorrect = await context.DieMaster
                .FirstOrDefaultAsync(d => d.Id == dieId.Value, cancellationToken);
            if (dieToCorrect != null)
            {
                var repairStatus = await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "REPAIRING" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                if (repairStatus == null)
                {
                    repairStatus = await context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && (s.StatusCode == "CORRECTION" || s.StatusCode == "UNDER_CORRECTION") && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                }
                if (repairStatus != null)
                {
                    dieToCorrect.StatusId = repairStatus.Id;
                }
                dieToCorrect.IsActive = false;
                dieToCorrect.BreakdownReason = entity.Remarks;
                dieToCorrect.UpdatedBy = effectiveUserId;
                dieToCorrect.UpdatedOn = DateTime.UtcNow;
            }
        }

        string trialNote = !string.IsNullOrWhiteSpace(entity.Remarks) ? entity.Remarks.Trim() : "Correction required before retest.";

        bool isFromTechnicalReview = entity.TechnicalFeasibilityReviewId.HasValue && entity.TechnicalFeasibilityReviewId.Value > 0;

        if (!isFromTechnicalReview)
        {
            // DieMaster-originated repair/correction: NEVER route back to DieBluePrints.
            if (entity.DiePreparationId > 0)
            {
                var prep = await context.DiePreparation
                    .FirstOrDefaultAsync(p => p.Id == entity.DiePreparationId && !p.IsDelete, cancellationToken);
                if (prep != null)
                {
                    var prepPendingStatus = await context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" && (s.StatusCode == "CORRECTION" || s.StatusCode == "PENDING" || s.StatusCode == "IN_PROGRESS") && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                    if (prepPendingStatus != null)
                    {
                        prep.StatusId = prepPendingStatus.Id;
                    }
                    prep.HasReadyForTrial = false;
                    prep.WorkDescription = $"[CORRECTION FROM TRIAL {entity.TrialNo}]: {trialNote}";
                    prep.UpdatedBy = effectiveUserId;
                    prep.UpdatedOn = DateTime.UtcNow;
                }
            }
            return;
        }

        // Locate matching DieBluePrints (for TechnicalReview-originated new die manufacturing)
        Domain.Entities.Core.DieBluePrints? bp = null;
        if (dieId.HasValue && dieId.Value > 0)
        {
            bp = await context.DieBluePrints
                .FirstOrDefaultAsync(b => b.DieId == dieId.Value && !b.IsDelete, cancellationToken);
        }
        if (bp == null && dieToCorrect != null && dieToCorrect.ProfileId > 0)
        {
            bp = await context.DieBluePrints
                .FirstOrDefaultAsync(b => b.ProfileId == dieToCorrect.ProfileId && !b.IsDelete, cancellationToken);
        }
        if (bp == null && entity.TechnicalFeasibilityReviewId.HasValue && entity.TechnicalFeasibilityReviewId.Value > 0)
        {
            bp = await context.DieBluePrints
                .FirstOrDefaultAsync(b => b.TechnicalFeasibilityReviewId == entity.TechnicalFeasibilityReviewId.Value && !b.IsDelete, cancellationToken);
        }
        if (bp == null && entity.DiePreparationId > 0)
        {
            var prepRef = await context.DiePreparation.AsNoTracking()
                .Where(p => p.Id == entity.DiePreparationId && !p.IsDelete)
                .Select(p => p.ProofReference)
                .FirstOrDefaultAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(prepRef))
            {
                bp = await context.DieBluePrints
                    .FirstOrDefaultAsync(b => b.DevelopmentNo == prepRef && !b.IsDelete, cancellationToken);
            }
        }

        // Synchronize DieBluePrints: revert status to UNDER_CORRECTION/PENDING, reset HasReadyForPreparation = false, and record RequestedCorrection
        if (bp != null)
        {
            var bpCorrectionStatus = await context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == StatusConstants.Groups.DieDevelopment && s.StatusCode == StatusConstants.Codes.Correction && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1))
                .OrderByDescending(s => s.BranchId == entity.BranchId)
                .FirstOrDefaultAsync(cancellationToken)
                ?? await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == StatusConstants.Groups.DieDevelopment && (s.StatusCode == StatusConstants.Codes.UnderCorrection || s.StatusCode == StatusConstants.Codes.Pending || s.StatusCode == StatusConstants.Codes.InDesign) && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
            if (bpCorrectionStatus != null)
            {
                bp.StatusId = bpCorrectionStatus.Id;
            }
            bp.HasReadyForPreparation = false; // Gating flag reset

            string correctionEntry = $"[Trial {entity.TrialNo} ({DateTime.UtcNow:yyyy-MM-dd})]: {trialNote}";
            if (string.IsNullOrWhiteSpace(bp.RequestedCorrection))
            {
                bp.RequestedCorrection = correctionEntry;
            }
            else if (!bp.RequestedCorrection.Contains(entity.TrialNo))
            {
                bp.RequestedCorrection = $"{correctionEntry}\r\n---\r\n{bp.RequestedCorrection}";
            }
            bp.UpdatedBy = effectiveUserId;
            bp.UpdatedOn = DateTime.UtcNow;
        }

        // Mark previous trial preparation as completed so toolroom does not act prematurely before blueprint redesign
        if (entity.DiePreparationId > 0)
        {
            var prep = await context.DiePreparation
                .FirstOrDefaultAsync(p => p.Id == entity.DiePreparationId && !p.IsDelete, cancellationToken);
            if (prep != null)
            {
                var compPrepStatus = await context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" && s.StatusCode == "COMPLETED" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
                if (compPrepStatus != null)
                {
                    prep.StatusId = compPrepStatus.Id;
                }
                prep.HasReadyForTrial = false; // Gating flag reset
                prep.WorkDescription = $"[CORRECTION FROM TRIAL {entity.TrialNo}]: {trialNote}";
                prep.UpdatedBy = effectiveUserId;
                prep.UpdatedOn = DateTime.UtcNow;
            }
        }
    }

    private static async Task HandlePermanentFailOutcomeAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.DieTrial entity,
        int dieId,
        int effectiveUserId,
        CancellationToken cancellationToken)
    {
        var dieToRetire = await context.DieMaster.FirstOrDefaultAsync(d => d.Id == dieId, cancellationToken);
        if (dieToRetire != null)
        {
            var retiredStatus = await context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && (s.StatusCode == "RETIRED" || s.StatusCode == "BROKEN") && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1), cancellationToken);
            if (retiredStatus != null)
            {
                dieToRetire.StatusId = retiredStatus.Id;
            }
            dieToRetire.IsActive = false;
            dieToRetire.BreakdownReason = entity.Remarks;
            dieToRetire.UpdatedBy = effectiveUserId;
            dieToRetire.UpdatedOn = DateTime.UtcNow;
        }
    }
}