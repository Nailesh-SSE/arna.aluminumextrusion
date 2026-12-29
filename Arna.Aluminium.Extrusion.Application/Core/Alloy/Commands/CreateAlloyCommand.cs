using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;

public class CreateAlloyCommand : IRequest<Result<int>>
{
    public CreateAlloyDto Dto { get; set; } = new();

    public CreateAlloyCommand() { }
    public CreateAlloyCommand(CreateAlloyDto dto) => Dto = dto;
}

public class CreateAlloyCommandHandler : IRequestHandler<CreateAlloyCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateAlloyCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateAlloyCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var exists = await _context.Alloy
            .AnyAsync(a => a.BranchId == request.Dto.BranchId &&
                           a.AlloyCode.ToLower() == request.Dto.AlloyCode.Trim().ToLower() &&
                           !a.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("An alloy with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.Alloy
        {
            BranchId = request.Dto.BranchId,
            AlloyCode = request.Dto.AlloyCode.Trim().ToUpper(),
            AlloyName = request.Dto.AlloyName.Trim(),
            StandardName = request.Dto.StandardName?.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Alloy.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Alloy created successfully.");
    }
}
