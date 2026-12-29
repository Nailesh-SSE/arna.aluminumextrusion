using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;

public class CreateTreatmentMasterCommand : IRequest<Result<int>>
{
    public CreateTreatmentMasterDto Dto { get; set; } = new();

    public CreateTreatmentMasterCommand() { }
    public CreateTreatmentMasterCommand(CreateTreatmentMasterDto dto) => Dto = dto;
}

public class CreateTreatmentMasterCommandHandler : IRequestHandler<CreateTreatmentMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateTreatmentMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateTreatmentMasterCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var exists = await _context.TreatmentMaster
            .AnyAsync(t => t.BranchId == request.Dto.BranchId &&
                           t.TreatmentCode.ToLower() == request.Dto.TreatmentCode.Trim().ToLower() &&
                           !t.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A treatment with this code already exists for the branch.");

        var entity = new Domain.Entities.Core.TreatmentMaster
        {
            BranchId = request.Dto.BranchId,
            TreatmentCode = request.Dto.TreatmentCode.Trim().ToUpper(),
            TreatmentName = request.Dto.TreatmentName.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.TreatmentMaster.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Treatment created successfully.");
    }
}
