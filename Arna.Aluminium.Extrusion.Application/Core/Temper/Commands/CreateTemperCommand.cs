using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;

public class CreateTemperCommand : IRequest<Result<int>>
{
    public CreateTemperDto Dto { get; set; } = new();

    public CreateTemperCommand() { }
    public CreateTemperCommand(CreateTemperDto dto) => Dto = dto;
}

public class CreateTemperCommandHandler : IRequestHandler<CreateTemperCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateTemperCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateTemperCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var exists = await _context.Temper
            .AnyAsync(t => t.BranchId == request.Dto.BranchId &&
                           t.TemperCode.ToLower() == request.Dto.TemperCode.Trim().ToLower() &&
                           !t.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A temper with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.Temper
        {
            BranchId = request.Dto.BranchId,
            TemperCode = request.Dto.TemperCode.Trim().ToUpper(),
            TemperName = request.Dto.TemperName.Trim(),
            TemperType = request.Dto.TemperType?.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Temper.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Temper created successfully.");
    }
}
