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

public class UpdateTreatmentMasterCommand : IRequest<Result>
{
    public UpdateTreatmentMasterDto Dto { get; set; } = new();

    public UpdateTreatmentMasterCommand() { }
    public UpdateTreatmentMasterCommand(UpdateTreatmentMasterDto dto) => Dto = dto;
}

public class UpdateTreatmentMasterCommandHandler : IRequestHandler<UpdateTreatmentMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateTreatmentMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateTreatmentMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TreatmentMaster
            .FirstOrDefaultAsync(t => t.Id == request.Dto.Id && !t.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Treatment not found.");

        var exists = await _context.TreatmentMaster
            .AnyAsync(t => t.BranchId == request.Dto.BranchId &&
                           t.TreatmentCode.ToLower() == request.Dto.TreatmentCode.Trim().ToLower() &&
                           t.Id != request.Dto.Id &&
                           !t.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another treatment with this code already exists for the branch.");

        entity.BranchId = request.Dto.BranchId;
        entity.TreatmentCode = request.Dto.TreatmentCode.Trim().ToUpper();
        entity.TreatmentName = request.Dto.TreatmentName.Trim();
        entity.Description = request.Dto.Description?.Trim();
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Treatment updated successfully.");
    }
}
