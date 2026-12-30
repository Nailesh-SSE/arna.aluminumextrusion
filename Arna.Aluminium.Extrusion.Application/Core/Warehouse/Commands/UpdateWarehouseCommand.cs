using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Commands;

public class UpdateWarehouseCommand : IRequest<Result>
{
    public UpdateWarehouseDto Dto { get; set; } = new();

    public UpdateWarehouseCommand() { }
    public UpdateWarehouseCommand(UpdateWarehouseDto dto) => Dto = dto;
}

public class UpdateWarehouseCommandHandler : IRequestHandler<UpdateWarehouseCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateWarehouseCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Warehouse
            .FirstOrDefaultAsync(w => w.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || w.BranchId == request.Dto.BranchId) && !w.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Warehouse not found.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected plant does not belong to the selected branch.");

        var exists = await _context.Warehouse
            .AnyAsync(w => w.PlantId == request.Dto.PlantId &&
                           w.WarehouseCode.ToLower() == request.Dto.WarehouseCode.Trim().ToLower() &&
                           w.Id != request.Dto.Id &&
                           !w.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Warehouse with this code already exists for the selected plant.");

        if (request.Dto.Locations == null || !request.Dto.Locations.Any())
        {
            return Result.Failure("A Warehouse must have at least one location/address.");
        }

        var validLocations = request.Dto.Locations.Where(l => !string.IsNullOrWhiteSpace(l.LocationCode)).ToList();
        if (!validLocations.Any())
        {
            return Result.Failure("At least one valid location code is required.");
        }

        var duplicateCodes = validLocations
            .GroupBy(l => l.LocationCode.Trim().ToLower())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateCodes.Any())
        {
            return Result.Failure($"Duplicate location code '{duplicateCodes.First().ToUpper()}' found in location list.");
        }

        entity.BranchId = request.Dto.BranchId;
        entity.PlantId = request.Dto.PlantId;
        entity.WarehouseCode = request.Dto.WarehouseCode.Trim().ToUpper();
        entity.WarehouseName = request.Dto.WarehouseName.Trim();
        entity.WarehouseType = request.Dto.WarehouseType.Trim().ToUpper();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        var existingLocations = await _context.WarehouseLocation
            .Where(l => l.WarehouseId == entity.Id && !l.IsDelete)
            .ToListAsync(cancellationToken);

        var submittedIds = validLocations.Where(l => l.Id > 0).Select(l => l.Id).ToHashSet();

        // Soft-delete removed locations
        foreach (var existing in existingLocations)
        {
            if (!submittedIds.Contains(existing.Id))
            {
                existing.IsDelete = true;
                existing.IsActive = false;
                existing.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                existing.UpdatedOn = DateTime.Now;
            }
        }

        // Upsert submitted locations
        foreach (var locDto in validLocations)
        {
            if (locDto.Id > 0)
            {
                var existing = existingLocations.FirstOrDefault(l => l.Id == locDto.Id);
                if (existing != null)
                {
                    existing.LocationCode = locDto.LocationCode.Trim().ToUpper();
                    existing.LocationName = locDto.LocationName?.Trim();
                    existing.LocationType = string.IsNullOrWhiteSpace(locDto.LocationType) ? "RACK" : locDto.LocationType.Trim().ToUpper();
                    existing.IsActive = locDto.IsActive;
                    existing.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
                    existing.UpdatedOn = DateTime.Now;
                }
            }
            else
            {
                var newLoc = new Domain.Entities.Core.WarehouseLocation
                {
                    WarehouseId = entity.Id,
                    LocationCode = locDto.LocationCode.Trim().ToUpper(),
                    LocationName = locDto.LocationName?.Trim(),
                    LocationType = string.IsNullOrWhiteSpace(locDto.LocationType) ? "RACK" : locDto.LocationType.Trim().ToUpper(),
                    IsActive = locDto.IsActive,
                    IsDelete = false,
                    CreatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1,
                    UpdatedOn = DateTime.Now
                };
                _context.WarehouseLocation.Add(newLoc);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Warehouse and locations updated successfully.");
    }
}
