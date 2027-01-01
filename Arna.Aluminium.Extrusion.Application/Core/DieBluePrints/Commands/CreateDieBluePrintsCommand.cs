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

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;

public class CreateDieBluePrintsCommand : IRequest<Result<int>>
{
    public CreateDieBluePrintsDto Dto { get; set; } = new();

    public CreateDieBluePrintsCommand() { }
    public CreateDieBluePrintsCommand(CreateDieBluePrintsDto dto) => Dto = dto;
}

public class CreateDieBluePrintsCommandHandler : IRequestHandler<CreateDieBluePrintsCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateDieBluePrintsCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateDieBluePrintsCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var profile = await _context.ProfileMaster.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.ProfileId && !p.IsDelete, cancellationToken);
        if (profile == null || profile.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected profile does not belong to the selected branch.");

        if (request.Dto.TechnicalFeasibilityReviewId.HasValue && request.Dto.TechnicalFeasibilityReviewId.Value > 0)
        {
            var tfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Dto.TechnicalFeasibilityReviewId.Value && !t.IsDelete, cancellationToken);
            if (tfr == null || tfr.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected technical review does not belong to the selected branch.");
        }

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.RequestedByUserId && !u.IsDelete, cancellationToken);
        if (user == null)
            return Result<int>.Failure("Requesting user does not exist.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result<int>.Failure("Selected status does not exist.");

        if (request.Dto.DieId.HasValue && request.Dto.DieId.Value > 0)
        {
            var die = await _context.DieMaster.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == request.Dto.DieId.Value && !d.IsDelete, cancellationToken);
            if (die == null || die.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected die does not belong to the selected branch.");
        }

        var exists = await _context.DieBluePrints
            .AnyAsync(d => d.BranchId == request.Dto.BranchId &&
                           d.DevelopmentNo.ToLower() == request.Dto.DevelopmentNo.Trim().ToLower() &&
                           !d.IsDelete, cancellationToken);
        if (exists)
            return Result<int>.Failure($"Development No '{request.Dto.DevelopmentNo}' already exists in this branch.");

        int finalStatusId = request.Dto.StatusId;
        if (!request.Dto.IsActive && request.Dto.HasReadyForPreparation)
            return Result<int>.Failure("Activate the blueprint before releasing preparation.");
        if (request.Dto.HasReadyForPreparation)
        {
            var completedStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "DIE_DEVELOPMENT" && (s.StatusCode == "COMPLETED" || s.StatusCode == "APPROVED")
                         && !s.IsDelete && (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null))
                .OrderByDescending(s => s.StatusCode == "COMPLETED")
                .ThenByDescending(s => s.BranchId == request.Dto.BranchId)
                .FirstOrDefaultAsync(cancellationToken);
            if (completedStatus != null)
            {
                finalStatusId = completedStatus.Id;
                status = completedStatus;
            }
        }

        var entity = new Domain.Entities.Core.DieBluePrints
        {
            DevelopmentNo = request.Dto.DevelopmentNo.Trim(),
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            DieBluePrintsImage = request.Dto.DieBluePrintsImage,
            DieBluePrintsDocument = request.Dto.DieBluePrintsDocument,
            TechnicalFeasibilityReviewId = request.Dto.TechnicalFeasibilityReviewId ?? 0,
            ProfileId = request.Dto.ProfileId,
            DieId = request.Dto.DieId > 0 ? request.Dto.DieId : null,
            DevelopmentType = request.Dto.DevelopmentType.Trim().ToUpper(),
            RequestedByUserId = request.Dto.RequestedByUserId,
            StatusId = finalStatusId,
            RequiredDate = request.Dto.RequiredDate,
            Remarks = request.Dto.Remarks,
            RequestedCorrection = request.Dto.RequestedCorrection,
            HasReadyForPreparation = request.Dto.HasReadyForPreparation,
            IsActive = request.Dto.IsActive,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.UtcNow
        };

        _context.DieBluePrints.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.DieBluePrints,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.DieBluePrints,
            entity.Id, entity.DevelopmentNo, null, entity.Remarks,
            entity.BranchId, entity.PlantId, entity.CreatedBy,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        // D-Auto-1: Inherit DieId from TechnicalFeasibilityReview if explicitly linked there and none selected.
        int? resolvedDieId = entity.DieId.HasValue && entity.DieId.Value > 0 ? entity.DieId : null;
        if (!resolvedDieId.HasValue && entity.TechnicalFeasibilityReviewId > 0)
        {
            var linkedTfr = await _context.TechnicalFeasibilityReview.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == entity.TechnicalFeasibilityReviewId && !t.IsDelete, cancellationToken);
            if (linkedTfr?.RequiredDieId is int explicitDieId && explicitDieId > 0)
            {
                resolvedDieId = explicitDieId;
                entity.DieId = explicitDieId;
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        // Automated Workflow: When Blueprint is COMPLETED or APPROVED (or HasReadyForPreparation), auto-create DiePreparation in PENDING status if no OPEN preparation exists (D-Auto-2)
        bool isCompletedOrApproved = entity.HasReadyForPreparation ||
                                     string.Equals(status.StatusCode, "COMPLETED", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(status.StatusCode, "APPROVED", StringComparison.OrdinalIgnoreCase);

        if (isCompletedOrApproved && entity.HasReadyForPreparation)
        {
            if (!resolvedDieId.HasValue)
            {
                var profileMaster = await _context.ProfileMaster.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == entity.ProfileId && !p.IsDelete, cancellationToken);
                string profileCode = profileMaster?.ProfileCode ?? $"PROF-{entity.ProfileId}";
                string newDieCode;
                if (_docNoGenerator != null)
                {
                    newDieCode = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, $"DIE-{profileCode}", "GEN", 3, cancellationToken);
                }
                else
                {
                    var dieCount = await _context.DieMaster.CountAsync(d => d.BranchId == entity.BranchId, cancellationToken);
                    newDieCode = $"DIE-{profileCode}-{dieCount + 1:D3}";
                }

                var trialStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE" && s.StatusCode == "TRIAL" && !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);

                var newDie = new Domain.Entities.Core.DieMaster
                {
                    BranchId = entity.BranchId,
                    PlantId = entity.PlantId,
                    DieCode = newDieCode,
                    DieName = $"Extrusion Tooling for Blueprint {entity.DevelopmentNo} ({profileCode})",
                    ProfileId = entity.ProfileId,
                    CavityCount = 1,
                    StatusId = trialStatus?.Id ?? 13,
                    IsQaVerified = false,
                    IsActive = false,
                    CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                    UpdatedOn = DateTime.UtcNow
                };
                _context.DieMaster.Add(newDie);
                await _context.SaveChangesAsync(cancellationToken);

                resolvedDieId = newDie.Id;
                entity.DieId = newDie.Id;
                await _context.SaveChangesAsync(cancellationToken);
            }

            var closedPrepStatusIds = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "DIE_PREPARATION" && (s.StatusCode == "COMPLETED" || s.StatusCode == "TRIAL_READY" || s.StatusCode == "CANCELLED" || s.StatusCode == "UNDER_CORRECTION") && !s.IsDelete)
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            var existingOpenPrep = await _context.DiePreparation.AsNoTracking()
                .Where(dp => dp.BranchId == entity.BranchId
                          && (dp.ProofReference == entity.DevelopmentNo || (resolvedDieId.HasValue && dp.DieId == resolvedDieId.Value))
                          && !dp.IsDelete
                          && !closedPrepStatusIds.Contains(dp.StatusId))
                .AnyAsync(cancellationToken);

            if (!existingOpenPrep)
            {
                string prepNo;
                if (_docNoGenerator != null)
                {
                    prepNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
                }
                else
                {
                    var prepCount = await _context.DiePreparation.CountAsync(p => p.BranchId == entity.BranchId, cancellationToken);
                    prepNo = $"PREP-{DateTime.UtcNow:yyyyMM}-{prepCount + 1:D4}";
                }

                var prepStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "DIE_PREPARATION" &&
                                             s.StatusCode == "PENDING" &&
                                             !s.IsDelete && (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken);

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
                    StatusId = prepStatus?.Id ?? 1,
                    HasReadyForTrial = false,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                    UpdatedOn = DateTime.UtcNow
                };

                _context.DiePreparation.Add(newPrep);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        return Result<int>.Success(entity.Id);
    }
}