using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;

public class UpdatePackingTypeCommand : IRequest<Result>
{
    public UpdatePackingTypeDto Dto { get; set; } = new();

    public UpdatePackingTypeCommand() { }
    public UpdatePackingTypeCommand(UpdatePackingTypeDto dto) => Dto = dto;
}

public class UpdatePackingTypeCommandHandler : IRequestHandler<UpdatePackingTypeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdatePackingTypeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdatePackingTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.PackingType
            .FirstOrDefaultAsync(p => p.Id == request.Dto.Id && !p.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Packing type not found.");

        var exists = await _context.PackingType
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.PackingTypeCode.ToLower() == request.Dto.PackingTypeCode.Trim().ToLower() &&
                           p.Id != request.Dto.Id &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another packing type with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.PackingTypeCode = request.Dto.PackingTypeCode.Trim().ToUpper();
        entity.PackingTypeName = request.Dto.PackingTypeName.Trim();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Packing type updated successfully.");
    }
}
