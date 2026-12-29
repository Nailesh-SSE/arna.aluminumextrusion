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

public class CreateItemMasterCommand : IRequest<Result<int>>
{
    public CreateItemMasterDto Dto { get; set; } = new();

    public CreateItemMasterCommand() { }
    public CreateItemMasterCommand(CreateItemMasterDto dto) => Dto = dto;
}

public class CreateItemMasterCommandHandler : IRequestHandler<CreateItemMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateItemMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateItemMasterCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var uom = await _context.Uom.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.UomId && u.BranchId == request.Dto.BranchId && !u.IsDelete, cancellationToken);
        if (uom == null)
            return Result<int>.Failure("Selected UOM does not belong to the selected branch.");

        if (request.Dto.CategoryId.HasValue && request.Dto.CategoryId.Value > 0)
        {
            var cat = await _context.Category.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.CategoryId.Value && c.BranchId == request.Dto.BranchId && !c.IsDelete, cancellationToken);
            if (cat == null)
                return Result<int>.Failure("Selected category does not belong to the selected branch.");
        }

        var validTypes = new[] { "RAW_MATERIAL", "CONSUMABLE", "PROFILE", "PACKING", "SCRAP", "OTHER" };
        var normalizedType = request.Dto.ItemType.Trim().ToUpper();
        if (!validTypes.Contains(normalizedType))
            return Result<int>.Failure($"Invalid Item Type '{request.Dto.ItemType}'. Must be one of: {string.Join(", ", validTypes)}.");

        var exists = await _context.ItemMaster
            .AnyAsync(i => i.BranchId == request.Dto.BranchId &&
                           i.ItemCode.ToLower() == request.Dto.ItemCode.Trim().ToLower() &&
                           !i.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("An item with this code already exists for the branch.");

        // Validate Plant Mappings
        if (request.Dto.PlantMappings != null && request.Dto.PlantMappings.Any())
        {
            var duplicatePlants = request.Dto.PlantMappings
                .GroupBy(p => p.PlantId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatePlants.Any())
                return Result<int>.Failure("Duplicate plant mappings submitted. Each plant can only be mapped once per item.");

            var plantIds = request.Dto.PlantMappings.Select(p => p.PlantId).Distinct().ToList();
            var validPlants = await _context.Plant.AsNoTracking()
                .Where(p => plantIds.Contains(p.Id) && p.BranchId == request.Dto.BranchId && !p.IsDelete)
                .Select(p => p.Id)
                .ToListAsync(cancellationToken);

            if (validPlants.Count != plantIds.Count)
                return Result<int>.Failure("One or more selected plants do not belong to the selected branch.");
        }

        // Validate Packing Details
        if (normalizedType == "PACKING" && request.Dto.PackingDetails != null)
        {
            if (request.Dto.PackingDetails.StandardTareWeight.HasValue && request.Dto.PackingDetails.StandardTareWeight.Value < 0)
                return Result<int>.Failure("Standard tare weight cannot be negative.");

            bool hasWeight = request.Dto.PackingDetails.StandardTareWeight.HasValue;
            bool hasUom = request.Dto.PackingDetails.TareWeightUomId.HasValue && request.Dto.PackingDetails.TareWeightUomId.Value > 0;

            if (hasWeight != hasUom)
                return Result<int>.Failure("Standard tare weight and Tare Weight UOM must both be specified or both left empty.");

            if (hasUom)
            {
                var tareUom = await _context.Uom.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == request.Dto.PackingDetails.TareWeightUomId!.Value && u.BranchId == request.Dto.BranchId && !u.IsDelete, cancellationToken);
                if (tareUom == null)
                    return Result<int>.Failure("Selected Tare Weight UOM does not belong to the selected branch.");
            }
        }
        else if (normalizedType != "PACKING" && request.Dto.PackingDetails != null)
        {
            return Result<int>.Failure("Packing details are only permitted for items with PACKING item type.");
        }

        var entity = new Domain.Entities.Core.ItemMaster
        {
            BranchId = request.Dto.BranchId,
            ItemCode = request.Dto.ItemCode.Trim().ToUpper(),
            ItemName = request.Dto.ItemName.Trim(),
            UomId = request.Dto.UomId,
            CategoryId = request.Dto.CategoryId > 0 ? request.Dto.CategoryId : null,
            ItemType = normalizedType,
            IsLotTracked = request.Dto.IsLotTracked,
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
            _context.ItemMaster.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            // Add plant mappings
            if (request.Dto.PlantMappings != null && request.Dto.PlantMappings.Any())
            {
                var mappings = request.Dto.PlantMappings.Select(p => new Domain.Entities.Core.ItemPlantMapping
                {
                    ItemId = entity.Id,
                    PlantId = p.PlantId,
                    IsManufactured = p.IsManufactured,
                    IsPurchased = p.IsPurchased,
                    IsStocked = p.IsStocked,
                    IsActive = p.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.CreatedBy,
                    UpdatedOn = DateTime.Now
                }).ToList();

                _context.ItemPlantMapping.AddRange(mappings);
            }

            // Add packing details if PACKING item
            if (normalizedType == "PACKING" && request.Dto.PackingDetails != null)
            {
                var packing = new Domain.Entities.Core.PackingMaterial
                {
                    ItemId = entity.Id,
                    StandardTareWeight = request.Dto.PackingDetails.StandardTareWeight,
                    TareWeightUomId = request.Dto.PackingDetails.TareWeightUomId > 0 ? request.Dto.PackingDetails.TareWeightUomId : null,
                    IsActive = request.Dto.PackingDetails.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.CreatedBy,
                    UpdatedOn = DateTime.Now
                };

                _context.PackingMaterial.Add(packing);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<int>.Success(entity.Id, "Item created successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<int>.Failure($"Failed to create item: {ex.Message}");
        }
    }
}
