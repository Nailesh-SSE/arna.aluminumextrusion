using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;

public class CreateDiePreparationCommand : IRequest<Result<int>>
{
    public CreateDiePreparationDto Dto { get; set; } = new();

    public CreateDiePreparationCommand() { }
    public CreateDiePreparationCommand(CreateDiePreparationDto dto) => Dto = dto;
}

public class CreateDiePreparationCommandHandler : IRequestHandler<CreateDiePreparationCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateDiePreparationCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateDiePreparationCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var die = await _context.DieMaster
            .FirstOrDefaultAsync(d => d.Id == request.Dto.DieId && !d.IsDelete, cancellationToken);
        if (die == null || die.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected die does not belong to the selected branch.");

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.PreparedByUserId && !u.IsDelete, cancellationToken);
        if (user == null)
            return Result<int>.Failure("Assigned engineer/technician does not exist.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result<int>.Failure("Selected status does not exist.");

        if (request.Dto.EndDate.HasValue && request.Dto.EndDate.Value < request.Dto.StartDate)
            return Result<int>.Failure("End date cannot be prior to the start date.");

        var exists = await _context.DiePreparation
            .AnyAsync(d => d.BranchId == request.Dto.BranchId &&
                           d.PreparationNo.ToLower() == request.Dto.PreparationNo.Trim().ToLower() &&
                           !d.IsDelete, cancellationToken);
        if (exists)
            return Result<int>.Failure($"Preparation No '{request.Dto.PreparationNo}' already exists in this branch.");

        bool isBroken = string.Equals(status.StatusCode, "BROKEN", StringComparison.OrdinalIgnoreCase) ||
                        status.StatusName.IndexOf("Broken", StringComparison.OrdinalIgnoreCase) >= 0;

        string prepTypeUpper = request.Dto.PreparationType.Trim().ToUpper();

        if (!request.Dto.IsActive && (isBroken || request.Dto.HasReadyForTrial || status.StatusCode is "TRIAL_READY" or "WASHING" or "COMPLETED"))
            return Result<int>.Failure("Activate preparation before recording a transition.");
        if (isBroken)
        {
            if (string.IsNullOrWhiteSpace(request.Dto.BreakdownReason))
            {
                return Result<int>.Failure("Breakdown reason note is compulsory when die preparation status is set to BROKEN.");
            }

            die.IsActive = false;
            die.BreakdownReason = request.Dto.BreakdownReason.Trim();
            die.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
            die.UpdatedOn = DateTime.UtcNow;

            if (request.Dto.SendToRepair)
            {
                var repairingStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "REPAIRING" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
                if (repairingStatus == null)
                {
                    repairingStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "CORRECTION" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
                }
                if (repairingStatus != null)
                {
                    die.StatusId = repairingStatus.Id;
                }
            }
            else
            {
                var brokenDieStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "BROKEN" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
                if (brokenDieStatus != null)
                {
                    die.StatusId = brokenDieStatus.Id;
                }
            }
        }
        else if (prepTypeUpper == "CLEANING")
        {
            var washingStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "WASHING" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            if (washingStatus != null)
            {
                die.StatusId = washingStatus.Id;
            }
            die.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
            die.UpdatedOn = DateTime.UtcNow;
        }
        else if (prepTypeUpper == "REPAIR" || prepTypeUpper == "MODIFICATION")
        {
            var repairingStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "REPAIRING" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            if (repairingStatus == null)
            {
                repairingStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "CORRECTION" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            }
            if (repairingStatus != null)
            {
                die.StatusId = repairingStatus.Id;
            }
            die.IsActive = false;
            die.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
            die.UpdatedOn = DateTime.UtcNow;
        }

        int finalStatusId = request.Dto.StatusId;
        if (request.Dto.HasReadyForTrial && !isBroken)
        {
            var trialReadyStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "DIE_PREPARATION" && s.StatusCode == "TRIAL_READY"
                         && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null))
                .OrderByDescending(s => s.BranchId == request.Dto.BranchId)
                .FirstOrDefaultAsync(cancellationToken);
            if (trialReadyStatus != null)
            {
                finalStatusId = trialReadyStatus.Id;
                status = trialReadyStatus;
            }
        }

        var entity = new Domain.Entities.Core.DiePreparation
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            DieId = request.Dto.DieId,
            PreparationNo = request.Dto.PreparationNo.Trim(),
            PreparedByUserId = request.Dto.PreparedByUserId,
            WorkDescription = request.Dto.WorkDescription.Trim(),
            StartDate = request.Dto.StartDate,
            EndDate = request.Dto.EndDate,
            PreparationType = request.Dto.PreparationType.Trim().ToUpper(),
            ProofReference = request.Dto.ProofReference,
            BreakdownReason = request.Dto.BreakdownReason?.Trim(),
            DieType = !string.IsNullOrWhiteSpace(request.Dto.DieType) ? request.Dto.DieType.Trim().ToUpper() : die.DieType,
            CavityCount = request.Dto.CavityCount > 0 ? request.Dto.CavityCount : (die.CavityCount > 0 ? die.CavityCount : 1),
            StatusId = finalStatusId,
            HasReadyForTrial = request.Dto.HasReadyForTrial,
            IsActive = request.Dto.IsActive,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.UtcNow
        };

        // Sync user-entered DieType and CavityCount to DieMaster
        if (!string.IsNullOrWhiteSpace(entity.DieType))
        {
            die.DieType = entity.DieType;
        }
        if (entity.CavityCount > 0)
        {
            die.CavityCount = entity.CavityCount;
        }
        die.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
        die.UpdatedOn = DateTime.UtcNow;

        _context.DiePreparation.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        // Auto-create toolroom repair preparation when a die breaks and SendToRepair is requested
        if (isBroken && request.Dto.SendToRepair)
        {
            var pendingPrepStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" && s.StatusCode == "PENDING" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);

            string repairPrepNo;
            if (_docNoGenerator != null)
            {
                repairPrepNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
            }
            else
            {
                var prepCount = await _context.DiePreparation.CountAsync(p => p.BranchId == entity.BranchId, cancellationToken);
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
                CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                UpdatedOn = DateTime.UtcNow
            };

            _context.DiePreparation.Add(repairPrep);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Routine Die Cleaning: If washing/cleaning completes without damage, reactivate DieMaster directly without press trial
        bool isCompleted = string.Equals(status.StatusCode, "COMPLETED", StringComparison.OrdinalIgnoreCase);
        if (isCompleted && string.Equals(entity.PreparationType, "CLEANING", StringComparison.OrdinalIgnoreCase) && !isBroken)
        {
            var activeStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "ACTIVE" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            if (activeStatus != null)
            {
                die.StatusId = activeStatus.Id;
            }
            die.IsActive = true;
            die.BreakdownReason = null;
            die.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
            die.UpdatedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Automated Workflow: If created directly in TRIAL_READY status (or HasReadyForTrial), auto-queue into DieTrial
        bool isTrialReady = (entity.HasReadyForTrial ||
                             string.Equals(status.StatusCode, "TRIAL_READY", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(status.StatusCode, "COMPLETED", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(status.StatusName, "Trial Ready", StringComparison.OrdinalIgnoreCase)) && !isBroken;

        if (isTrialReady && !string.Equals(entity.PreparationType, "CLEANING", StringComparison.OrdinalIgnoreCase))
        {
            var preTrialCfg = await _context.Configuration.AsNoTracking()
                .FirstOrDefaultAsync(c => c.BranchId == entity.BranchId && c.Configkey == "ENABLE_PRE_TRIAL_DIE_QA" && !c.IsDelete && c.IsActive, cancellationToken);
            if (preTrialCfg != null && string.Equals(preTrialCfg.ConfigValue, "true", StringComparison.OrdinalIgnoreCase) && !die.IsQaVerified)
            {
                return Result<int>.Failure($"Die '{die.DieCode}' requires Stage-1 Pre-Trial QA clearance before moving to Trial Ready.");
            }

            // Update DieMaster status to TRIAL when preparation is ready for trial
            var trialStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "TRIAL" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            if (trialStatus != null)
            {
                die.StatusId = trialStatus.Id;
                die.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
                die.UpdatedOn = DateTime.UtcNow;
            }

            var pendingTrialStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_TRIAL" &&
                                         s.StatusCode == "PENDING" &&
                                         !s.IsDelete &&
                                         (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);

            if (pendingTrialStatus == null)
            {
                pendingTrialStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_TRIAL" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            }

            var existingTrialInCorrection = await _context.DieTrial
                .FirstOrDefaultAsync(dt => dt.DiePreparationId == entity.Id &&
                                           !dt.IsDelete &&
                                           !dt.HasPass &&
                                           (dt.CorrectionRequired || dt.HasBrock || (pendingTrialStatus != null && dt.ResultStatusId != pendingTrialStatus.Id)), cancellationToken);

            if (existingTrialInCorrection != null)
            {
                if (pendingTrialStatus != null)
                {
                    existingTrialInCorrection.ResultStatusId = pendingTrialStatus.Id;
                }
                existingTrialInCorrection.DiePreparationId = entity.Id;
                existingTrialInCorrection.CorrectionRequired = false;
                existingTrialInCorrection.HasBrock = false;
                existingTrialInCorrection.HasPass = false;
                existingTrialInCorrection.Remarks = $"Re-queued for trial following toolroom preparation/correction {entity.PreparationNo}.";
                existingTrialInCorrection.UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1;
                existingTrialInCorrection.UpdatedOn = DateTime.UtcNow;
                await _context.SaveChangesAsync(cancellationToken);
            }
            else
            {
                var existingTrial = await _context.DieTrial
                    .FirstOrDefaultAsync(dt => dt.DiePreparationId == entity.Id && !dt.IsDelete, cancellationToken);

                if (existingTrial == null)
                {
                    int? resolvedTfrId = null;
                    if (string.Equals(entity.PreparationType, "NEW_MANUFACTURE", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!string.IsNullOrWhiteSpace(entity.ProofReference))
                        {
                            var bpByRef = await _context.DieBluePrints.AsNoTracking()
                                .Where(b => b.DevelopmentNo == entity.ProofReference && !b.IsDelete)
                                .FirstOrDefaultAsync(cancellationToken);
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
                                .FirstOrDefaultAsync(cancellationToken);
                            if (bp != null && bp.TechnicalFeasibilityReviewId > 0)
                            {
                                resolvedTfrId = bp.TechnicalFeasibilityReviewId;
                            }
                            else
                            {
                                var tfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                                    .Where(t => t.RequiredDieId == entity.DieId && !t.IsDelete)
                                    .OrderByDescending(t => t.Id)
                                    .FirstOrDefaultAsync(cancellationToken);
                                if (tfr != null)
                                {
                                    resolvedTfrId = tfr.Id;
                                }
                                else if (die.ProfileId > 0)
                                {
                                    var bpByProfile = await _context.DieBluePrints.AsNoTracking()
                                        .Where(b => b.ProfileId == die.ProfileId && !b.IsDelete)
                                        .OrderByDescending(b => b.Id)
                                        .FirstOrDefaultAsync(cancellationToken);
                                    if (bpByProfile != null && bpByProfile.TechnicalFeasibilityReviewId > 0)
                                    {
                                        resolvedTfrId = bpByProfile.TechnicalFeasibilityReviewId;
                                    }
                                }
                            }
                        }
                    }

                    int? retestOfTrialId = null;
                    if (string.Equals(entity.PreparationType, "REPAIR", StringComparison.OrdinalIgnoreCase))
                    {
                        retestOfTrialId = await _context.DieTrial.AsNoTracking()
                            .Where(t => t.DieId == entity.DieId && !t.IsDelete)
                            .OrderByDescending(t => t.Id)
                            .Select(t => (int?)t.Id)
                            .FirstOrDefaultAsync(cancellationToken);
                    }

                    string trialNo;
                    if (_docNoGenerator != null)
                    {
                        trialNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "TRL", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
                    }
                    else
                    {
                        var trialCount = await _context.DieTrial.CountAsync(t => t.BranchId == entity.BranchId, cancellationToken);
                        trialNo = $"TRL-{DateTime.UtcNow:yyyyMM}-{trialCount + 1:D4}";
                    }

                    var newTrial = new Domain.Entities.Core.DieTrial
                    {
                        TrialNo = trialNo,
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        DieId = entity.DieId,
                        DiePreparationId = entity.Id,
                        TechnicalFeasibilityReviewId = resolvedTfrId,
                        TrialDate = DateTime.UtcNow,
                        PerformedByUserId = entity.PreparedByUserId > 0 ? entity.PreparedByUserId : (request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1),
                        ResultStatusId = pendingTrialStatus?.Id ?? 1,
                        RetestOfDieTrialId = retestOfTrialId,
                        CorrectionRequired = false,
                        Remarks = $"Auto-generated press trial queue from Die Preparation {entity.PreparationNo} (Trial Ready).",
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                        UpdatedOn = DateTime.UtcNow
                    };

                    _context.DieTrial.Add(newTrial);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }
        }

        return Result<int>.Success(entity.Id);
    }
}