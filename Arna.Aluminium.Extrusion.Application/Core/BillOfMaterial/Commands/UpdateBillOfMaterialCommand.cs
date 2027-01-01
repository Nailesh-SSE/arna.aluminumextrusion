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

namespace Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Commands;

public class UpdateBillOfMaterialCommand : IRequest<Result>
{
    public UpdateBillOfMaterialDto Dto { get; set; } = new();

    public UpdateBillOfMaterialCommand() { }
    public UpdateBillOfMaterialCommand(UpdateBillOfMaterialDto dto) => Dto = dto;
}

public class UpdateBillOfMaterialCommandHandler : IRequestHandler<UpdateBillOfMaterialCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateBillOfMaterialCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateBillOfMaterialCommand request, CancellationToken cancellationToken)
    {
        var bom = await _context.BillOfMaterial
            .FirstOrDefaultAsync(b => b.Id == request.Dto.Id && !b.IsDelete, cancellationToken);

        if (bom == null)
            return Result.Failure("Bill of Material not found.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected plant does not belong to the selected branch.");

        var parentItem = await _context.ItemMaster.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == request.Dto.ParentItemId && !i.IsDelete, cancellationToken);
        if (parentItem == null || parentItem.BranchId != request.Dto.BranchId)
            return Result.Failure("Parent item does not belong to the selected branch.");

        if (request.Dto.ProfileId.HasValue && request.Dto.ProfileId.Value > 0)
        {
            var profile = await _context.ProfileMaster.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.ProfileId.Value && !p.IsDelete, cancellationToken);
            if (profile == null || profile.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected profile does not belong to the selected branch.");
        }

        if (request.Dto.EffectiveTo.HasValue && request.Dto.EffectiveTo.Value < request.Dto.EffectiveFrom)
            return Result.Failure("Effective End Date cannot be before Effective Start Date.");

        if (request.Dto.BaseQuantity <= 0)
            return Result.Failure("Base quantity must be greater than zero.");

        var versionExists = await _context.BillOfMaterial
            .AnyAsync(b => b.BranchId == request.Dto.BranchId &&
                           b.Id != request.Dto.Id &&
                           b.BOMCode.ToLower() == request.Dto.BOMCode.Trim().ToLower() &&
                           b.VersionNo == request.Dto.VersionNo &&
                           !b.IsDelete, cancellationToken);
        if (versionExists)
            return Result.Failure($"Version {request.Dto.VersionNo} of BOM '{request.Dto.BOMCode}' already exists for this branch.");

        if (request.Dto.IsDefault)
        {
            var otherDefaults = await _context.BillOfMaterial
                .Where(b => b.PlantId == request.Dto.PlantId &&
                            b.Id != request.Dto.Id &&
                            b.ParentItemId == request.Dto.ParentItemId &&
                            b.ProfileId == (request.Dto.ProfileId > 0 ? request.Dto.ProfileId : null) &&
                            b.IsDefault &&
                            !b.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var od in otherDefaults)
            {
                od.IsDefault = false;
                od.UpdatedOn = DateTime.Now;
            }
        }

        bom.BranchId = request.Dto.BranchId;
        bom.PlantId = request.Dto.PlantId;
        bom.BOMCode = request.Dto.BOMCode.Trim().ToUpper();
        bom.BOMName = request.Dto.BOMName.Trim();
        bom.ParentItemId = request.Dto.ParentItemId;
        bom.ProfileId = request.Dto.ProfileId > 0 ? request.Dto.ProfileId : null;
        bom.VersionNo = request.Dto.VersionNo > 0 ? request.Dto.VersionNo : 1;
        bom.BaseQuantity = request.Dto.BaseQuantity;
        bom.BaseUomId = request.Dto.BaseUomId;
        bom.ProcessRouteId = request.Dto.ProcessRouteId > 0 ? request.Dto.ProcessRouteId : null;
        bom.EffectiveFrom = request.Dto.EffectiveFrom;
        bom.EffectiveTo = request.Dto.EffectiveTo;
        if (request.Dto.StatusId > 0) bom.StatusId = request.Dto.StatusId;
        bom.IsDefault = request.Dto.IsDefault;
        if (!request.Dto.IsActive && await _context.TechnicalFeasibilityReview.AnyAsync(
            r => r.RequiredBOMId == bom.Id && !r.IsDelete && r.IsActive, cancellationToken))
            return Result.Failure("Remove this BOM from active technical reviews before deactivating it.");
        bom.IsActive = request.Dto.IsActive;
        bom.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        bom.UpdatedOn = DateTime.Now;

        // Sync BOM Items
        if (request.Dto.Items != null)
        {
            var existingItems = await _context.BillOfMaterialItem
                .Where(i => i.BillOfMaterialId == bom.Id && !i.IsDelete)
                .ToListAsync(cancellationToken);

            var updatedItemIds = request.Dto.Items.Where(i => i.Id > 0).Select(i => i.Id).ToList();

            foreach (var item in existingItems.Where(i => !updatedItemIds.Contains(i.Id)))
            {
                item.IsDelete = true;
                item.IsActive = false;
                item.UpdatedOn = DateTime.Now;
            }

            foreach (var itemDto in request.Dto.Items)
            {
                if (itemDto.Id > 0)
                {
                    var item = existingItems.FirstOrDefault(i => i.Id == itemDto.Id);
                    if (item != null)
                    {
                        item.LineNo = itemDto.LineNo;
                        item.ComponentItemId = itemDto.ComponentItemId;
                        item.AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null;
                        item.QuantityPerBase = itemDto.QuantityPerBase;
                        item.UomId = itemDto.UomId;
                        item.ScrapPercent = itemDto.ScrapPercent;
                        item.IssueStageProcessId = itemDto.IssueStageProcessId > 0 ? itemDto.IssueStageProcessId : null;
                        item.IsRequired = itemDto.IsRequired;
                        item.Remarks = string.IsNullOrWhiteSpace(itemDto.Remarks) ? null : itemDto.Remarks.Trim();
                        item.IsActive = itemDto.IsActive;
                        item.IsDelete = itemDto.IsDelete;
                        item.UpdatedBy = bom.UpdatedBy;
                        item.UpdatedOn = DateTime.Now;
                    }
                }
                else
                {
                    var newItem = new BillOfMaterialItem
                    {
                        BillOfMaterialId = bom.Id,
                        LineNo = itemDto.LineNo,
                        ComponentItemId = itemDto.ComponentItemId,
                        AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                        QuantityPerBase = itemDto.QuantityPerBase,
                        UomId = itemDto.UomId,
                        ScrapPercent = itemDto.ScrapPercent,
                        IssueStageProcessId = itemDto.IssueStageProcessId > 0 ? itemDto.IssueStageProcessId : null,
                        IsRequired = itemDto.IsRequired,
                        Remarks = string.IsNullOrWhiteSpace(itemDto.Remarks) ? null : itemDto.Remarks.Trim(),
                        IsActive = itemDto.IsActive,
                        IsDelete = false,
                        CreatedBy = bom.UpdatedBy.GetValueOrDefault(1),
                        CreatedOn = DateTime.Now,
                        UpdatedBy = bom.UpdatedBy,
                        UpdatedOn = DateTime.Now
                    };
                    _context.BillOfMaterialItem.Add(newItem);
                }
            }
        }

        // Sync Die Assignments
        if (request.Dto.DieAssignments != null)
        {
            var existingAssignments = await _context.BOMDieAssignment
                .Where(d => d.BillOfMaterialId == bom.Id && !d.IsDelete)
                .ToListAsync(cancellationToken);

            var updatedDieIds = request.Dto.DieAssignments.Where(d => d.Id > 0).Select(d => d.Id).ToList();

            foreach (var ass in existingAssignments.Where(d => !updatedDieIds.Contains(d.Id)))
            {
                ass.IsDelete = true;
                ass.IsActive = false;
                ass.UpdatedOn = DateTime.Now;
            }

            foreach (var dieDto in request.Dto.DieAssignments)
            {
                if (dieDto.Id > 0)
                {
                    var ass = existingAssignments.FirstOrDefault(d => d.Id == dieDto.Id);
                    if (ass != null)
                    {
                        ass.DieId = dieDto.DieId;
                        ass.PriorityNo = dieDto.PriorityNo > 0 ? dieDto.PriorityNo : 1;
                        ass.EffectiveFrom = dieDto.EffectiveFrom;
                        ass.EffectiveTo = dieDto.EffectiveTo;
                        ass.IsDefault = dieDto.IsDefault;
                        ass.IsActive = dieDto.IsActive;
                        ass.IsDelete = dieDto.IsDelete;
                        ass.UpdatedBy = bom.UpdatedBy;
                        ass.UpdatedOn = DateTime.Now;
                    }
                }
                else
                {
                    var newAss = new BOMDieAssignment
                    {
                        BillOfMaterialId = bom.Id,
                        DieId = dieDto.DieId,
                        PriorityNo = dieDto.PriorityNo > 0 ? dieDto.PriorityNo : 1,
                        EffectiveFrom = dieDto.EffectiveFrom,
                        EffectiveTo = dieDto.EffectiveTo,
                        IsDefault = dieDto.IsDefault,
                        IsActive = dieDto.IsActive,
                        IsDelete = false,
                        CreatedBy = bom.UpdatedBy.GetValueOrDefault(1),
                        CreatedOn = DateTime.Now,
                        UpdatedBy = bom.UpdatedBy,
                        UpdatedOn = DateTime.Now
                    };
                    _context.BOMDieAssignment.Add(newAss);
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Bill of Material updated successfully.");
    }
}
