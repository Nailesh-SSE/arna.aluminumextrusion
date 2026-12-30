using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;

public record CompleteReworkOrderCommand(
    CompleteReworkOrderDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class CompleteReworkOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CompleteReworkOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CompleteReworkOrderCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.GoodQuantity < 0 || dto.GoodWeight < 0 || dto.RejectedQuantity < 0 || dto.RejectedWeight < 0)
            return Result<int>.Failure("Rework output quantities and weights cannot be negative.");

        var rework = await context.ReworkOrder
            .FirstOrDefaultAsync(r => r.Id == dto.ReworkOrderId && r.BranchId == request.BranchId && r.PlantId == request.PlantId && !r.IsDelete, ct);
        if (rework == null)
            return Result<int>.Failure("Rework order not found in your scope.");

        var completedStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(
            context, request.BranchId, StatusConstants.Groups.ReworkOrder, StatusConstants.Codes.Completed, ct);
        if (rework.StatusId == completedStatus)
            return Result<int>.Failure("Rework order is already completed.");

        if (dto.GoodQuantity + dto.RejectedQuantity > rework.PlannedQuantity)
            return Result<int>.Failure("Good + Rejected quantity cannot exceed rework planned quantity.");

        if (dto.GoodWeight + dto.RejectedWeight > rework.PlannedWeight)
            return Result<int>.Failure("Good + Rejected weight cannot exceed rework planned weight.");

        var wip = await context.WIPBatch
            .FirstOrDefaultAsync(w => w.Id == rework.SourceWIPBatchId && !w.IsDelete, ct);

        rework.StatusId = completedStatus;
        rework.UpdatedBy = request.UserId;
        rework.UpdatedOn = DateTime.UtcNow;

        if (wip != null)
        {
            var availableStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(
                context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, ct);
            // Deduct only scrapped/rejected rework loss; preserve remaining non-reworked WIP balance
            wip.Quantity = Math.Max(0, wip.Quantity - dto.RejectedQuantity);
            wip.Weight = Math.Max(0, wip.Weight - dto.RejectedWeight);
            wip.StatusId = availableStatus;
            wip.UpdatedBy = request.UserId;
            wip.UpdatedOn = DateTime.UtcNow;

            if (dto.GoodQuantity > 0 || dto.GoodWeight > 0)
            {
                context.WIPTransaction.Add(new WIPTransaction
                {
                    CompanyId = rework.CompanyId,
                    BranchId = rework.BranchId,
                    PlantId = rework.PlantId,
                    WIPBatchId = wip.Id,
                    TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTX", rework.PlantId),
                    TransactionType = "REWORK_OUTPUT",
                    Direction = "IN",
                    Quantity = dto.GoodQuantity,
                    UomId = wip.UomId,
                    Weight = dto.GoodWeight,
                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserId = request.UserId,
                    ReferenceNo = rework.ReworkNo,
                    EventKey = Guid.NewGuid(),
                    LegNo = 1,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.UserId,
                    UpdatedOn = DateTime.UtcNow
                });
            }

            if (dto.RejectedQuantity > 0 || dto.RejectedWeight > 0)
            {
                context.WIPTransaction.Add(new WIPTransaction
                {
                    CompanyId = rework.CompanyId,
                    BranchId = rework.BranchId,
                    PlantId = rework.PlantId,
                    WIPBatchId = wip.Id,
                    TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTX", rework.PlantId),
                    TransactionType = "REWORK_SCRAP",
                    Direction = "OUT",
                    Quantity = dto.RejectedQuantity,
                    UomId = wip.UomId,
                    Weight = dto.RejectedWeight,
                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserId = request.UserId,
                    ReferenceNo = rework.ReworkNo,
                    EventKey = Guid.NewGuid(),
                    LegNo = 2,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.UserId,
                    UpdatedOn = DateTime.UtcNow
                });
            }
        }

        // Update linked NCR to CLOSED when rework completes
        var ncr = await context.NonConformance
            .FirstOrDefaultAsync(n => n.Id == rework.NonConformanceId && !n.IsDelete, ct);
        if (ncr != null)
        {
            ncr.StatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(
                context, request.BranchId, StatusConstants.Groups.NonConformance, StatusConstants.Codes.Closed, ct);
            ncr.Disposition = dto.RejectedWeight > 0 && dto.GoodWeight == 0 ? "SCRAP" : "REWORK_COMPLETED";
            ncr.UpdatedBy = request.UserId;
            ncr.UpdatedOn = DateTime.UtcNow;
        }

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(rework.Id, "Rework order completed.");
    }
}
