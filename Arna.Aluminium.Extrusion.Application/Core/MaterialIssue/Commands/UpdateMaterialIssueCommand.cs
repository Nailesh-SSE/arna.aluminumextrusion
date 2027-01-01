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

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public class UpdateMaterialIssueCommand : IRequest<Result>
{
    public UpdateMaterialIssueDto Dto { get; set; } = new();

    public UpdateMaterialIssueCommand() { }
    public UpdateMaterialIssueCommand(UpdateMaterialIssueDto dto) => Dto = dto;
}

public class UpdateMaterialIssueCommandHandler : IRequestHandler<UpdateMaterialIssueCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public UpdateMaterialIssueCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<Result> Handle(UpdateMaterialIssueCommand request, CancellationToken cancellationToken)
    {
        var issue = await _context.MaterialIssue
            .FirstOrDefaultAsync(m => m.Id == request.Dto.Id && !m.IsDelete, cancellationToken);

        if (issue == null)
            return Result.Failure("Material issue not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetMaterialIssueCapabilityAsync(issue.Id, cancellationToken);
            if (!cap.CanEdit) return Result.Failure(cap.ActionLockReason ?? "Material issue cannot be edited.");
        }

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == issue.StatusId && !s.IsDelete, cancellationToken);
        if (currentStatus?.StatusCode is "COMPLETED" or "ISSUED" or "POSTED" or "CANCELLED")
            return Result.Failure($"Cannot edit a material issue that is in '{currentStatus.StatusName}' status.");

        if (request.Dto.StatusId != issue.StatusId)
        {
            var targetStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == request.Dto.StatusId && !s.IsDelete)
                .Select(s => new { s.StatusCode, s.StatusName })
                .FirstOrDefaultAsync(cancellationToken);
            if (targetStatus?.StatusCode is "COMPLETED" or "ISSUED" or "POSTED" or "CANCELLED")
                return Result.Failure($"Material Issue status cannot be manually changed to '{targetStatus.StatusName}'. Use the Post Material Issue action.");
        }

        var exists = await _context.MaterialIssue
            .AnyAsync(m => m.Id != request.Dto.Id &&
                           m.BranchId == request.Dto.BranchId &&
                           m.PlantId == request.Dto.PlantId &&
                           m.IssueNo.ToLower() == request.Dto.IssueNo.Trim().ToLower() &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another material issue with this number already exists.");

        var previousRemark = issue.Remarks;
        issue.BranchId = request.Dto.BranchId;
        issue.PlantId = request.Dto.PlantId;
        issue.IssueNo = request.Dto.IssueNo.Trim().ToUpper();
        issue.MaterialRequestId = request.Dto.MaterialRequestId > 0 ? request.Dto.MaterialRequestId : null;
        issue.ProductionOrderId = request.Dto.ProductionOrderId > 0 ? request.Dto.ProductionOrderId : null;
        issue.IssuedByUserId = request.Dto.IssuedByUserId > 0 ? request.Dto.IssuedByUserId : issue.IssuedByUserId;
        issue.IssueDateTime = request.Dto.IssueDateTime;
        issue.StatusId = request.Dto.StatusId;
        issue.Remarks = request.Dto.Remarks?.Trim();
        issue.IsActive = request.Dto.IsActive;
        issue.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        issue.UpdatedOn = DateTime.Now;

        var existingItems = await _context.MaterialIssueItem
            .Where(i => i.MaterialIssueId == issue.Id && !i.IsDelete)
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
                        existing.MaterialRequestItemId = itemDto.MaterialRequestItemId > 0 ? itemDto.MaterialRequestItemId : null;
                        existing.ItemId = itemDto.ItemId;
                        existing.RawMaterialLotId = itemDto.RawMaterialLotId > 0 ? itemDto.RawMaterialLotId : null;
                        existing.WarehouseId = itemDto.WarehouseId;
                        existing.WarehouseLocationId = itemDto.WarehouseLocationId > 0 ? itemDto.WarehouseLocationId : null;
                        existing.IssuedQuantity = itemDto.IssuedQuantity;
                        existing.IssuedWeightKg = itemDto.IssuedWeightKg;
                        existing.UomId = itemDto.UomId;
                        existing.Remarks = itemDto.Remarks?.Trim();
                        existing.IsActive = itemDto.IsActive;
                    }
                    existing.UpdatedBy = issue.UpdatedBy;
                    existing.UpdatedOn = DateTime.Now;
                }
            }
            else if (!itemDto.IsDelete)
            {
                var newItem = new MaterialIssueItem
                {
                    MaterialIssueId = issue.Id,
                    LineNo = ++maxLineNo,
                    MaterialRequestItemId = itemDto.MaterialRequestItemId > 0 ? itemDto.MaterialRequestItemId : null,
                    ItemId = itemDto.ItemId,
                    RawMaterialLotId = itemDto.RawMaterialLotId > 0 ? itemDto.RawMaterialLotId : null,
                    WarehouseId = itemDto.WarehouseId,
                    WarehouseLocationId = itemDto.WarehouseLocationId > 0 ? itemDto.WarehouseLocationId : null,
                    IssuedQuantity = itemDto.IssuedQuantity,
                    IssuedWeightKg = itemDto.IssuedWeightKg,
                    UomId = itemDto.UomId,
                    Remarks = itemDto.Remarks?.Trim(),
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = issue.UpdatedBy ?? 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = issue.UpdatedBy ?? 1,
                    UpdatedOn = DateTime.Now
                };
                _context.MaterialIssueItem.Add(newItem);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.MaterialIssue,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.MaterialIssue,
            issue.Id, issue.IssueNo, previousRemark, issue.Remarks,
            issue.BranchId, issue.PlantId, issue.UpdatedBy ?? 1,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result.Success("Material issue updated successfully.");
    }
}

