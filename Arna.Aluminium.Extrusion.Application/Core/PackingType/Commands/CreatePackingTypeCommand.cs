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

public class CreatePackingTypeCommand : IRequest<Result<int>>
{
    public CreatePackingTypeDto Dto { get; set; } = new();

    public CreatePackingTypeCommand() { }
    public CreatePackingTypeCommand(CreatePackingTypeDto dto) => Dto = dto;
}

public class CreatePackingTypeCommandHandler : IRequestHandler<CreatePackingTypeCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreatePackingTypeCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreatePackingTypeCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var exists = await _context.PackingType
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.PackingTypeCode.ToLower() == request.Dto.PackingTypeCode.Trim().ToLower() &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A packing type with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.PackingType
        {
            BranchId = request.Dto.BranchId,
            PackingTypeCode = request.Dto.PackingTypeCode.Trim().ToUpper(),
            PackingTypeName = request.Dto.PackingTypeName.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.PackingType.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Packing type created successfully.");
    }
}
