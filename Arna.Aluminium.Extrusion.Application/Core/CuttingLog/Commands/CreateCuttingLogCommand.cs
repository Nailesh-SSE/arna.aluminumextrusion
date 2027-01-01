using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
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

namespace Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Commands;

public record CreateCuttingLogCommand(CreateCuttingLogDto Dto) : IRequest<Result<int>>;

public class CreateCuttingLogCommandHandler : IRequestHandler<CreateCuttingLogCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateCuttingLogCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateCuttingLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionOperationId <= 0 || dto.MachineId <= 0)
            return Result<int>.Failure("Branch, Plant, Operation, and Machine are required.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateCuttingAgainstBatchesAsync(_context, dto.Items, dto.StartTime, dto.EndTime, null, cancellationToken);
        if (!seqCheck.IsSuccess) return Result<int>.Failure(seqCheck.Message);

        var batchIds = dto.Items.Where(i => i.ProductionBatchId > 0).Select(i => i.ProductionBatchId).Distinct().ToList();
        if (batchIds.Count > 0)
        {
            var batches = await _context.ProductionBatch.AsNoTracking()
                .Where(b => batchIds.Contains(b.Id) && !b.IsDelete)
                .Select(b => new { b.Id, b.BatchNo, b.StatusId })
                .ToListAsync(cancellationToken);

            if (batches.Count != batchIds.Count)
                return Result<int>.Failure("One or more selected Production Batches were not found.");

            var statusIds = batches.Select(b => b.StatusId).Distinct().ToList();
            var statusMap = await _context.StatusMaster.AsNoTracking()
                .Where(s => statusIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => new { s.StatusCode, s.StatusName }, cancellationToken);

            foreach (var b in batches)
            {
                var st = statusMap.TryGetValue(b.StatusId, out var s) ? s : null;
                if (st?.StatusCode is not ("WIP" or "RELEASED"))
                    return Result<int>.Failure($"Production Batch '{b.BatchNo}' is in '{st?.StatusName ?? "Unknown"}' status and is not eligible for cutting (only WIP or Released batches can be cut).");
            }
        }

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.CuttingLog
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ProductionOperationId = dto.ProductionOperationId,
            MachineId = dto.MachineId,
            OperatorUserId = dto.OperatorUserId > 0 ? dto.OperatorUserId : userId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            RequiredLengthMm = dto.RequiredLengthMm,
            IsFinalConfirmation = dto.IsFinalConfirmation,
            Remarks = dto.Remarks?.Trim(),
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.CuttingLog.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.CuttingLog,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.CuttingLog,
            entity.Id, $"CUT-#{entity.Id}", null, entity.Remarks,
            entity.BranchId, entity.PlantId, userId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        foreach (var it in dto.Items.Where(i => i.ProductionBatchId > 0))
        {
            _context.CuttingLogItem.Add(new CuttingLogItem
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                CuttingLogId = entity.Id,
                ProductionBatchId = it.ProductionBatchId,
                InputWeight = it.InputWeight,
                OutputLengthMm = it.OutputLengthMm,
                OutputWeight = it.OutputWeight,
                NoOfPieces = it.NoOfPieces > 0 ? it.NoOfPieces : 1,
                Remarks = it.Remarks?.Trim(),
                IsActive = it.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (dto.Items.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);

        await OperationSyncHelper.SyncOperationAndJobCardAsync(
            _context,
            new OperationSyncRequest(entity.ProductionOperationId, dto.IsFinalConfirmation, userId, entity.MachineId, entity.StartTime, entity.EndTime, null, entity.EndTime.HasValue),
            cancellationToken);

        if (entity.EndTime.HasValue || dto.IsFinalConfirmation)
        {
            await StageAutoGenerationHelper.TryGeneratePendingCuttingLogAsync(_context, entity.ProductionOperationId, userId, cancellationToken);
            await StageAutoGenerationHelper.TryGeneratePendingOutputAsync(_context, entity.ProductionOperationId, userId, cancellationToken);
        }

        return Result<int>.Success(entity.Id, "Cutting log created successfully.");
    }
}
