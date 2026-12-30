using AccessControlPlant = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;

public class CreatePlantCommand : IRequest<Result<int>>
{
    public CreatePlantDto Dto { get; set; } = new();

    public CreatePlantCommand() { }
    public CreatePlantCommand(CreatePlantDto dto) => Dto = dto;
}

public class CreatePlantCommandHandler : IRequestHandler<CreatePlantCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreatePlantCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreatePlantCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Plant
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.PlantCode.ToLower() == request.Dto.PlantCode.Trim().ToLower() &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A Plant with this code already exists for the branch.");

        var branchCompanyId = await _context.Branch
            .AsNoTracking()
            .Where(b => b.Id == request.Dto.BranchId && !b.IsDelete)
            .Select(b => b.CompanyId)
            .FirstOrDefaultAsync(cancellationToken);

        var entity = new AccessControlPlant
        {
            CompanyId = branchCompanyId,
            BranchId = request.Dto.BranchId,
            PlantCode = request.Dto.PlantCode.Trim(),
            PlantName = request.Dto.PlantName.Trim(),
            Address1 = request.Dto.Address1?.Trim(),
            StateId = request.Dto.StateId,
            City = request.Dto.City?.Trim(),
            Pincode = request.Dto.Pincode?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Plant.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Plant created successfully.");
    }
}
