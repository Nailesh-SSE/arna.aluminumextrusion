using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;

public class UpdateAlloyCommand : IRequest<Result>
{
    public UpdateAlloyDto Dto { get; set; } = new();

    public UpdateAlloyCommand() { }
    public UpdateAlloyCommand(UpdateAlloyDto dto) => Dto = dto;
}

public class UpdateAlloyCommandHandler : IRequestHandler<UpdateAlloyCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateAlloyCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateAlloyCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Alloy
            .FirstOrDefaultAsync(a => a.Id == request.Dto.Id && !a.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Alloy not found.");

        var exists = await _context.Alloy
            .AnyAsync(a => a.BranchId == request.Dto.BranchId &&
                           a.AlloyCode.ToLower() == request.Dto.AlloyCode.Trim().ToLower() &&
                           a.Id != request.Dto.Id &&
                           !a.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another alloy with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.AlloyCode = request.Dto.AlloyCode.Trim().ToUpper();
        entity.AlloyName = request.Dto.AlloyName.Trim();
        entity.StandardName = request.Dto.StandardName?.Trim();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Alloy updated successfully.");
    }
}
