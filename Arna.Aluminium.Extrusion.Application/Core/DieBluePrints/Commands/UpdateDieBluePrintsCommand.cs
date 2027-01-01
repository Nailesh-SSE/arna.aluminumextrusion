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

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;

public class UpdateDieBluePrintsCommand : IRequest<Result>
{
    public UpdateDieBluePrintsDto Dto { get; set; } = new();

    public UpdateDieBluePrintsCommand() { }
    public UpdateDieBluePrintsCommand(UpdateDieBluePrintsDto dto) => Dto = dto;
}

public class UpdateDieBluePrintsCommandHandler : IRequestHandler<UpdateDieBluePrintsCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public UpdateDieBluePrintsCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateDieBluePrintsCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await _context.DieBluePrints
                .FirstOrDefaultAsync(d => d.Id == request.Dto.Id && !d.IsDelete, ct);
            if (entity == null)
                return Result.Failure("Die Blueprint record not found.");

            if (_guardService != null)
            {
                var cap = await _guardService.GetDieBluePrintsCapabilityAsync(entity.Id, ct);
                if (!cap.CanEdit)
                    return Result.Failure(cap.ActionLockReason ?? "This Die Blueprint record is locked and cannot be edited.");
                if (entity.IsActive && !request.Dto.IsActive && !cap.CanToggleActive)
                    return Result.Failure(cap.ActionLockReason ?? "Cannot deactivate Die Blueprint in its current status.");
            }

            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected plant does not belong to the selected branch.");

            var profile = await _context.ProfileMaster.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.ProfileId && !p.IsDelete, ct);
            if (profile == null || profile.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected profile does not belong to the selected branch.");

            if (request.Dto.TechnicalFeasibilityReviewId.HasValue && request.Dto.TechnicalFeasibilityReviewId.Value > 0)
            {
                var tfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == request.Dto.TechnicalFeasibilityReviewId.Value && !t.IsDelete, ct);
                if (tfr == null || tfr.BranchId != request.Dto.BranchId)
                    return Result.Failure("Selected technical review does not belong to the selected branch.");
            }

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.Dto.RequestedByUserId && !u.IsDelete, ct);
            if (user == null)
                return Result.Failure("Requesting user does not exist.");

            var status = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, ct);
            if (status == null)
                return Result.Failure("Selected status does not exist.");

            if (!request.Dto.IsActive &&
                (string.Equals(status.StatusCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.UnderCorrection, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.Washing, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(status.StatusCode, StatusConstants.Codes.Broken, StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Failure($"Cannot deactivate Die Blueprint while target status is '{status.StatusCode}'.");
            }

            if (request.Dto.DieId.HasValue && request.Dto.DieId.Value > 0)
            {
                var die = await _context.DieMaster.AsNoTracking()
                    .FirstOrDefaultAsync(d => d.Id == request.Dto.DieId.Value && !d.IsDelete, ct);
                if (die == null || die.BranchId != request.Dto.BranchId)
                    return Result.Failure("Selected die does not belong to the selected branch.");
            }

            var exists = await _context.DieBluePrints
                .AnyAsync(d => d.Id != request.Dto.Id &&
                               d.BranchId == request.Dto.BranchId &&
                               d.DevelopmentNo.ToLower() == request.Dto.DevelopmentNo.Trim().ToLower() &&
                               !d.IsDelete, ct);
            if (exists)
                return Result.Failure($"Development No '{request.Dto.DevelopmentNo}' already exists in this branch.");

            var previousRemark = entity.Remarks;
            entity.DevelopmentNo = request.Dto.DevelopmentNo.Trim();
            entity.BranchId = request.Dto.BranchId;
            entity.PlantId = request.Dto.PlantId;
            entity.DieBluePrintsImage = request.Dto.DieBluePrintsImage;
            entity.DieBluePrintsDocument = request.Dto.DieBluePrintsDocument;
            entity.TechnicalFeasibilityReviewId = request.Dto.TechnicalFeasibilityReviewId ?? 0;
            entity.ProfileId = request.Dto.ProfileId;
            entity.DieId = request.Dto.DieId > 0 ? request.Dto.DieId : null;
            entity.DevelopmentType = request.Dto.DevelopmentType.Trim().ToUpper();
            entity.RequestedByUserId = request.Dto.RequestedByUserId;
            entity.RequiredDate = request.Dto.RequiredDate;
            entity.Remarks = request.Dto.Remarks;
            entity.RequestedCorrection = request.Dto.RequestedCorrection;
            entity.HasReadyForPreparation = request.Dto.HasReadyForPreparation;
            entity.IsActive = request.Dto.IsActive;
            entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            entity.UpdatedOn = DateTime.UtcNow;

            // Auto-promote status to COMPLETED (or APPROVED) when flag is set, regardless of what status user sent
            if (!request.Dto.IsActive && request.Dto.HasReadyForPreparation)
                return Result.Failure("Activate the blueprint before releasing preparation.");
            if (request.Dto.HasReadyForPreparation)
            {
                var completedStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == "DIE_DEVELOPMENT" && (s.StatusCode == "COMPLETED" || s.StatusCode == "APPROVED")
                             && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.StatusCode == "COMPLETED")
                    .ThenByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(ct);
                if (completedStatus != null)
                {
                    entity.StatusId = completedStatus.Id;
                    status = completedStatus; // keep reference in sync for downstream check
                }
            }
            else
            {
                entity.StatusId = request.Dto.StatusId;
            }

            // D-Auto-1: Never blindly attach an existing die by ProfileId (multiple dies can share a profile).
            int? resolvedDieId = entity.DieId.HasValue && entity.DieId.Value > 0 ? entity.DieId : null;
            if (!resolvedDieId.HasValue && entity.TechnicalFeasibilityReviewId > 0)
            {
                var linkedTfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == entity.TechnicalFeasibilityReviewId && !t.IsDelete, ct);
                if (linkedTfr?.RequiredDieId is int explicitDieId && explicitDieId > 0)
                {
                    resolvedDieId = explicitDieId;
                    entity.DieId = explicitDieId;
                }
            }

            // Automated Workflow: When HasReadyForPreparation flag is set, auto-create DiePreparation in PENDING status if no OPEN preparation exists (D-Auto-2)
            bool isCompletedOrApproved = entity.HasReadyForPreparation ||
                                         string.Equals(status.StatusCode, "COMPLETED", StringComparison.OrdinalIgnoreCase) ||
                                         string.Equals(status.StatusCode, "APPROVED", StringComparison.OrdinalIgnoreCase);

            if (entity.IsActive && isCompletedOrApproved && entity.HasReadyForPreparation)
            {
                if (!resolvedDieId.HasValue)
                {
                    var profileMaster = await _context.ProfileMaster.AsNoTracking()
                        .FirstOrDefaultAsync(p => p.Id == entity.ProfileId && !p.IsDelete, ct);
                    string profileCode = profileMaster?.ProfileCode ?? $"PROF-{entity.ProfileId}";
                    string newDieCode;
                    if (_docNoGenerator != null)
                    {
                        newDieCode = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, $"DIE-{profileCode}", "GEN", 3, ct);
                    }
                    else
                    {
                        var dieCount = await _context.DieMaster.CountAsync(d => d.BranchId == entity.BranchId, ct);
                        newDieCode = $"DIE-{profileCode}-{dieCount + 1:D3}";
                    }

                    var trialStatus = await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.StatusGroup == StatusConstants.Groups.Die && s.StatusCode == StatusConstants.Codes.Trial && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                        .OrderByDescending(s => s.BranchId == entity.BranchId)
                        .FirstOrDefaultAsync(ct);
                    if (trialStatus == null)
                        return Result.Failure($"Status '{StatusConstants.Groups.Die}/{StatusConstants.Codes.Trial}' is missing in StatusMaster.");

                    var newDie = new Domain.Entities.Core.DieMaster
                    {
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        DieCode = newDieCode,
                        DieName = $"Extrusion Tooling for Blueprint {entity.DevelopmentNo} ({profileCode})",
                        ProfileId = entity.ProfileId,
                        CavityCount = 1,
                        StatusId = trialStatus.Id,
                        IsQaVerified = false,
                        IsActive = false,
                        CreatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        UpdatedOn = DateTime.UtcNow
                    };
                    _context.DieMaster.Add(newDie);
                    await _context.SaveChangesAsync(ct);

                    resolvedDieId = newDie.Id;
                    entity.DieId = newDie.Id;
                    await _context.SaveChangesAsync(ct);
                }

                // Check if an existing DiePreparation already exists (e.g. returning from Trial Correction loop)
                var existingPrep = await _context.DiePreparation
                    .Where(dp => dp.BranchId == entity.BranchId
                              && !dp.IsDelete
                              && (dp.ProofReference == entity.DevelopmentNo || (resolvedDieId.HasValue && dp.DieId == resolvedDieId.Value)))
                    .OrderByDescending(dp => dp.Id)
                    .FirstOrDefaultAsync(ct);

                if (existingPrep != null)
                {
                    var existingPrepCode = await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.Id == existingPrep.StatusId)
                        .Select(s => s.StatusCode)
                        .FirstOrDefaultAsync(ct);

                    if (string.Equals(existingPrepCode, StatusConstants.Codes.Completed, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(existingPrepCode, StatusConstants.Codes.Approved, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(existingPrepCode, StatusConstants.Codes.TrialReady, StringComparison.OrdinalIgnoreCase))
                    {
                        var correctionPrepStatus = await _context.StatusMaster.AsNoTracking()
                            .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.Correction && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                            .OrderByDescending(s => s.BranchId == entity.BranchId)
                            .FirstOrDefaultAsync(ct)
                            ?? await _context.StatusMaster.AsNoTracking()
                                .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation && s.StatusCode == StatusConstants.Codes.Pending && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                                .OrderByDescending(s => s.BranchId == entity.BranchId)
                                .FirstOrDefaultAsync(ct);

                        if (correctionPrepStatus != null)
                        {
                            existingPrep.StatusId = correctionPrepStatus.Id;
                        }
                        existingPrep.HasReadyForTrial = false;
                        existingPrep.EndDate = null;
                        existingPrep.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                        existingPrep.UpdatedOn = DateTime.UtcNow;
                    }
                }
                else
                {
                    string prepNo;
                    if (_docNoGenerator != null)
                    {
                        prepNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, ct);
                    }
                    else
                    {
                        var prepCount = await _context.DiePreparation.CountAsync(p => p.BranchId == entity.BranchId, ct);
                        prepNo = $"PREP-{DateTime.UtcNow:yyyyMM}-{prepCount + 1:D4}";
                    }

                    var prepStatus = await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.StatusGroup == StatusConstants.Groups.DiePreparation &&
                                    s.StatusCode == StatusConstants.Codes.Pending &&
                                    !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                        .OrderByDescending(s => s.BranchId == entity.BranchId)
                        .FirstOrDefaultAsync(ct);
                    if (prepStatus == null)
                        return Result.Failure($"Status '{StatusConstants.Groups.DiePreparation}/{StatusConstants.Codes.Pending}' is missing in StatusMaster.");

                    string prepType = string.IsNullOrWhiteSpace(entity.RequestedCorrection) ? "NEW_MANUFACTURE" : "REPAIR";
                    string workDesc = string.IsNullOrWhiteSpace(entity.RequestedCorrection)
                        ? $"New manufacture toolroom preparation and inspection for Blueprint {entity.DevelopmentNo}."
                        : $"Toolroom correction rework for Blueprint {entity.DevelopmentNo}. Required changes: {entity.RequestedCorrection}";

                    var newPrep = new Domain.Entities.Core.DiePreparation
                    {
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        DieId = resolvedDieId ?? 0,
                        PreparationNo = prepNo,
                        PreparedByUserId = entity.RequestedByUserId > 0 ? entity.RequestedByUserId : 1,
                        WorkDescription = workDesc,
                        StartDate = DateTime.UtcNow,
                        PreparationType = prepType,
                        ProofReference = entity.DevelopmentNo,
                        DieType = "SOLID",
                        CavityCount = 1,
                        StatusId = prepStatus.Id,
                        HasReadyForTrial = false,
                        IsBrokenDuringWashing = false,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        UpdatedOn = DateTime.UtcNow
                    };

                    _context.DiePreparation.Add(newPrep);
                }
            }

            await _context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                _context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.DieBluePrints,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.DieBluePrints,
                entity.Id, entity.DevelopmentNo, previousRemark, entity.Remarks,
                entity.BranchId, entity.PlantId, entity.UpdatedBy ?? 1,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, ct);

            return Result.Success();
        }, cancellationToken);
    }
}