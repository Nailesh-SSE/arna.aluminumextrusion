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

namespace Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;

public class UpdateItemMasterCommand : IRequest<Result>
{
    public UpdateItemMasterDto Dto { get; set; } = new();

    public UpdateItemMasterCommand() { }
    public UpdateItemMasterCommand(UpdateItemMasterDto dto) => Dto = dto;
}

public class UpdateItemMasterCommandHandler : IRequestHandler<UpdateItemMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateItemMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateItemMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ItemMaster
            .FirstOrDefaultAsync(i => i.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || i.BranchId == request.Dto.BranchId) && !i.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Item not found.");

        var uom = await _context.Uom.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.UomId && u.BranchId == request.Dto.BranchId && !u.IsDelete, cancellationToken);
        if (uom == null)
            return Result.Failure("Selected UOM does not belong to the selected branch.");

        if (request.Dto.CategoryId.HasValue && request.Dto.CategoryId.Value > 0)
        {
            var cat = await _context.Category.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.CategoryId.Value && c.BranchId == request.Dto.BranchId && !c.IsDelete, cancellationToken);
            if (cat == null)
                return Result.Failure("Selected category does not belong to the selected branch.");
        }

        var validTypes = new[] { "RAW_MATERIAL", "CONSUMABLE", "PROFILE", "PACKING", "SCRAP", "OTHER" };
        var normalizedType = request.Dto.ItemType.Trim().ToUpper();
        if (!validTypes.Contains(normalizedType))
            return Result.Failure($"Invalid Item Type '{request.Dto.ItemType}'. Must be one of: {string.Join(", ", validTypes)}.");

        // If item was PROFILE and linked to ProfileMaster, prevent changing type away from PROFILE
        if (entity.ItemType == "PROFILE" && normalizedType != "PROFILE")
        {
            var isLinkedToProfile = await _context.ProfileMaster
                .AnyAsync(p => p.ItemId == entity.Id && !p.IsDelete, cancellationToken);
            if (isLinkedToProfile)
                return Result.Failure("Cannot change Item Type from PROFILE because active extrusion Profiles are referencing this item.");
        }

        var exists = await _context.ItemMaster
            .AnyAsync(i => i.BranchId == request.Dto.BranchId &&
                           i.ItemCode.ToLower() == request.Dto.ItemCode.Trim().ToLower() &&
                           i.Id != request.Dto.Id &&
                           !i.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another item with this code already exists for the branch.");

        // Validate Plant Mappings
        var activePlantMappings = request.Dto.PlantMappings.Where(p => !p.IsDelete).ToList();
        var duplicatePlants = activePlantMappings
            .GroupBy(p => p.PlantId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatePlants.Any())
            return Result.Failure("Duplicate plant mappings submitted. Each plant can only be mapped once per item.");

        var plantIds = activePlantMappings.Select(p => p.PlantId).Distinct().ToList();
        var validPlants = await _context.Plant.AsNoTracking()
            .Where(p => plantIds.Contains(p.Id) && p.BranchId == request.Dto.BranchId && !p.IsDelete)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        if (validPlants.Count != plantIds.Count)
            return Result.Failure("One or more selected plants do not belong to the selected branch.");

        // Validate Packing Details if PACKING
        if (normalizedType == "PACKING" && request.Dto.PackingDetails != null && !request.Dto.PackingDetails.IsDelete)
        {
            if (request.Dto.PackingDetails.StandardTareWeight.HasValue && request.Dto.PackingDetails.StandardTareWeight.Value < 0)
                return Result.Failure("Standard tare weight cannot be negative.");

            bool hasWeight = request.Dto.PackingDetails.StandardTareWeight.HasValue;
            bool hasUom = request.Dto.PackingDetails.TareWeightUomId.HasValue && request.Dto.PackingDetails.TareWeightUomId.Value > 0;

            if (hasWeight != hasUom)
                return Result.Failure("Standard tare weight and Tare Weight UOM must both be specified or both left empty.");

            if (hasUom)
            {
                var tareUom = await _context.Uom.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == request.Dto.PackingDetails.TareWeightUomId!.Value && u.BranchId == request.Dto.BranchId && !u.IsDelete, cancellationToken);
                if (tareUom == null)
                    return Result.Failure("Selected Tare Weight UOM does not belong to the selected branch.");
            }
        }
        else if (normalizedType != "PACKING" && request.Dto.PackingDetails != null && !request.Dto.PackingDetails.IsDelete)
        {
            return Result.Failure("Packing details are only permitted for items with PACKING item type.");
        }

        if (entity.ItemType == "PACKING" && normalizedType != "PACKING")
        {
            var hasActivePacking = await _context.PackingMaterial
                .AnyAsync(pm => pm.ItemId == entity.Id && !pm.IsDelete, cancellationToken);
            if (hasActivePacking)
                return Result.Failure("Cannot change item type away from PACKING while active packing material specifications exist. Remove or soft-delete packing specifications first.");
        }

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.BranchId = request.Dto.BranchId;
            entity.ItemCode = request.Dto.ItemCode.Trim().ToUpper();
            entity.ItemName = request.Dto.ItemName.Trim();
            entity.UomId = request.Dto.UomId;
            entity.CategoryId = request.Dto.CategoryId > 0 ? request.Dto.CategoryId : null;
            entity.ItemType = normalizedType;
            entity.IsLotTracked = request.Dto.IsLotTracked;
            entity.IsActive = request.Dto.IsActive;
            entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            entity.UpdatedOn = DateTime.Now;

            // Reconcile plant mappings
            var existingMappings = await _context.ItemPlantMapping
                .Where(m => m.ItemId == entity.Id && !m.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var existing in existingMappings)
            {
                var submitted = request.Dto.PlantMappings.FirstOrDefault(m => m.PlantId == existing.PlantId);
                if (submitted == null || submitted.IsDelete)
                {
                    existing.IsDelete = true;
                    existing.IsActive = false;
                    existing.UpdatedOn = DateTime.Now;
                    existing.UpdatedBy = entity.UpdatedBy;
                }
                else
                {
                    existing.IsManufactured = submitted.IsManufactured;
                    existing.IsPurchased = submitted.IsPurchased;
                    existing.IsStocked = submitted.IsStocked;
                    existing.IsActive = submitted.IsActive;
                    existing.UpdatedOn = DateTime.Now;
                    existing.UpdatedBy = entity.UpdatedBy;
                }
            }

            foreach (var submitted in activePlantMappings)
            {
                if (!existingMappings.Any(e => e.PlantId == submitted.PlantId))
                {
                    _context.ItemPlantMapping.Add(new Domain.Entities.Core.ItemPlantMapping
                    {
                        ItemId = entity.Id,
                        PlantId = submitted.PlantId,
                        IsManufactured = submitted.IsManufactured,
                        IsPurchased = submitted.IsPurchased,
                        IsStocked = submitted.IsStocked,
                        IsActive = submitted.IsActive,
                        IsDelete = false,
                        CreatedBy = entity.UpdatedBy ?? 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = entity.UpdatedBy,
                        UpdatedOn = DateTime.Now
                    });
                }
            }

            // Reconcile PackingMaterial
            var existingPacking = await _context.PackingMaterial
                .FirstOrDefaultAsync(p => p.ItemId == entity.Id && !p.IsDelete, cancellationToken);

            if (normalizedType == "PACKING")
            {
                if (request.Dto.PackingDetails != null && !request.Dto.PackingDetails.IsDelete)
                {
                    if (existingPacking != null)
                    {
                        existingPacking.StandardTareWeight = request.Dto.PackingDetails.StandardTareWeight;
                        existingPacking.TareWeightUomId = request.Dto.PackingDetails.TareWeightUomId > 0 ? request.Dto.PackingDetails.TareWeightUomId : null;
                        existingPacking.IsActive = request.Dto.PackingDetails.IsActive;
                        existingPacking.UpdatedOn = DateTime.Now;
                        existingPacking.UpdatedBy = entity.UpdatedBy;
                    }
                    else
                    {
                        _context.PackingMaterial.Add(new Domain.Entities.Core.PackingMaterial
                        {
                            ItemId = entity.Id,
                            StandardTareWeight = request.Dto.PackingDetails.StandardTareWeight,
                            TareWeightUomId = request.Dto.PackingDetails.TareWeightUomId > 0 ? request.Dto.PackingDetails.TareWeightUomId : null,
                            IsActive = request.Dto.PackingDetails.IsActive,
                            IsDelete = false,
                            CreatedBy = entity.UpdatedBy ?? 1,
                            CreatedOn = DateTime.Now,
                            UpdatedBy = entity.UpdatedBy,
                            UpdatedOn = DateTime.Now
                        });
                    }
                }
                else if (existingPacking != null && request.Dto.PackingDetails?.IsDelete == true)
                {
                    existingPacking.IsDelete = true;
                    existingPacking.IsActive = false;
                    existingPacking.UpdatedOn = DateTime.Now;
                    existingPacking.UpdatedBy = entity.UpdatedBy;
                }
            }
            else if (existingPacking != null)
            {
                // ItemType changed away from PACKING: preserve history by deactivating or soft-deleting
                existingPacking.IsActive = false;
                existingPacking.UpdatedOn = DateTime.Now;
                existingPacking.UpdatedBy = entity.UpdatedBy;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Item updated successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure($"Failed to update item: {ex.Message}");
        }
    }
}
