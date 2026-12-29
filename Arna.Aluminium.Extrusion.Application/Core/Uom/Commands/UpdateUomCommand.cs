using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public class UpdateUomCommand : IRequest<Result>
{
    public UpdateUomDto Dto { get; set; } = new();

    public UpdateUomCommand() { }
    public UpdateUomCommand(UpdateUomDto dto) => Dto = dto;
}

public class UpdateUomCommandHandler : IRequestHandler<UpdateUomCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateUomCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateUomCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Uom
            .FirstOrDefaultAsync(u => u.Id == request.Dto.Id && !u.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("UOM not found.");

        var exists = await _context.Uom
            .AnyAsync(u => u.BranchId == request.Dto.BranchId &&
                           u.UomCode.ToLower() == request.Dto.UomCode.Trim().ToLower() &&
                           u.Id != request.Dto.Id &&
                           !u.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another UOM with this code already exists for the branch.");

        if (request.Dto.IsBaseUnit)
        {
            var hasBaseUnit = await _context.Uom
                .AnyAsync(u => u.BranchId == request.Dto.BranchId &&
                               u.UomCategory.ToLower() == request.Dto.UomCategory.Trim().ToLower() &&
                               u.IsBaseUnit &&
                               u.Id != request.Dto.Id &&
                               !u.IsDelete, cancellationToken);

            if (hasBaseUnit)
                return Result.Failure($"Another base unit already exists for the {request.Dto.UomCategory} category.");
        }

        entity.BranchId = request.Dto.BranchId;
        entity.UomCode = request.Dto.UomCode.Trim().ToUpper();
        entity.UomName = request.Dto.UomName.Trim();
        entity.UomCategory = request.Dto.UomCategory.Trim().ToUpper();
        entity.IsBaseUnit = request.Dto.IsBaseUnit;
        entity.ConversionFactorToBase = request.Dto.IsBaseUnit ? 1m : (request.Dto.ConversionFactorToBase > 0 ? request.Dto.ConversionFactorToBase : 1m);
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("UOM updated successfully.");
    }
}
