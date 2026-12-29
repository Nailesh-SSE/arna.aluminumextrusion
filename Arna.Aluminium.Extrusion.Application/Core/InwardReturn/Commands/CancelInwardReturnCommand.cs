using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;

public record CancelInwardReturnCommand(CancelInwardReturnDto Dto) : IRequest<Result>;

public class CancelInwardReturnCommandHandler : IRequestHandler<CancelInwardReturnCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CancelInwardReturnCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(CancelInwardReturnCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.InwardReturn
            .FirstOrDefaultAsync(r => r.Id == dto.Id && r.BranchId == dto.BranchId && !r.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Inward Return not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.StatusId && !s.IsDelete, cancellationToken);
        if (currentStatus != null && (currentStatus.StatusCode == "DISPATCHED" || currentStatus.StatusCode == "REPLACED"))
            return Result.Failure($"Cannot cancel a return in {currentStatus.StatusName} status.");

        var cancelStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == entity.BranchId && s.StatusGroup == "INWARD_RETURN" && s.StatusCode == "CANCELLED" && !s.IsDelete, cancellationToken);
        if (cancelStatus == null)
            return Result.Failure("INWARD_RETURN / CANCELLED status not found.");

        var actor = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        entity.StatusId = cancelStatus.Id;
        if (!string.IsNullOrWhiteSpace(dto.Remarks))
            entity.Remarks = dto.Remarks.Trim();
        entity.UpdatedBy = actor;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success($"Inward Return {entity.ReturnNo} cancelled.");
    }
}
