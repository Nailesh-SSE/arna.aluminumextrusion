using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Warehouse.Commands;

public class CreateWarehouseCommand : IRequest<Result<int>>
{
    public CreateWarehouseDto Dto { get; set; } = new();

    public CreateWarehouseCommand() { }
    public CreateWarehouseCommand(CreateWarehouseDto dto) => Dto = dto;
}

public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateWarehouseCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var exists = await _context.Warehouse
            .AnyAsync(w => w.PlantId == request.Dto.PlantId &&
                           w.WarehouseCode.ToLower() == request.Dto.WarehouseCode.Trim().ToLower() &&
                           !w.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Warehouse with this code already exists for the selected plant.");

        if (request.Dto.Locations == null || !request.Dto.Locations.Any())
        {
            return Result<int>.Failure("A Warehouse must have at least one location/address.");
        }

        var validLocations = request.Dto.Locations.Where(l => !string.IsNullOrWhiteSpace(l.LocationCode)).ToList();
        if (!validLocations.Any())
        {
            return Result<int>.Failure("At least one valid location code is required.");
        }

        var duplicateCodes = validLocations
            .GroupBy(l => l.LocationCode.Trim().ToLower())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateCodes.Any())
        {
            return Result<int>.Failure($"Duplicate location code '{duplicateCodes.First().ToUpper()}' found in location list.");
        }

        var entity = new Domain.Entities.Core.Warehouse
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            WarehouseCode = request.Dto.WarehouseCode.Trim().ToUpper(),
            WarehouseName = request.Dto.WarehouseName.Trim(),
            WarehouseType = request.Dto.WarehouseType.Trim().ToUpper(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Warehouse.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var locDto in validLocations)
        {
            var loc = new Domain.Entities.Core.WarehouseLocation
            {
                WarehouseId = entity.Id,
                LocationCode = locDto.LocationCode.Trim().ToUpper(),
                LocationName = locDto.LocationName?.Trim(),
                LocationType = string.IsNullOrWhiteSpace(locDto.LocationType) ? "RACK" : locDto.LocationType.Trim().ToUpper(),
                IsActive = locDto.IsActive,
                IsDelete = false,
                CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                CreatedOn = DateTime.Now,
                UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                UpdatedOn = DateTime.Now
            };
            _context.WarehouseLocation.Add(loc);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Warehouse and locations created successfully.");
    }
}
