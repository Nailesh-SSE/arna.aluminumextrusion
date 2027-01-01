using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;

public record CreateCoolingLogCommand(CreateCoolingLogDto Dto) : IRequest<Result<int>>;

public class CreateCoolingLogCommandHandler : IRequestHandler<CreateCoolingLogCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateCoolingLogCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateCoolingLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionOperationId <= 0 || dto.ExtrusionRunId <= 0 || dto.OperatorUserId <= 0)
            return Result<int>.Failure("Branch, Plant, Operation, Extrusion Run, and Operator are required.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateCoolingAgainstExtrusionAsync(_context, dto.ExtrusionRunId, dto.ExtrusionRunItemId, dto.StartTime, dto.EndTime, dto.CooledWeight, null, cancellationToken);
        if (!seqCheck.IsSuccess) return Result<int>.Failure(seqCheck.Message);

        var finalCheck = await OperationSyncHelper.ValidateFinalConfirmationAsync(_context, dto.ProductionOperationId, dto.IsFinalConfirmation, dto.AllowShortageClosure, dto.ShortageClosureReason, null, cancellationToken);
        if (!finalCheck.IsSuccess) return Result<int>.Failure(finalCheck.Message);

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.CoolingLog
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ProductionOperationId = dto.ProductionOperationId,
            ExtrusionRunId = dto.ExtrusionRunId,
            ExtrusionRunItemId = dto.ExtrusionRunItemId,
            MachineId = dto.MachineId > 0 ? dto.MachineId : null,
            OperatorUserId = dto.OperatorUserId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            CoolingMethod = dto.CoolingMethod?.Trim(),
            InputTemperature = dto.InputTemperature,
            OutputTemperature = dto.OutputTemperature,
            CoolingMedium = dto.CoolingMedium?.Trim(),
            Remarks = dto.Remarks?.Trim(),
            TargetCoolingExitTemperature = dto.TargetCoolingExitTemperature,
            TargetCoolingRate = dto.TargetCoolingRate,
            ActualCoolingRate = dto.ActualCoolingRate,
            FlowRate = dto.FlowRate,
            CooledWeight = dto.CooledWeight,
            IsFinalConfirmation = dto.IsFinalConfirmation,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.CoolingLog.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.CoolingLog,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.CoolingLog,
            entity.Id, $"COOL-#{entity.Id}", null, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);
        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, entity.MachineId, entity.StartTime, entity.EndTime, null, entity.EndTime.HasValue, dto.AllowShortageClosure, dto.ShortageClosureReason),
            cancellationToken);
        if (entity.EndTime.HasValue || dto.IsFinalConfirmation)
        {
            await StageAutoGenerationHelper.TryGeneratePendingStretchingLogAsync(_context, entity.ExtrusionRunId, userId, cancellationToken);
            await StageAutoGenerationHelper.TryGeneratePendingCoolingLogAsync(_context, entity.ExtrusionRunId, userId, cancellationToken);
        }
        return Result<int>.Success(entity.Id, "Cooling log created successfully.");
    }
}
