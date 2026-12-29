using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public class CreateUomCommand : IRequest<Result<int>>
{
    public CreateUomDto Dto { get; set; } = new();

    public CreateUomCommand() { }
    public CreateUomCommand(CreateUomDto dto) => Dto = dto;
}

public class CreateUomCommandHandler : IRequestHandler<CreateUomCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateUomCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateUomCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Uom
            .AnyAsync(u => u.BranchId == request.Dto.BranchId &&
                           u.UomCode.ToLower() == request.Dto.UomCode.Trim().ToLower() &&
                           !u.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A UOM with this code already exists for the branch.");

        if (request.Dto.IsBaseUnit)
        {
            var hasBaseUnit = await _context.Uom
                .AnyAsync(u => u.BranchId == request.Dto.BranchId &&
                               u.UomCategory.ToLower() == request.Dto.UomCategory.Trim().ToLower() &&
                               u.IsBaseUnit && !u.IsDelete, cancellationToken);

            if (hasBaseUnit)
                return Result<int>.Failure($"A base unit already exists for the {request.Dto.UomCategory} category.");
        }

        var entity = new Domain.Entities.Core.Uom
        {
            BranchId = request.Dto.BranchId,
            UomCode = request.Dto.UomCode.Trim().ToUpper(),
            UomName = request.Dto.UomName.Trim(),
            UomCategory = request.Dto.UomCategory.Trim().ToUpper(),
            IsBaseUnit = request.Dto.IsBaseUnit,
            ConversionFactorToBase = request.Dto.IsBaseUnit ? 1m : (request.Dto.ConversionFactorToBase > 0 ? request.Dto.ConversionFactorToBase : 1m),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Uom.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "UOM created successfully.");
    }
}
