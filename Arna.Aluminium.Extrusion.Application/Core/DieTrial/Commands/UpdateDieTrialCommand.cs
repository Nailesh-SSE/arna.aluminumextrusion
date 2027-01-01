using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;

public class UpdateDieTrialCommand : IRequest<Result>
{
    public UpdateDieTrialDto Dto { get; set; } = new();

    public UpdateDieTrialCommand() { }
    public UpdateDieTrialCommand(UpdateDieTrialDto dto) => Dto = dto;
}

public class UpdateDieTrialCommandHandler : IRequestHandler<UpdateDieTrialCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public UpdateDieTrialCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateDieTrialCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await _context.DieTrial
                .FirstOrDefaultAsync(d => d.Id == request.Dto.Id && !d.IsDelete, ct);
            if (entity == null)
                return Result.Failure("Die Trial record not found.");

            if (entity.BranchId != request.Dto.BranchId || entity.PlantId != request.Dto.PlantId ||
                entity.DiePreparationId != request.Dto.DiePreparationId)
                return Result.Failure("A trial cannot be moved to a different branch, plant or preparation.");
            if (_guardService != null)
            {
                var cap = await _guardService.GetDieTrialCapabilityAsync(entity.Id, ct);
                if (!cap.CanEdit)
                    return Result.Failure(cap.ActionLockReason ?? "This Die Trial record is locked and cannot be edited.");
                if (entity.IsActive && !request.Dto.IsActive && !cap.CanToggleActive)
                    return Result.Failure(cap.ActionLockReason ?? "Cannot deactivate Die Trial in its current status.");
            }

            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected plant does not belong to the selected branch.");

            var prep = await _context.DiePreparation.AsNoTracking()
                .FirstOrDefaultAsync(dp => dp.Id == request.Dto.DiePreparationId && !dp.IsDelete, ct);
            if (prep == null || prep.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected die preparation does not belong to the selected branch.");

            if (!entity.IsActive && !prep.HasReadyForTrial && entity.RecoveryHistory != null)
                return Result.Failure("Complete the restarted preparation before performing the retrial.");
            bool isNewManufacture = string.Equals(prep.PreparationType, "NEW_MANUFACTURE", StringComparison.OrdinalIgnoreCase);
            int effectiveTfrId = isNewManufacture ? request.Dto.TechnicalFeasibilityReviewId : 0;

            if (effectiveTfrId > 0)
            {
                var tfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == effectiveTfrId && !t.IsDelete, ct);
                if (tfr == null || tfr.BranchId != request.Dto.BranchId)
                    return Result.Failure("Selected technical review does not belong to the selected branch.");
            }

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.Dto.PerformedByUserId && !u.IsDelete, ct);
            if (user == null)
                return Result.Failure("Conducting engineer/operator does not exist.");

            var resultStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Dto.ResultStatusId && !s.IsDelete, ct);
            if (resultStatus == null)
                return Result.Failure("Selected trial result status does not exist.");

            if (request.Dto.RetestOfDieTrialId.HasValue && request.Dto.RetestOfDieTrialId.Value > 0)
            {
                if (request.Dto.RetestOfDieTrialId.Value == request.Dto.Id)
                    return Result.Failure("A trial cannot be a retest of itself.");

                var priorTrial = await _context.DieTrial.AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == request.Dto.RetestOfDieTrialId.Value && !t.IsDelete, ct);
                if (priorTrial == null || priorTrial.BranchId != request.Dto.BranchId)
                    return Result.Failure("Referenced previous trial does not belong to the selected branch.");
            }

            var exists = await _context.DieTrial
                .AnyAsync(d => d.Id != request.Dto.Id &&
                               d.BranchId == request.Dto.BranchId &&
                               d.TrialNo.ToLower() == request.Dto.TrialNo.Trim().ToLower() &&
                               !d.IsDelete, ct);
            if (exists)
                return Result.Failure($"Trial No '{request.Dto.TrialNo}' already exists in this branch.");

            bool isPass = request.Dto.HasPass || resultStatus.StatusCode == "APPROVED" ||
                          string.Equals(resultStatus.StatusCode, "PASS", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(resultStatus.StatusName, "Feasible (Passed)", StringComparison.OrdinalIgnoreCase);

            bool isDieBroken = request.Dto.HasBrock || request.Dto.IsDieBroken || resultStatus.StatusCode == "BROKEN";
            bool correctionRequired = request.Dto.CorrectionRequired || resultStatus.StatusCode == "CORRECTION";
            bool directPreparationRequired = request.Dto.DirectPreparationRequired;
            bool remakeRequired = request.Dto.RemakeRequired;
            var hasDecision = isPass || isDieBroken || correctionRequired || directPreparationRequired ||
                remakeRequired || resultStatus.StatusCode is "FAIL" or "RETEST_REQUIRED" or "BROKEN" or "APPROVED";
            if (hasDecision && (!request.Dto.IsActive || !prep.IsActive))
                return Result.Failure("Reactivate the trial and its preparation before recording an outcome.");
            if (hasDecision && request.Dto.DieId > 0 && prep.DieId > 0 && request.Dto.DieId != prep.DieId)
                return Result.Failure("The die must match the preparation.");
            if (isPass && (isDieBroken || correctionRequired || directPreparationRequired || remakeRequired))
                return Result.Failure("Choose only one outcome before saving.");

            if (!request.Dto.IsActive &&
                (isDieBroken || correctionRequired ||
                 string.Equals(resultStatus.StatusCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(resultStatus.StatusCode, StatusConstants.Codes.UnderCorrection, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(resultStatus.StatusCode, StatusConstants.Codes.Washing, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(resultStatus.StatusCode, StatusConstants.Codes.Broken, StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Failure("Cannot mark Die Trial as Inactive while the die is in Correction or Broken state.");
            }

            int finalResultStatusId = request.Dto.ResultStatusId;

            if (isPass)
            {
                correctionRequired = false;
                directPreparationRequired = false;
                remakeRequired = false;
                isDieBroken = false;

                var approvedStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DieTrial && s.StatusCode == StatusConstants.Codes.Approved && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.BranchId == request.Dto.BranchId)
                    .FirstOrDefaultAsync(ct)
                    ?? await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == StatusConstants.Groups.DieTrial && s.StatusCode == StatusConstants.Codes.Pass && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), ct);
                if (approvedStatus != null)
                {
                    finalResultStatusId = approvedStatus.Id;
                }
            }
            else if (isDieBroken)
            {
                isPass = false;
                correctionRequired = false;
                var brokenStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DieTrial && (s.StatusCode == StatusConstants.Codes.Broken || s.StatusCode == StatusConstants.Codes.Fail) && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.StatusCode == StatusConstants.Codes.Broken)
                    .FirstOrDefaultAsync(ct);
                if (brokenStatus != null)
                {
                    finalResultStatusId = brokenStatus.Id;
                }
            }
            else if (correctionRequired)
            {
                isPass = false;
                isDieBroken = false;
                var correctionStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == StatusConstants.Groups.DieTrial && (s.StatusCode == StatusConstants.Codes.Correction || s.StatusCode == StatusConstants.Codes.Conditional || s.StatusCode == StatusConstants.Codes.RetestRequired) && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.StatusCode == StatusConstants.Codes.Correction)
                    .FirstOrDefaultAsync(ct);
                if (correctionStatus != null)
                {
                    finalResultStatusId = correctionStatus.Id;
                }
            }

            int? dieId = request.Dto.DieId > 0 ? request.Dto.DieId : prep.DieId;

            var previousRemark = entity.Remarks;
            entity.TrialNo = request.Dto.TrialNo.Trim();
            entity.BranchId = request.Dto.BranchId;
            entity.PlantId = request.Dto.PlantId;
            entity.DieId = dieId;
            entity.DiePreparationId = request.Dto.DiePreparationId;
            entity.TechnicalFeasibilityReviewId = effectiveTfrId > 0 ? effectiveTfrId : null;
            entity.LocationId = request.Dto.LocationId > 0 ? request.Dto.LocationId : null;
            entity.TrialDate = request.Dto.TrialDate;
            entity.PerformedByUserId = request.Dto.PerformedByUserId;
            entity.ResultStatusId = finalResultStatusId;
            entity.RetestOfDieTrialId = request.Dto.RetestOfDieTrialId > 0 ? request.Dto.RetestOfDieTrialId : null;
            entity.CorrectionRequired = correctionRequired;
            entity.DirectPreparationRequired = directPreparationRequired;
            entity.RemakeRequired = remakeRequired;
            entity.IsDieBroken = isDieBroken;
            entity.HasPass = isPass;
            entity.HasBrock = isDieBroken;
            entity.ReasonCodeId = request.Dto.ReasonCodeId > 0 ? request.Dto.ReasonCodeId : null;
            entity.AttachmentData = request.Dto.AttachmentData;
            entity.Remarks = request.Dto.Remarks;
            entity.IsActive = request.Dto.IsActive;
            entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            entity.UpdatedOn = DateTime.UtcNow;

            await DieTrialWorkflowHelper.ApplyTrialOutcomeAsync(
                _context,
                entity,
                dieId,
                isPass,
                correctionRequired,
                request.Dto.UpdatedBy,
                ct,
                _docNoGenerator);

            // Reset all trial flags after applying Correction or Broken so retrial starts clean
            if (!isPass && (correctionRequired || isDieBroken))
            {
                entity.CorrectionRequired = false;
                entity.HasPass = false;
                entity.IsDieBroken = false;
                entity.HasBrock = false;
                entity.DirectPreparationRequired = false;
                entity.RemakeRequired = false;
            }

            if (hasDecision) RecoverDieTrialCommandHandler.Capture(_context, entity);
            await _context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                _context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.DieTrial,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.DieTrial,
                entity.Id, entity.TrialNo, previousRemark, entity.Remarks,
                entity.BranchId, entity.PlantId, entity.UpdatedBy ?? 1,
                isPass ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Approval
                    : isDieBroken ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection
                    : correctionRequired ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Correction
                    : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General,
                ct);

            return Result.Success();
        }, cancellationToken);
    }
}
