using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class UpdateMaterialRequestCommand : IRequest<Result>
{
    public UpdateMaterialRequestDto Dto { get; set; } = new();

    public UpdateMaterialRequestCommand() { }
    public UpdateMaterialRequestCommand(UpdateMaterialRequestDto dto) => Dto = dto;
}

public class UpdateMaterialRequestCommandHandler : IRequestHandler<UpdateMaterialRequestCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IMaterialWorkflowService? _materialWorkflow;

    public UpdateMaterialRequestCommandHandler(
        IApplicationDbContext context,
        IWorkflowGuardService? guardService = null,
        IMaterialWorkflowService? materialWorkflow = null)
    {
        _context = context;
        _guardService = guardService;
        _materialWorkflow = materialWorkflow;
    }

    public async Task<Result> Handle(UpdateMaterialRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MaterialRequest
            .FirstOrDefaultAsync(m => m.Id == request.Dto.Id && !m.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Material request not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetMaterialRequestCapabilityAsync(entity.Id, cancellationToken);
            if (!cap.CanEdit)
                return Result.Failure(cap.ActionLockReason ?? $"Cannot edit Material Request '{entity.RequestNo}' because downstream Material Issue is no longer Pending.");
        }

        bool wasActive = entity.IsActive;

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId && !s.IsDelete)
            .Select(s => new { s.StatusCode, s.StatusName })
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus?.StatusCode is "APPROVED" or "COMPLETED" or "ISSUED" or "CANCELLED")
            return Result.Failure($"Cannot edit Material Request '{entity.RequestNo}' because its status is '{currentStatus.StatusName}'.");

        var exists = await _context.MaterialRequest
            .AnyAsync(m => m.Id != request.Dto.Id &&
                           m.BranchId == request.Dto.BranchId &&
                           m.PlantId == request.Dto.PlantId &&
                           m.RequestNo.ToLower() == request.Dto.RequestNo.Trim().ToLower() &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another material request with this number already exists.");

        if (request.Dto.StatusId != entity.StatusId)
        {
            var targetStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == request.Dto.StatusId && !s.IsDelete)
                .Select(s => new { s.StatusCode, s.StatusName })
                .FirstOrDefaultAsync(cancellationToken);
            if (targetStatus?.StatusCode is "APPROVED" or "COMPLETED" or "ISSUED" or "CANCELLED")
                return Result.Failure($"Material Request status cannot be manually changed to '{targetStatus.StatusName}'. Use Material Reservation, Approve, or Material Issue actions.");
        }

        var previousRemark = entity.Remarks;
        entity.BranchId = request.Dto.BranchId;
        entity.PlantId = request.Dto.PlantId;
        entity.RequestNo = request.Dto.RequestNo.Trim().ToUpper();
        entity.ProductionOrderId = request.Dto.ProductionOrderId > 0 ? request.Dto.ProductionOrderId : null;
        entity.RequestedByUserId = request.Dto.RequestedByUserId > 0 ? request.Dto.RequestedByUserId : entity.RequestedByUserId;
        entity.RequestDate = request.Dto.RequestDate;
        entity.StatusId = request.Dto.StatusId;
        entity.Remarks = request.Dto.Remarks?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        if (wasActive && !request.Dto.IsActive && _materialWorkflow != null)
        {
            await _materialWorkflow.ReleaseReservationsOnDeactivateAsync(null, entity.Id, request.Dto.UpdatedBy, cancellationToken);
        }

        var existingItems = await _context.MaterialRequestItem
            .Where(i => i.MaterialRequestId == entity.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        int maxLineNo = existingItems.Any() ? existingItems.Max(i => i.LineNo) : 0;

        foreach (var itemDto in request.Dto.Items)
        {
            if (itemDto.Id > 0)
            {
                var existing = existingItems.FirstOrDefault(i => i.Id == itemDto.Id);
                if (existing != null)
                {
                    if (itemDto.IsDelete)
                    {
                        existing.IsDelete = true;
                        existing.IsActive = false;
                    }
                    else
                    {
                        existing.ProductionOrderItemId = itemDto.ProductionOrderItemId > 0 ? itemDto.ProductionOrderItemId : null;
                        existing.BillOfMaterialItemId = itemDto.BillOfMaterialItemId > 0 ? itemDto.BillOfMaterialItemId : null;
                        existing.ItemId = itemDto.ItemId;
                        existing.AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null;
                        existing.RequestedQuantity = itemDto.RequestedQuantity;
                        existing.UomId = itemDto.UomId;
                        existing.RequestedWeight = itemDto.RequestedWeight;
                        existing.RequiredByProcessId = itemDto.RequiredByProcessId > 0 ? itemDto.RequiredByProcessId : null;
                        existing.RequiredByDate = itemDto.RequiredByDate;
                        existing.Priority = itemDto.Priority > 0 ? itemDto.Priority : 1;
                        existing.Remarks = itemDto.Remarks?.Trim();
                        existing.IsActive = itemDto.IsActive;
                    }
                    existing.UpdatedBy = entity.UpdatedBy;
                    existing.UpdatedOn = DateTime.Now;
                }
            }
            else if (!itemDto.IsDelete)
            {
                var newItem = new MaterialRequestItem
                {
                    MaterialRequestId = entity.Id,
                    LineNo = ++maxLineNo,
                    ProductionOrderItemId = itemDto.ProductionOrderItemId > 0 ? itemDto.ProductionOrderItemId : null,
                    BillOfMaterialItemId = itemDto.BillOfMaterialItemId > 0 ? itemDto.BillOfMaterialItemId : null,
                    ItemId = itemDto.ItemId,
                    AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                    RequestedQuantity = itemDto.RequestedQuantity,
                    UomId = itemDto.UomId,
                    RequestedWeight = itemDto.RequestedWeight,
                    RequiredByProcessId = itemDto.RequiredByProcessId > 0 ? itemDto.RequiredByProcessId : null,
                    RequiredByDate = itemDto.RequiredByDate,
                    Priority = itemDto.Priority > 0 ? itemDto.Priority : 1,
                    Remarks = itemDto.Remarks?.Trim(),
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = entity.UpdatedBy ?? 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.UpdatedBy ?? 1,
                    UpdatedOn = DateTime.Now
                };
                _context.MaterialRequestItem.Add(newItem);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.MaterialRequest,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.MaterialRequest,
            entity.Id, entity.RequestNo, previousRemark, entity.Remarks,
            entity.BranchId, entity.PlantId, entity.UpdatedBy ?? 1,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result.Success("Material request updated successfully.");
    }
}

