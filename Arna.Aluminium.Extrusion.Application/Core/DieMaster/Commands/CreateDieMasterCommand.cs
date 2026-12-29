using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;

public class CreateDieMasterCommand : IRequest<Result<int>>
{
    public CreateDieMasterDto Dto { get; set; } = new();

    public CreateDieMasterCommand() { }
    public CreateDieMasterCommand(CreateDieMasterDto dto) => Dto = dto;
}

public class CreateDieMasterCommandHandler : IRequestHandler<CreateDieMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateDieMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateDieMasterCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var profile = await _context.ProfileMaster.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.ProfileId && !p.IsDelete, cancellationToken);
        if (profile == null || profile.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected profile does not belong to the selected branch.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result<int>.Failure("Selected status does not exist.");

        if (request.Dto.LocationId.HasValue && request.Dto.LocationId.Value > 0)
        {
            var loc = await _context.WarehouseLocation.AsNoTracking()
                .Where(l => l.Id == request.Dto.LocationId.Value && !l.IsDelete)
                .Select(l => new
                {
                    l.Id,
                    PlantId = _context.Warehouse.Where(w => w.Id == l.WarehouseId && !w.IsDelete).Select(w => w.PlantId).FirstOrDefault(),
                    BranchId = _context.Warehouse.Where(w => w.Id == l.WarehouseId && !w.IsDelete).Select(w => w.BranchId).FirstOrDefault()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (loc == null || loc.PlantId != request.Dto.PlantId)
                return Result<int>.Failure("Selected storage location must belong to a warehouse in the selected plant.");
        }

        if (request.Dto.CavityCount <= 0)
            return Result<int>.Failure("Cavity count must be greater than zero.");

        var exists = await _context.DieMaster
            .AnyAsync(d => d.BranchId == request.Dto.BranchId &&
                           d.DieCode.ToLower() == request.Dto.DieCode.Trim().ToLower() &&
                           !d.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A die with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.DieMaster
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            DieCode = request.Dto.DieCode.Trim().ToUpper(),
            DieName = request.Dto.DieName.Trim(),
            ProfileId = request.Dto.ProfileId,
            DieType = request.Dto.DieType?.Trim(),
            CavityCount = request.Dto.CavityCount,
            IsCustomDie = request.Dto.IsCustomDie,
            StatusId = request.Dto.StatusId,
            LocationId = request.Dto.LocationId > 0 ? request.Dto.LocationId : null,
            SupplierId = request.Dto.SupplierId > 0 ? request.Dto.SupplierId : null,
            IsQaVerified = request.Dto.SupplierId > 0 ? request.Dto.IsQaVerified : true,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.DieMaster.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Die created successfully.");
    }
}
