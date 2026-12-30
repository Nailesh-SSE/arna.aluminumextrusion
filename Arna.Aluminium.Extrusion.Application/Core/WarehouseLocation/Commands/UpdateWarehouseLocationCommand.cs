using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;

public class UpdateWarehouseLocationCommand : IRequest<Result>
{
    public UpdateWarehouseLocationDto Dto { get; set; } = new();

    public UpdateWarehouseLocationCommand() { }
    public UpdateWarehouseLocationCommand(UpdateWarehouseLocationDto dto) => Dto = dto;
}

public class UpdateWarehouseLocationCommandHandler : IRequestHandler<UpdateWarehouseLocationCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateWarehouseLocationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateWarehouseLocationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.WarehouseLocation
            .FirstOrDefaultAsync(l => l.Id == request.Dto.Id && !l.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Warehouse Location not found.");

        var warehouseExists = await _context.Warehouse.AsNoTracking()
            .AnyAsync(w => w.Id == request.Dto.WarehouseId && !w.IsDelete, cancellationToken);
        if (!warehouseExists)
            return Result.Failure("Selected parent warehouse does not exist.");

        var exists = await _context.WarehouseLocation
            .AnyAsync(l => l.WarehouseId == request.Dto.WarehouseId &&
                           l.LocationCode.ToLower() == request.Dto.LocationCode.Trim().ToLower() &&
                           l.Id != request.Dto.Id &&
                           !l.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another Location with this code already exists for the selected warehouse.");

        entity.WarehouseId = request.Dto.WarehouseId;
        entity.LocationCode = request.Dto.LocationCode.Trim().ToUpper();
        entity.LocationName = request.Dto.LocationName?.Trim();
        entity.LocationType = request.Dto.LocationType?.Trim().ToUpper();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Warehouse Location updated successfully.");
    }
}
