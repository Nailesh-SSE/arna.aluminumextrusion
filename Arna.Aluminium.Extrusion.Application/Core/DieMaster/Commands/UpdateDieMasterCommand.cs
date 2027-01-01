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

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;

public class UpdateDieMasterCommand : IRequest<Result>
{
    public UpdateDieMasterDto Dto { get; set; } = new();

    public UpdateDieMasterCommand() { }
    public UpdateDieMasterCommand(UpdateDieMasterDto dto) => Dto = dto;
}

public class UpdateDieMasterCommandHandler : IRequestHandler<UpdateDieMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public UpdateDieMasterCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateDieMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.DieMaster
            .FirstOrDefaultAsync(d => d.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || d.BranchId == request.Dto.BranchId) && !d.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Die not found.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected plant does not belong to the selected branch.");

        var profile = await _context.ProfileMaster.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.ProfileId && !p.IsDelete, cancellationToken);
        if (profile == null || profile.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected profile does not belong to the selected branch.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result.Failure("Selected status does not exist.");

        if (request.Dto.IsActive && status.StatusCode == "ACTIVE" && (!entity.IsActive || entity.StatusId != status.Id) &&
            await _context.StatusMaster.AnyAsync(s => s.Id == entity.StatusId &&
                (s.StatusCode == "BROKEN" || s.StatusCode == "RETIRED" || s.StatusCode == "CORRECTION" ||
                 s.StatusCode == "WASHING" || s.StatusCode == "REPAIRING" || s.StatusCode == "TRIAL"), cancellationToken))
            return Result.Failure("Finish preparation and qualification before activating this die.");
        if (request.Dto.LocationId.HasValue && request.Dto.LocationId.Value > 0)
        {
            var loc = await _context.WarehouseLocation.AsNoTracking()
                .Where(l => l.Id == request.Dto.LocationId.Value && !l.IsDelete)
                .Select(l => new
                {
                    l.Id,
                    PlantId = _context.Warehouse.Where(w => w.Id == l.WarehouseId && !w.IsDelete).Select(w => w.PlantId).FirstOrDefault(),
                    BranchId = _context.Warehouse.Where(w => w.Id == l.WarehouseId && !w.IsDelete).Select(w => w.BranchId).FirstOrDefault()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (loc == null || loc.PlantId != request.Dto.PlantId)
                return Result.Failure("Selected storage location must belong to a warehouse in the selected plant.");
        }

        if (request.Dto.CavityCount <= 0)
            return Result.Failure("Cavity count must be greater than zero.");

        var exists = await _context.DieMaster
            .AnyAsync(d => d.BranchId == request.Dto.BranchId &&
                           d.DieCode.ToLower() == request.Dto.DieCode.Trim().ToLower() &&
                           d.Id != request.Dto.Id &&
                           !d.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another die with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.PlantId = request.Dto.PlantId;
        entity.DieCode = request.Dto.DieCode.Trim().ToUpper();
        entity.DieName = request.Dto.DieName.Trim();
        entity.ProfileId = request.Dto.ProfileId;
        entity.DieType = request.Dto.DieType?.Trim();
        entity.CavityCount = request.Dto.CavityCount;
        entity.IsCustomDie = request.Dto.IsCustomDie;
        entity.StatusId = request.Dto.StatusId;
        entity.LocationId = request.Dto.LocationId > 0 ? request.Dto.LocationId : null;
        entity.SupplierId = request.Dto.SupplierId > 0 ? request.Dto.SupplierId : null;
        entity.IsQaVerified = request.Dto.IsQaVerified;
        entity.IsActive = request.Dto.IsActive;
        if (!string.IsNullOrWhiteSpace(request.Dto.BreakdownReason))
        {
            entity.BreakdownReason = request.Dto.BreakdownReason.Trim();
        }
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        // Check if status was changed to BROKEN or WASHING -> deactivate die and auto-create DiePreparation
        var newStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);

        bool isBrokenStatus = newStatus != null &&
            (string.Equals(newStatus.StatusCode, "BROKEN", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(newStatus.StatusCode, "BROCK", StringComparison.OrdinalIgnoreCase));

        bool isWashingStatus = newStatus != null &&
            (string.Equals(newStatus.StatusCode, "WASHING", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(newStatus.StatusCode, "CLEANING", StringComparison.OrdinalIgnoreCase));

        if (isBrokenStatus || isWashingStatus)
        {
            entity.IsActive = false;

            var completedPrepStatusIds = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "DIE_PREPARATION" &&
                            (s.StatusCode == "COMPLETED" || s.StatusCode == "APPROVED" || s.StatusCode == "TRIAL_READY") &&
                            !s.IsDelete)
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            bool hasOpenPrep = await _context.DiePreparation.AsNoTracking()
                .AnyAsync(p => p.DieId == entity.Id && !p.IsDelete && !completedPrepStatusIds.Contains(p.StatusId), cancellationToken);

            if (!hasOpenPrep)
            {
                string targetPrepStatusCode = isBrokenStatus ? "BROKEN" : "WASHING";
                var targetPrepStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == "DIE_PREPARATION" &&
                                s.StatusCode == targetPrepStatusCode &&
                                !s.IsDelete &&
                                (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                    .OrderByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.StatusGroup == "DIE_PREPARATION" &&
                                    s.StatusCode == "PENDING" &&
                                    !s.IsDelete &&
                                    (s.BranchId == entity.BranchId || s.BranchId == 1 || s.BranchId == null))
                        .OrderByDescending(s => s.BranchId == entity.BranchId)
                        .FirstOrDefaultAsync(cancellationToken);

                if (targetPrepStatus == null)
                    return Result.Failure($"Status 'DIE_PREPARATION/{targetPrepStatusCode}' is missing in StatusMaster.");

                var matchingBpNo = await _context.DieBluePrints.AsNoTracking()
                    .Where(b => !b.IsDelete && (b.DieId == entity.Id || (entity.ProfileId > 0 && b.ProfileId == entity.ProfileId)))
                    .OrderByDescending(b => b.DieId == entity.Id ? 2 : 1)
                    .ThenByDescending(b => b.Id)
                    .Select(b => b.DevelopmentNo)
                    .FirstOrDefaultAsync(cancellationToken);

                int prepStatusId = targetPrepStatus.Id;
                int effectiveUserId = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                string prepType = isWashingStatus ? "CLEANING" : "REPAIR";
                string workDesc = isWashingStatus
                    ? $"[WASHING IN DIE MASTER]: Caustic washing & cleaning for Die {entity.DieCode}."
                    : $"[BROKEN IN DIE MASTER]: {entity.BreakdownReason ?? $"Die {entity.DieCode} marked as BROKEN in Die Master."}";

                string autoPrepNo = _docNoGenerator != null
                    ? await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "PREP", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken)
                    : $"DP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

                var autoPrep = new Domain.Entities.Core.DiePreparation
                {
                    PreparationNo = autoPrepNo,
                    BranchId = entity.BranchId,
                    PlantId = entity.PlantId,
                    DieId = entity.Id,
                    PreparationType = prepType,
                    ProofReference = matchingBpNo,
                    DieType = entity.DieType,
                    CavityCount = entity.CavityCount,
                    StatusId = prepStatusId,
                    PreparedByUserId = effectiveUserId,
                    StartDate = DateTime.UtcNow,
                    HasReadyForTrial = false,
                    IsBrokenDuringWashing = false,
                    BreakdownReason = isBrokenStatus ? entity.BreakdownReason : null,
                    WorkDescription = workDesc,
                    CreatedBy = effectiveUserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = effectiveUserId,
                    UpdatedOn = DateTime.UtcNow
                };

                _context.DiePreparation.Add(autoPrep);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Die updated successfully.");
    }
}
