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

namespace Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Commands;

public record CreateExtrusionRunCommand(CreateExtrusionRunDto Dto) : IRequest<Result<int>>;

public class CreateExtrusionRunCommandHandler : IRequestHandler<CreateExtrusionRunCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;
    public CreateExtrusionRunCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateExtrusionRunCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || string.IsNullOrWhiteSpace(dto.RunNo) || dto.PressMachineId <= 0 || dto.DieId <= 0 || dto.StatusId <= 0 || dto.ProductionOperationId <= 0)
            return Result<int>.Failure("Branch, Plant, Run No, Press Machine, Die, Operation, and Status are required.");

        string runNo = dto.RunNo.Trim().ToUpper();
        bool exists = await _context.ExtrusionRun.AnyAsync(r => r.BranchId == dto.BranchId && r.RunNo.ToUpper() == runNo && !r.IsDelete, cancellationToken);
        if (exists) return Result<int>.Failure($"Extrusion Run '{runNo}' already exists.");

        if (dto.Items.GroupBy(i => i.SequenceNo).Any(g => g.Count() > 1))
            return Result<int>.Failure("Sequence numbers within an Extrusion Run must be unique.");

        var dieInfo = await _context.DieMaster.AsNoTracking()
            .Where(d => d.Id == dto.DieId && !d.IsDelete)
            .GroupJoin(_context.StatusMaster.AsNoTracking(), d => d.StatusId, s => s.Id, (d, sj) => new { d, sj })
            .SelectMany(x => x.sj.DefaultIfEmpty(), (x, s) => new { x.d.DieCode, x.d.IsActive, StatusCode = s != null ? s.StatusCode : null, StatusName = s != null ? s.StatusName : null })
            .FirstOrDefaultAsync(cancellationToken);
        if (dieInfo == null)
            return Result<int>.Failure("Selected Die was not found.");
        if (!dieInfo.IsActive || dieInfo.StatusCode is "UNDER_WASHING" or "WASHING" or "BROKEN" or "SCRAPPED" or "FAIL")
            return Result<int>.Failure($"Die '{dieInfo.DieCode}' is currently unavailable ({dieInfo.StatusName ?? "Inactive"}). Cannot start Extrusion Run.");

        var seqCheck = await ProductionExecutionDateHelper.ValidateExtrusionAgainstHeatingAsync(_context, dto.Items, null, cancellationToken);
        if (!seqCheck.IsSuccess) return Result<int>.Failure(seqCheck.Message);

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.ExtrusionRun
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            RunNo = runNo,
            PressMachineId = dto.PressMachineId,
            DieId = dto.DieId,
            OperatorUserId = dto.OperatorUserId > 0 ? dto.OperatorUserId : null,
            SupervisorUserId = dto.SupervisorUserId > 0 ? dto.SupervisorUserId : null,
            StatusId = dto.StatusId,
            ProductionOperationId = dto.ProductionOperationId,
            PressBilletDiameter = dto.PressBilletDiameter,
            BilletLengthMm = dto.BilletLengthMm,
            PressExitTemperature = dto.PressExitTemperature,
            IsFinalConfirmation = dto.IsFinalConfirmation,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.ExtrusionRun.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var it in dto.Items.Where(i => i.BilletHeatingChargeItemId > 0))
        {
            _context.ExtrusionRunItem.Add(new ExtrusionRunItem
            {
                ExtrusionRunId = entity.Id,
                BilletHeatingChargeItemId = it.BilletHeatingChargeItemId,
                SequenceNo = it.SequenceNo > 0 ? it.SequenceNo : 1,
                InputWeight = it.InputWeight,
                OutputWeight = it.OutputWeight,
                ButtScrapWeight = it.ButtScrapWeight,
                StatusId = it.StatusId > 0 ? it.StatusId : entity.StatusId,
                StartTime = it.StartTime,
                EndTime = it.EndTime,
                Remarks = it.Remarks?.Trim(),
                IsActive = it.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        foreach (var prm in dto.Parameters.Where(p => !string.IsNullOrWhiteSpace(p.ParameterCode) && p.UomId > 0))
        {
            _context.ExtrusionRunParameter.Add(new ExtrusionRunParameter
            {
                BranchId = entity.BranchId,
                PlantId = entity.PlantId,
                ExtrusionRunId = entity.Id,
                UomId = prm.UomId,
                ParameterCode = prm.ParameterCode.Trim().ToUpper(),
                TargetValue = prm.TargetValue,
                ActualValue = prm.ActualValue,
                RecordedOn = prm.RecordedOn == default ? DateTime.UtcNow : prm.RecordedOn,
                RecordedByUserId = prm.RecordedByUserId > 0 ? prm.RecordedByUserId : userId,
                IsActive = prm.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = userId,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (dto.Items.Count > 0 || dto.Parameters.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);

        var runStatusCode = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (runStatusCode != "CANCELLED")
        {
            var minStart = dto.Items.Where(i => i.StartTime.HasValue).Select(i => i.StartTime).Min();
            var maxEnd = dto.Items.Where(i => i.EndTime.HasValue).Select(i => i.EndTime).Max();
            bool anyItemEnded = dto.Items.Any(i => i.EndTime.HasValue);
            await OperationSyncHelper.SyncOperationAndJobCardAsync(
                _context,
                new OperationSyncRequest(
                    entity.ProductionOperationId,
                    dto.IsFinalConfirmation || runStatusCode == "COMPLETED",
                    userId,
                    entity.PressMachineId,
                    minStart,
                    maxEnd,
                    entity.SupervisorUserId,
                    anyItemEnded),
                cancellationToken);

            if (runStatusCode == "COMPLETED" || dto.IsFinalConfirmation)
            {
                await StageAutoGenerationHelper.TryGeneratePendingCoolingLogAsync(_context, entity.Id, userId, cancellationToken);
                var poId = await _context.ProductionOperation.AsNoTracking()
                    .Join(_context.ProductionOrderItem.AsNoTracking(), o => o.ProductionOrderItemId, i => i.Id, (o, i) => new { o.Id, i.ProductionOrderId })
                    .Where(x => x.Id == entity.ProductionOperationId)
                    .Select(x => x.ProductionOrderId)
                    .FirstOrDefaultAsync(cancellationToken);
                if (poId > 0)
                    await StageAutoGenerationHelper.TryGeneratePendingExtrusionRunAsync(_context, poId, userId, cancellationToken, _docNoGenerator);
            }
        }

        return Result<int>.Success(entity.Id, "Extrusion run created successfully.");
    }
}
