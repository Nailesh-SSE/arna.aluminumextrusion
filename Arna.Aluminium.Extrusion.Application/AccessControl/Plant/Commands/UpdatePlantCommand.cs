using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;

public class UpdatePlantCommand : IRequest<Result>
{
    public UpdatePlantDto Dto { get; set; } = new();

    public UpdatePlantCommand() { }
    public UpdatePlantCommand(UpdatePlantDto dto) => Dto = dto;
}

public class UpdatePlantCommandHandler : IRequestHandler<UpdatePlantCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdatePlantCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdatePlantCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Plant.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Plant not found.");

        var exists = await _context.Plant
            .AnyAsync(p => p.Id != request.Dto.Id &&
                           p.BranchId == request.Dto.BranchId &&
                           p.PlantCode.ToLower() == request.Dto.PlantCode.Trim().ToLower() &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("A Plant with this code already exists for the branch.");

        var branchCompanyId = await _context.Branch
            .AsNoTracking()
            .Where(b => b.Id == request.Dto.BranchId && !b.IsDelete)
            .Select(b => b.CompanyId)
            .FirstOrDefaultAsync(cancellationToken);

        entity.CompanyId = branchCompanyId;
        entity.BranchId = request.Dto.BranchId;
        entity.PlantCode = request.Dto.PlantCode.Trim();
        entity.PlantName = request.Dto.PlantName.Trim();
        entity.Address1 = request.Dto.Address1?.Trim();
        entity.StateId = request.Dto.StateId;
        entity.City = request.Dto.City?.Trim();
        entity.Pincode = request.Dto.Pincode?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Plant updated successfully.");
    }
}
