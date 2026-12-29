using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;

public record MarkInwardReturnReplacedCommand(MarkInwardReturnReplacedDto Dto) : IRequest<Result>;

public class MarkInwardReturnReplacedCommandHandler : IRequestHandler<MarkInwardReturnReplacedCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public MarkInwardReturnReplacedCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(MarkInwardReturnReplacedCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.InwardReturn
            .FirstOrDefaultAsync(r => r.Id == dto.Id && r.BranchId == dto.BranchId && !r.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Inward Return not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.StatusId && !s.IsDelete, cancellationToken);
        if (currentStatus == null || currentStatus.StatusCode != "DISPATCHED")
            return Result.Failure($"Only DISPATCHED returns can be marked replaced/settled. Current status: {currentStatus?.StatusName}.");

        var replacedStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == entity.BranchId && s.StatusGroup == "INWARD_RETURN" && s.StatusCode == "REPLACED" && !s.IsDelete, cancellationToken);
        if (replacedStatus == null)
            return Result.Failure("INWARD_RETURN / REPLACED status not found.");

        var actor = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        entity.StatusId = replacedStatus.Id;
        if (!string.IsNullOrWhiteSpace(dto.Remarks))
            entity.Remarks = $"{entity.Remarks} | Replacement/Settlement: {dto.Remarks.Trim()}".Trim(' ', '|');
        entity.UpdatedBy = actor;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success($"Inward Return {entity.ReturnNo} closed as REPLACED / SETTLED.");
    }
}
