using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Helpers;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Commands;

public record ReleaseApprovedQualityLinesCommand(ReleaseQualityLinesDto Dto) : IRequest<Result>;

public class ReleaseApprovedQualityLinesCommandValidator : AbstractValidator<ReleaseApprovedQualityLinesCommand>
{
    public ReleaseApprovedQualityLinesCommandValidator()
    {
        RuleFor(x => x.Dto.QualityCheckId).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.QualityCheckItemIds).NotEmpty().WithMessage("Select at least one accepted line to release.");
    }
}

public class ReleaseApprovedQualityLinesCommandHandler : IRequestHandler<ReleaseApprovedQualityLinesCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public ReleaseApprovedQualityLinesCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(ReleaseApprovedQualityLinesCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var qc = await _context.QualityCheck
            .FirstOrDefaultAsync(q => q.Id == dto.QualityCheckId && q.BranchId == dto.BranchId && !q.IsDelete, cancellationToken);
        if (qc == null)
            return Result.Failure("Quality Check record not found.");

        if (dto.PlantId > 0 && qc.PlantId != dto.PlantId)
            return Result.Failure("Quality Check does not belong to the selected plant.");

        var selectedItems = await _context.QualityCheckItem
            .Where(i => i.QualityCheckId == qc.Id
                        && dto.QualityCheckItemIds.Contains(i.Id)
                        && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        if (selectedItems.Count == 0)
            return Result.Failure("No matching quality check lines found to release.");

        var passedStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == qc.BranchId && s.StatusGroup == "QUALITY" && s.StatusCode == "PASSED" && !s.IsDelete, cancellationToken);
        var partialStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == qc.BranchId && s.StatusGroup == "QUALITY" && s.StatusCode == "PARTIAL_PASS" && !s.IsDelete, cancellationToken);
        var inProgressStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == qc.BranchId && s.StatusGroup == "QUALITY" && s.StatusCode == "IN_PROGRESS" && !s.IsDelete, cancellationToken);

        var actor = dto.ReleasedByUserId > 0 ? dto.ReleasedByUserId : 1;
        var now = DateTime.UtcNow;
        var releasedMessages = new List<string>();

        foreach (var item in selectedItems)
        {
            if (item.IsReleasedToStock)
                continue;

            if (item.AcceptedQuantity <= 0m)
                return Result.Failure($"Line {item.LineNo} has zero Accepted Quantity. Record Accepted Quantity before releasing.");

            if (item.Disposition == "PENDING")
                item.Disposition = item.RejectedQuantity > 0m ? "PARTIAL_ACCEPT_AND_RETURN" : "ACCEPT_TO_STOCK";

            if (item.RejectedQuantity > 0m && partialStatus != null)
                item.StatusId = partialStatus.Id;
            else if (passedStatus != null)
                item.StatusId = passedStatus.Id;

            var relResult = await QualityReleaseHelper.ReleaseLineToInventoryAsync(_context, qc, item, actor, cancellationToken);
            if (!relResult.IsSuccess)
                return relResult;

            releasedMessages.Add(relResult.Message);
        }

        if (releasedMessages.Count == 0)
            return Result.Failure("All selected lines have already been released to inventory.");

        if (inProgressStatus != null)
        {
            var allItems = await _context.QualityCheckItem.AsNoTracking()
                .Where(i => i.QualityCheckId == qc.Id && !i.IsDelete)
                .ToListAsync(cancellationToken);

            // Only auto-finalize if every line is 100% accepted & released; keep IN_PROGRESS whenever any rejected quantity awaits CompleteQualityCheck/InwardReturn.
            var allFullyAcceptedAndReleased = allItems.All(i => i.IsReleasedToStock && i.RejectedQuantity <= 0m && i.Disposition == "ACCEPT_TO_STOCK");
            if (allFullyAcceptedAndReleased && passedStatus != null)
                qc.StatusId = passedStatus.Id;
            else
                qc.StatusId = inProgressStatus.Id;

            qc.UpdatedBy = actor;
            qc.UpdatedOn = now;
            await _context.SaveChangesAsync(cancellationToken);
        }

        await QualityReleaseHelper.SyncGoodsReceiptStatusFromQualityAsync(_context, qc, actor, cancellationToken);

        return Result.Success(string.Join(" | ", releasedMessages));
    }
}
