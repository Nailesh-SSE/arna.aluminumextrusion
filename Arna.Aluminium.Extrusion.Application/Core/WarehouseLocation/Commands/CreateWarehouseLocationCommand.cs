using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;

public class CreateWarehouseLocationCommand : IRequest<Result<int>>
{
    public CreateWarehouseLocationDto Dto { get; set; } = new();

    public CreateWarehouseLocationCommand() { }
    public CreateWarehouseLocationCommand(CreateWarehouseLocationDto dto) => Dto = dto;
}

public class CreateWarehouseLocationCommandHandler : IRequestHandler<CreateWarehouseLocationCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateWarehouseLocationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateWarehouseLocationCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.WarehouseLocation
            .AnyAsync(l => l.WarehouseId == request.Dto.WarehouseId &&
                           l.LocationCode.ToLower() == request.Dto.LocationCode.Trim().ToLower() &&
                           !l.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Location with this code already exists for the selected warehouse.");

        var entity = new Domain.Entities.Core.WarehouseLocation
        {
            WarehouseId = request.Dto.WarehouseId,
            LocationCode = request.Dto.LocationCode.Trim().ToUpper(),
            LocationName = request.Dto.LocationName?.Trim(),
            LocationType = request.Dto.LocationType?.Trim().ToUpper(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.WarehouseLocation.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Warehouse Location created successfully.");
    }
}
