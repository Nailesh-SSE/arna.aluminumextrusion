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

public class UpdateTemperCommand : IRequest<Result>
{
    public UpdateTemperDto Dto { get; set; } = new();

    public UpdateTemperCommand() { }
    public UpdateTemperCommand(UpdateTemperDto dto) => Dto = dto;
}

public class UpdateTemperCommandHandler : IRequestHandler<UpdateTemperCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateTemperCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateTemperCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Temper
            .FirstOrDefaultAsync(t => t.Id == request.Dto.Id && !t.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Temper not found.");

        var exists = await _context.Temper
            .AnyAsync(t => t.BranchId == request.Dto.BranchId &&
                           t.TemperCode.ToLower() == request.Dto.TemperCode.Trim().ToLower() &&
                           t.Id != request.Dto.Id &&
                           !t.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another temper with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.TemperCode = request.Dto.TemperCode.Trim().ToUpper();
        entity.TemperName = request.Dto.TemperName.Trim();
        entity.TemperType = request.Dto.TemperType?.Trim();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Temper updated successfully.");
    }
}
