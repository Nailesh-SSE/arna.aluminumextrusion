using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;

public record ApproveInwardReturnCommand(ApproveInwardReturnDto Dto) : IRequest<Result>;

public class ApproveInwardReturnCommandHandler : IRequestHandler<ApproveInwardReturnCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public ApproveInwardReturnCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(ApproveInwardReturnCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.InwardReturn
            .FirstOrDefaultAsync(r => r.Id == dto.Id && r.BranchId == dto.BranchId && !r.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Inward Return not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == entity.StatusId && !s.IsDelete, cancellationToken);
        if (currentStatus == null || currentStatus.StatusCode != "DRAFT")
            return Result.Failure($"Only DRAFT returns can be approved. Current status: {currentStatus?.StatusName}.");

        var approvedStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == entity.BranchId && s.StatusGroup == "INWARD_RETURN" && s.StatusCode == "APPROVED" && !s.IsDelete, cancellationToken);
        if (approvedStatus == null)
            return Result.Failure("INWARD_RETURN / APPROVED status not found.");

        var actor = dto.ApprovedByUserId > 0 ? dto.ApprovedByUserId : 1;
        var now = DateTime.UtcNow;

        entity.StatusId = approvedStatus.Id;
        entity.ApprovedByUserId = actor;
        if (!string.IsNullOrWhiteSpace(dto.Remarks))
            entity.Remarks = dto.Remarks.Trim();
        entity.UpdatedBy = actor;
        entity.UpdatedOn = now;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success($"Inward Return {entity.ReturnNo} approved for dispatch.");
    }
}
