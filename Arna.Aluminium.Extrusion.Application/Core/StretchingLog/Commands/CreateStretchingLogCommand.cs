using Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Commands;

public record CreateStretchingLogCommand(CreateStretchingLogDto Dto) : IRequest<Result<int>>;

public class CreateStretchingLogCommandHandler : IRequestHandler<CreateStretchingLogCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateStretchingLogCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateStretchingLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ExtrusionRunId <= 0 || dto.MachineId <= 0 || dto.ProductionOperationId <= 0 || dto.OperatorUserId <= 0)
            return Result<int>.Failure("Branch, Plant, Extrusion Run, Machine, Operation, and Operator are required.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateStretchingAgainstCoolingAsync(_context, dto.ExtrusionRunId, dto.StartTime, dto.EndTime, dto.InputWeight, null, cancellationToken);
        if (!seqCheck.IsSuccess) return Result<int>.Failure(seqCheck.Message);

        var finalCheck = await OperationSyncHelper.ValidateFinalConfirmationAsync(_context, dto.ProductionOperationId, dto.IsFinalConfirmation, dto.AllowShortageClosure, dto.ShortageClosureReason, null, cancellationToken);
        if (!finalCheck.IsSuccess) return Result<int>.Failure(finalCheck.Message);
        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.StretchingLog
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ExtrusionRunId = dto.ExtrusionRunId,
            MachineId = dto.MachineId,
            ProductionOperationId = dto.ProductionOperationId,
            OperatorUserId = dto.OperatorUserId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            InputLengthMm = dto.InputLengthMm,
            OutputLengthMm = dto.OutputLengthMm,
            StretchPercent = dto.StretchPercent,
            InputWeight = dto.InputWeight,
            OutputWeight = dto.OutputWeight,
            IsFinalConfirmation = dto.IsFinalConfirmation,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.StretchingLog.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        if (entity.EndTime.HasValue)
            await ProductionBatchAutoHelper.EnsureWipBatchForOperationAsync(_context, entity.ProductionOperationId, entity.OutputWeight, userId, cancellationToken);

        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, entity.MachineId, entity.StartTime, entity.EndTime, null, entity.EndTime.HasValue, dto.AllowShortageClosure, dto.ShortageClosureReason),
            cancellationToken);

        if (entity.EndTime.HasValue || dto.IsFinalConfirmation)
        {
            await StageAutoGenerationHelper.TryGeneratePendingCuttingLogAsync(_context, entity.ProductionOperationId, userId, cancellationToken);
            await StageAutoGenerationHelper.TryGeneratePendingStretchingLogAsync(_context, entity.ExtrusionRunId, userId, cancellationToken);
        }

        return Result<int>.Success(entity.Id, "Stretching log created successfully.");
    }
}
