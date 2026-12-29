using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;

public class CreateProcessRouteMasterCommand : IRequest<Result<int>>
{
    public CreateProcessRouteMasterDto Dto { get; set; } = new();

    public CreateProcessRouteMasterCommand() { }
    public CreateProcessRouteMasterCommand(CreateProcessRouteMasterDto dto) => Dto = dto;
}

public class CreateProcessRouteMasterCommandHandler : IRequestHandler<CreateProcessRouteMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateProcessRouteMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProcessRouteMasterCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate Branch and Plant relationship
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        // 2. Validate Lifecycle Status
        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result<int>.Failure("Selected lifecycle status does not exist.");

        // 3. Validate Version and Dates
        if (request.Dto.VersionNo <= 0)
            return Result<int>.Failure("Version number must be greater than zero.");

        if (request.Dto.EffectiveTo.HasValue && request.Dto.EffectiveTo.Value < request.Dto.EffectiveFrom)
            return Result<int>.Failure("Effective To date must be on or after Effective From date.");

        // 4. Validate PlantId, RouteCode, VersionNo uniqueness
        var exists = await _context.ProcessRouteMaster
            .AnyAsync(r => r.PlantId == request.Dto.PlantId &&
                           r.RouteCode.ToLower() == request.Dto.RouteCode.Trim().ToLower() &&
                           r.VersionNo == request.Dto.VersionNo &&
                           !r.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Route version with this Route Code and Version Number already exists for the selected plant.");

        // 5. Validate Steps (at least 1 step required)
        if (request.Dto.Steps == null || !request.Dto.Steps.Any())
            return Result<int>.Failure("A manufacturing route must contain at least one operation step.");

        var invalidSeq = request.Dto.Steps.Any(s => s.SequenceNo <= 0);
        if (invalidSeq)
            return Result<int>.Failure("All step sequence numbers must be greater than zero.");

        var invalidProcess = request.Dto.Steps.Any(s => s.ProcessId <= 0);
        if (invalidProcess)
            return Result<int>.Failure("Every step must have a valid manufacturing process selected.");

        var duplicateSeq = request.Dto.Steps
            .GroupBy(s => s.SequenceNo)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateSeq.Any())
            return Result<int>.Failure($"Duplicate step sequence number {duplicateSeq.First()} found. Sequence numbers must be unique within a route.");


        var entity = new Domain.Entities.Core.ProcessRouteMaster
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            RouteCode = request.Dto.RouteCode.Trim().ToUpper(),
            RouteName = request.Dto.RouteName.Trim(),
            ProfileId = request.Dto.ProfileId > 0 ? request.Dto.ProfileId : null,
            VersionNo = request.Dto.VersionNo > 0 ? request.Dto.VersionNo : 1,
            EffectiveFrom = request.Dto.EffectiveFrom,
            EffectiveTo = request.Dto.EffectiveTo,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.ProcessRouteMaster.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            if (request.Dto.Steps != null && request.Dto.Steps.Any())
            {
                foreach (var sDto in request.Dto.Steps)
                {
                    var step = new Domain.Entities.Core.ProcessRouteStep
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
                        CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                        UpdatedOn = DateTime.Now
                    };
                    _context.ProcessRouteStep.Add(step);
                }
                await _context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return Result<int>.Success(entity.Id, "Manufacturing Route and operations created successfully.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
