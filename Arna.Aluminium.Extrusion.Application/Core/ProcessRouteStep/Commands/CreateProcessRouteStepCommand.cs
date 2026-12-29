using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;

public class CreateProcessRouteStepCommand : IRequest<Result<int>>
{
    public CreateProcessRouteStepDto Dto { get; set; } = new();

    public CreateProcessRouteStepCommand() { }
    public CreateProcessRouteStepCommand(CreateProcessRouteStepDto dto) => Dto = dto;
}

public class CreateProcessRouteStepCommandHandler : IRequestHandler<CreateProcessRouteStepCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateProcessRouteStepCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProcessRouteStepCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.ProcessRouteStep
            .AnyAsync(s => s.ProcessRouteMasterId == request.Dto.ProcessRouteMasterId &&
                           s.SequenceNo == request.Dto.SequenceNo &&
                           !s.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A step with this sequence number already exists for this route version.");

        var entity = new Domain.Entities.Core.ProcessRouteStep
        {
            ProcessRouteMasterId = request.Dto.ProcessRouteMasterId,
            SequenceNo = request.Dto.SequenceNo,
            ProcessId = request.Dto.ProcessId,
            MachineTypeId = request.Dto.MachineTypeId > 0 ? request.Dto.MachineTypeId : null,
            MachineId = request.Dto.MachineId > 0 ? request.Dto.MachineId : null,
            IsMandatory = request.Dto.IsMandatory,
            IsQualityGate = request.Dto.IsQualityGate,
            QualityPlanCheckpointId = request.Dto.QualityPlanCheckpointId > 0 ? request.Dto.QualityPlanCheckpointId : null,
            IsOutsourced = request.Dto.IsOutsourced,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.ProcessRouteStep.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Route step added successfully.");
    }
}
