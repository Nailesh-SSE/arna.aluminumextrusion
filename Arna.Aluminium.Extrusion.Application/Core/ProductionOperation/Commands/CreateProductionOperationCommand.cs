using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public record CreateProductionOperationCommand(CreateProductionOperationDto Dto) : IRequest<Result<int>>;

public class CreateProductionOperationCommandHandler : IRequestHandler<CreateProductionOperationCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateProductionOperationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProductionOperationCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionOrderItemId <= 0 || dto.ProcessRouteStepId <= 0 || dto.ProcessId <= 0 || dto.StatusId <= 0)
            return Result<int>.Failure("Branch, Plant, Production Order Item, Route Step, Process, and Status are required.");

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.ProductionOperation
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ProductionOrderItemId = dto.ProductionOrderItemId,
            ProcessRouteStepId = dto.ProcessRouteStepId,
            SequenceNo = dto.SequenceNo,
            ProcessId = dto.ProcessId,
            MachineId = dto.MachineId > 0 ? dto.MachineId : null,
            StatusId = dto.StatusId,
            PlannedStart = dto.PlannedStart,
            PlannedEnd = dto.PlannedEnd,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.ProductionOperation.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var op in dto.Operators)
        {
            if (op.UserId <= 0) continue;
            _context.ProductionOperationOperator.Add(new ProductionOperationOperator
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                ProductionOperationId = entity.Id,
                UserId = op.UserId,
                RoleType = string.IsNullOrWhiteSpace(op.RoleType) ? "PRIMARY_OPERATOR" : op.RoleType.Trim(),
                StartTime = op.StartTime,
                EndTime = op.EndTime,
                IsActive = op.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (dto.Operators.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Production operation created successfully.");
    }
}
