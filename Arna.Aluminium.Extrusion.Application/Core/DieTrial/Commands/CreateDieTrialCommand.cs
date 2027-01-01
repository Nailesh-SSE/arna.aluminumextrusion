using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;

public class CreateDieTrialCommand : IRequest<Result<int>>
{
    public CreateDieTrialDto Dto { get; set; } = new();

    public CreateDieTrialCommand() { }
    public CreateDieTrialCommand(CreateDieTrialDto dto) => Dto = dto;
}

public class CreateDieTrialCommandHandler : IRequestHandler<CreateDieTrialCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateDieTrialCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateDieTrialCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var prep = await _context.DiePreparation.AsNoTracking()
            .FirstOrDefaultAsync(dp => dp.Id == request.Dto.DiePreparationId && !dp.IsDelete, cancellationToken);
        if (prep == null || prep.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected die preparation does not belong to the selected branch.");

        if (request.Dto.TechnicalFeasibilityReviewId > 0)
        {
            var tfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Dto.TechnicalFeasibilityReviewId && !t.IsDelete, cancellationToken);
            if (tfr == null || tfr.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected technical review does not belong to the selected branch.");
        }

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.PerformedByUserId && !u.IsDelete, cancellationToken);
        if (user == null)
            return Result<int>.Failure("Conducting engineer/operator does not exist.");

        var resultStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.ResultStatusId && !s.IsDelete, cancellationToken);
        if (resultStatus == null)
            return Result<int>.Failure("Selected trial result status does not exist.");

        int? dieId = request.Dto.DieId > 0 ? request.Dto.DieId : prep.DieId;
        if (dieId.HasValue && dieId.Value > 0)
        {
            var die = await _context.DieMaster.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == dieId.Value && !d.IsDelete, cancellationToken);
            if (die == null || die.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected die does not belong to the selected branch.");
        }

        if (request.Dto.RetestOfDieTrialId.HasValue && request.Dto.RetestOfDieTrialId.Value > 0)
        {
            var priorTrial = await _context.DieTrial.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Dto.RetestOfDieTrialId.Value && !t.IsDelete, cancellationToken);
            if (priorTrial == null || priorTrial.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Referenced previous trial does not belong to the selected branch.");
        }

        // Logical consistency: If PASS, CorrectionRequired and broken must be false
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
            return Result<int>.Failure("Reactivate the trial and its preparation before recording an outcome.");
        if (hasDecision && request.Dto.DieId > 0 && prep.DieId > 0 && request.Dto.DieId != prep.DieId)
            return Result<int>.Failure("The die must match the preparation.");
        if (isPass && (isDieBroken || correctionRequired || directPreparationRequired || remakeRequired))
            return Result<int>.Failure("Choose only one outcome before saving.");

        int finalResultStatusId = request.Dto.ResultStatusId;

        if (isPass)
        {
            correctionRequired = false;
            directPreparationRequired = false;
            remakeRequired = false;
            isDieBroken = false;

            if (!string.Equals(resultStatus.StatusCode, "PASS", StringComparison.OrdinalIgnoreCase))
            {
                var passStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_TRIAL" && s.StatusCode == "PASS" && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
                if (passStatus != null)
                {
                    finalResultStatusId = passStatus.Id;
                }
            }
        }
        else if (isDieBroken)
        {
            isPass = false;
            correctionRequired = false;
            var brokenStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_TRIAL" && (s.StatusCode == "BROKEN" || s.StatusCode == "FAIL") && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);
            if (brokenStatus != null)
            {
                finalResultStatusId = brokenStatus.Id;
            }
        }

        var exists = await _context.DieTrial
            .AnyAsync(d => d.BranchId == request.Dto.BranchId &&
                           d.TrialNo.ToLower() == request.Dto.TrialNo.Trim().ToLower() &&
                           !d.IsDelete, cancellationToken);
        if (exists)
            return Result<int>.Failure($"Trial No '{request.Dto.TrialNo}' already exists in this branch.");

        var entity = new Domain.Entities.Core.DieTrial
        {
            TrialNo = request.Dto.TrialNo.Trim(),
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            DieId = dieId,
            DiePreparationId = request.Dto.DiePreparationId,
            TechnicalFeasibilityReviewId = request.Dto.TechnicalFeasibilityReviewId > 0 ? request.Dto.TechnicalFeasibilityReviewId : null,
            LocationId = request.Dto.LocationId > 0 ? request.Dto.LocationId : null,
            TrialDate = request.Dto.TrialDate,
            PerformedByUserId = request.Dto.PerformedByUserId,
            ResultStatusId = finalResultStatusId,
            RetestOfDieTrialId = request.Dto.RetestOfDieTrialId > 0 ? request.Dto.RetestOfDieTrialId : null,
            CorrectionRequired = correctionRequired,
            DirectPreparationRequired = directPreparationRequired,
            RemakeRequired = remakeRequired,
            IsDieBroken = isDieBroken,
            HasPass = isPass,
            HasBrock = isDieBroken,
            ReasonCodeId = request.Dto.ReasonCodeId > 0 ? request.Dto.ReasonCodeId : null,
            AttachmentData = request.Dto.AttachmentData,
            Remarks = request.Dto.Remarks,
            IsActive = request.Dto.IsActive,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.UtcNow
        };

        _context.DieTrial.Add(entity);

        await DieTrialWorkflowHelper.ApplyTrialOutcomeAsync(
            _context,
            entity,
            dieId,
            isPass,
            correctionRequired,
            request.Dto.CreatedBy,
            cancellationToken,
            _docNoGenerator);

        if (hasDecision) RecoverDieTrialCommandHandler.Capture(_context, entity);
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.DieTrial,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.DieTrial,
            entity.Id, entity.TrialNo, null, entity.Remarks,
            entity.BranchId, entity.PlantId, entity.CreatedBy,
            isPass ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Approval
                : isDieBroken ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection
                : correctionRequired ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Correction
                : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General,
            cancellationToken);

        return Result<int>.Success(entity.Id);
    }
}
