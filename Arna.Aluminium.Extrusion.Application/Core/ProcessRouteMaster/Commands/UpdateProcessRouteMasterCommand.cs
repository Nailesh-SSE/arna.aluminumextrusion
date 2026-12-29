using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;

public class UpdateProcessRouteMasterCommand : IRequest<Result>
{
    public UpdateProcessRouteMasterDto Dto { get; set; } = new();

    public UpdateProcessRouteMasterCommand() { }
    public UpdateProcessRouteMasterCommand(UpdateProcessRouteMasterDto dto) => Dto = dto;
}

public class UpdateProcessRouteMasterCommandHandler : IRequestHandler<UpdateProcessRouteMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProcessRouteMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProcessRouteMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProcessRouteMaster
            .FirstOrDefaultAsync(r => r.Id == request.Dto.Id && !r.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Process Route not found.");

        // 1. Validate Branch and Plant relationship
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected plant does not belong to the selected branch.");

        // 2. Validate Lifecycle Status
        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result.Failure("Selected lifecycle status does not exist.");

        // 3. Validate Version and Dates
        if (request.Dto.VersionNo <= 0)
            return Result.Failure("Version number must be greater than zero.");

        if (request.Dto.EffectiveTo.HasValue && request.Dto.EffectiveTo.Value < request.Dto.EffectiveFrom)
            return Result.Failure("Effective To date must be on or after Effective From date.");

        // 4. Validate PlantId, RouteCode, VersionNo uniqueness
        var exists = await _context.ProcessRouteMaster
            .AnyAsync(r => r.PlantId == request.Dto.PlantId &&
                           r.RouteCode.ToLower() == request.Dto.RouteCode.Trim().ToLower() &&
                           r.VersionNo == request.Dto.VersionNo &&
                           r.Id != request.Dto.Id &&
                           !r.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Route version with this code and version number already exists for the selected plant.");

        // 5. Validate Steps (at least 1 step required)
        if (request.Dto.Steps == null || !request.Dto.Steps.Any())
            return Result.Failure("A manufacturing route must contain at least one operation step.");

        var invalidSeq = request.Dto.Steps.Any(s => s.SequenceNo <= 0);
        if (invalidSeq)
            return Result.Failure("All step sequence numbers must be greater than zero.");

        var invalidProcess = request.Dto.Steps.Any(s => s.ProcessId <= 0);
        if (invalidProcess)
            return Result.Failure("Every step must have a valid manufacturing process selected.");

        var duplicateSeq = request.Dto.Steps
            .GroupBy(s => s.SequenceNo)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateSeq.Any())
            return Result.Failure($"Duplicate step sequence number {duplicateSeq.First()} found. Sequence numbers must be unique within a route.");


        entity.BranchId = request.Dto.BranchId;
        entity.PlantId = request.Dto.PlantId;
        entity.RouteCode = request.Dto.RouteCode.Trim().ToUpper();
        entity.RouteName = request.Dto.RouteName.Trim();
        entity.ProfileId = request.Dto.ProfileId > 0 ? request.Dto.ProfileId : null;
        entity.VersionNo = request.Dto.VersionNo > 0 ? request.Dto.VersionNo : 1;
        entity.EffectiveFrom = request.Dto.EffectiveFrom;
        entity.EffectiveTo = request.Dto.EffectiveTo;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var existingSteps = await _context.ProcessRouteStep
                .Where(s => s.ProcessRouteMasterId == entity.Id && !s.IsDelete)
                .ToListAsync(cancellationToken);

            var submittedSteps = request.Dto.Steps ?? new List<UpdateProcessRouteStepDto>();
            var submittedIds = submittedSteps.Where(s => s.Id > 0).Select(s => s.Id).ToHashSet();

            // Soft-delete removed steps
            foreach (var existing in existingSteps)
            {
                if (!submittedIds.Contains(existing.Id))
                {
                    existing.IsDelete = true;
                    existing.IsActive = false;
                    existing.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                    existing.UpdatedOn = DateTime.Now;
                }
            }

            // Upsert submitted steps
            foreach (var sDto in submittedSteps)
            {
                if (sDto.Id > 0)
                {
                    var existing = existingSteps.FirstOrDefault(s => s.Id == sDto.Id);
                    if (existing != null)
                    {
                        existing.SequenceNo = sDto.SequenceNo;
                        existing.ProcessId = sDto.ProcessId;
                        existing.MachineTypeId = sDto.MachineTypeId > 0 ? sDto.MachineTypeId : null;
                        existing.MachineId = sDto.MachineId > 0 ? sDto.MachineId : null;
                        existing.IsMandatory = sDto.IsMandatory;
                        existing.IsQualityGate = sDto.IsQualityGate;
                        existing.QualityPlanCheckpointId = sDto.QualityPlanCheckpointId > 0 ? sDto.QualityPlanCheckpointId : null;
                        existing.IsOutsourced = sDto.IsOutsourced;
                        existing.IsActive = sDto.IsActive;
                        existing.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                        existing.UpdatedOn = DateTime.Now;
                    }
                }
                else
                {
                    var newStep = new Domain.Entities.Core.ProcessRouteStep
                    {
                        ProcessRouteMasterId = entity.Id,
                        SequenceNo = sDto.SequenceNo,
                        ProcessId = sDto.ProcessId,
                        MachineTypeId = sDto.MachineTypeId > 0 ? sDto.MachineTypeId : null,
                        MachineId = sDto.MachineId > 0 ? sDto.MachineId : null,
                        IsMandatory = sDto.IsMandatory,
                        IsQualityGate = sDto.IsQualityGate,
                        QualityPlanCheckpointId = sDto.QualityPlanCheckpointId > 0 ? sDto.QualityPlanCheckpointId : null,
                        IsOutsourced = sDto.IsOutsourced,
                        IsActive = sDto.IsActive,
                        IsDelete = false,
                        CreatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                        UpdatedOn = DateTime.Now
                    };
                    _context.ProcessRouteStep.Add(newStep);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success("Manufacturing Route and operations updated successfully.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
