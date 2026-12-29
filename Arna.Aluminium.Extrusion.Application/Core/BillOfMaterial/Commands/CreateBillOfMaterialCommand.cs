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

public class CreateBillOfMaterialCommand : IRequest<Result<int>>
{
    public CreateBillOfMaterialDto Dto { get; set; } = new();

    public CreateBillOfMaterialCommand() { }
    public CreateBillOfMaterialCommand(CreateBillOfMaterialDto dto) => Dto = dto;
}

public class CreateBillOfMaterialCommandHandler : IRequestHandler<CreateBillOfMaterialCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateBillOfMaterialCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateBillOfMaterialCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var parentItem = await _context.ItemMaster.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == request.Dto.ParentItemId && !i.IsDelete, cancellationToken);
        if (parentItem == null || parentItem.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Parent item does not belong to the selected branch.");

        if (request.Dto.ProfileId.HasValue && request.Dto.ProfileId.Value > 0)
        {
            var profile = await _context.ProfileMaster.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.ProfileId.Value && !p.IsDelete, cancellationToken);
            if (profile == null || profile.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected profile does not belong to the selected branch.");
        }

        if (request.Dto.EffectiveTo.HasValue && request.Dto.EffectiveTo.Value < request.Dto.EffectiveFrom)
            return Result<int>.Failure("Effective End Date cannot be before Effective Start Date.");

        if (request.Dto.BaseQuantity <= 0)
            return Result<int>.Failure("Base quantity must be greater than zero.");

        var versionExists = await _context.BillOfMaterial
            .AnyAsync(b => b.BranchId == request.Dto.BranchId &&
                           b.BOMCode.ToLower() == request.Dto.BOMCode.Trim().ToLower() &&
                           b.VersionNo == request.Dto.VersionNo &&
                           !b.IsDelete, cancellationToken);
        if (versionExists)
            return Result<int>.Failure($"Version {request.Dto.VersionNo} of BOM '{request.Dto.BOMCode}' already exists for this branch.");

        // If marked as default, unset other default BOMs for the same plant and parent item/profile
        if (request.Dto.IsDefault)
        {
            var otherDefaults = await _context.BillOfMaterial
                .Where(b => b.PlantId == request.Dto.PlantId &&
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

        var statusId = request.Dto.StatusId;
        if (statusId <= 0)
        {
            var defaultStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "BOM_STATUS" && s.StatusCode == "BOM_DRAFT" && !s.IsDelete, cancellationToken)
                ?? await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "BOM_STATUS" && !s.IsDelete, cancellationToken);
            if (defaultStatus != null) statusId = defaultStatus.Id;
        }

        var bom = new Domain.Entities.Core.BillOfMaterial
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            BOMCode = request.Dto.BOMCode.Trim().ToUpper(),
            BOMName = request.Dto.BOMName.Trim(),
            ParentItemId = request.Dto.ParentItemId,
            ProfileId = request.Dto.ProfileId > 0 ? request.Dto.ProfileId : null,
            VersionNo = request.Dto.VersionNo > 0 ? request.Dto.VersionNo : 1,
            BaseQuantity = request.Dto.BaseQuantity,
            BaseUomId = request.Dto.BaseUomId,
            ProcessRouteId = request.Dto.ProcessRouteId > 0 ? request.Dto.ProcessRouteId : null,
            EffectiveFrom = request.Dto.EffectiveFrom,
            EffectiveTo = request.Dto.EffectiveTo,
            StatusId = statusId,
            IsDefault = request.Dto.IsDefault,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.BillOfMaterial.Add(bom);
            await _context.SaveChangesAsync(cancellationToken);

            // Add BOM items if provided
            if (request.Dto.Items != null && request.Dto.Items.Any())
            {
                var duplicateLines = request.Dto.Items.GroupBy(i => i.LineNo).Any(g => g.Count() > 1);
                if (duplicateLines)
                    return Result<int>.Failure("Duplicate line numbers detected in BOM components.");

                foreach (var itemDto in request.Dto.Items)
                {
                    if (itemDto.ComponentItemId == request.Dto.ParentItemId)
                        return Result<int>.Failure("BOM cannot contain parent item as its own component (circular dependency).");

                    var bomItem = new BillOfMaterialItem
                    {
                        BillOfMaterialId = bom.Id,
                        LineNo = itemDto.LineNo,
                        ComponentItemId = itemDto.ComponentItemId,
                        AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                        QuantityPerBase = itemDto.QuantityPerBase,
                        UomId = itemDto.UomId,
                        ScrapPercent = itemDto.ScrapPercent >= 0 ? itemDto.ScrapPercent : 0m,
                        IssueStageProcessId = itemDto.IssueStageProcessId > 0 ? itemDto.IssueStageProcessId : null,
                        IsRequired = itemDto.IsRequired,
                        Remarks = string.IsNullOrWhiteSpace(itemDto.Remarks) ? null : itemDto.Remarks.Trim(),
                        IsActive = itemDto.IsActive,
                        IsDelete = false,
                        CreatedBy = bom.CreatedBy,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = bom.CreatedBy,
                        UpdatedOn = DateTime.Now
                    };
                    _context.BillOfMaterialItem.Add(bomItem);
                }
            }

            // Add Die Assignments if provided
            if (request.Dto.DieAssignments != null && request.Dto.DieAssignments.Any())
            {
                var defaultDieCount = request.Dto.DieAssignments.Count(d => d.IsDefault);
                if (defaultDieCount > 1)
                    return Result<int>.Failure("At most one qualified die can be designated as the default die for this BOM version.");

                var dieIds = request.Dto.DieAssignments.Select(d => d.DieId).Distinct().ToList();
                var validDies = await _context.DieMaster.AsNoTracking()
                    .Where(d => dieIds.Contains(d.Id) && d.BranchId == request.Dto.BranchId && !d.IsDelete)
                    .Select(d => d.Id)
                    .ToListAsync(cancellationToken);

                if (validDies.Count != dieIds.Count)
                    return Result<int>.Failure("One or more assigned dies do not belong to the selected branch.");

                foreach (var dieDto in request.Dto.DieAssignments)
                {
                    var assignment = new BOMDieAssignment
                    {
                        BillOfMaterialId = bom.Id,
                        DieId = dieDto.DieId,
                        PriorityNo = dieDto.PriorityNo > 0 ? dieDto.PriorityNo : 1,
                        EffectiveFrom = dieDto.EffectiveFrom,
                        EffectiveTo = dieDto.EffectiveTo,
                        IsDefault = dieDto.IsDefault,
                        IsActive = dieDto.IsActive,
                        IsDelete = false,
                        CreatedBy = bom.CreatedBy,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = bom.CreatedBy,
                        UpdatedOn = DateTime.Now
                    };
                    _context.BOMDieAssignment.Add(assignment);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<int>.Success(bom.Id, "Bill of Material created successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<int>.Failure($"Failed to create Bill of Material: {ex.Message}");
        }
    }
}
