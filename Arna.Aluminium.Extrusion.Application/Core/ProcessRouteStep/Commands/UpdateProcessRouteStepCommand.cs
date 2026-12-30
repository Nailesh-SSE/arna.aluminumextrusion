using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;

public class UpdateProcessRouteStepCommand : IRequest<Result>
{
    public UpdateProcessRouteStepDto Dto { get; set; } = new();

    public UpdateProcessRouteStepCommand() { }
    public UpdateProcessRouteStepCommand(UpdateProcessRouteStepDto dto) => Dto = dto;
}

public class UpdateProcessRouteStepCommandHandler : IRequestHandler<UpdateProcessRouteStepCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProcessRouteStepCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProcessRouteStepCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProcessRouteStep
            .FirstOrDefaultAsync(s => s.Id == request.Dto.Id && !s.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Route Step not found.");

        var routeExists = await _context.ProcessRouteMaster.AsNoTracking()
            .AnyAsync(r => r.Id == request.Dto.ProcessRouteMasterId && !r.IsDelete, cancellationToken);
        if (!routeExists)
            return Result.Failure("Selected parent process route does not exist.");

        var exists = await _context.ProcessRouteStep
            .AnyAsync(s => s.ProcessRouteMasterId == request.Dto.ProcessRouteMasterId &&
                           s.SequenceNo == request.Dto.SequenceNo &&
                           s.Id != request.Dto.Id &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another step with this sequence number already exists for this route version.");

        entity.ProcessRouteMasterId = request.Dto.ProcessRouteMasterId;
        entity.SequenceNo = request.Dto.SequenceNo;
        entity.ProcessId = request.Dto.ProcessId;
        entity.MachineTypeId = request.Dto.MachineTypeId > 0 ? request.Dto.MachineTypeId : null;
        entity.MachineId = request.Dto.MachineId > 0 ? request.Dto.MachineId : null;
        entity.IsMandatory = request.Dto.IsMandatory;
        entity.IsQualityGate = request.Dto.IsQualityGate;
        entity.QualityPlanCheckpointId = request.Dto.QualityPlanCheckpointId > 0 ? request.Dto.QualityPlanCheckpointId : null;
        entity.IsOutsourced = request.Dto.IsOutsourced;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Route Step updated successfully.");
    }
}
