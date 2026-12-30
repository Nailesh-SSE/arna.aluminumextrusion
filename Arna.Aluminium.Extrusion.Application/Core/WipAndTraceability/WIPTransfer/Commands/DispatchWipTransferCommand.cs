using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;

public record DispatchWipTransferCommand(int TransferId, int BranchId, int PlantId, int UserId) : IRequest<Result>;

public sealed class DispatchWipTransferCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DispatchWipTransferCommand, Result>
{
    public async Task<Result> Handle(DispatchWipTransferCommand request, CancellationToken ct)
    {
        return await context.ExecuteInTransactionAsync(async token =>
        {
            var transfer = await context.WIPTransfer
                .FirstOrDefaultAsync(t => t.Id == request.TransferId && !t.IsDelete, token);
            if (transfer == null || transfer.BranchId != request.BranchId || transfer.PlantId != request.PlantId)
                return Result.Failure("WIP transfer not found in your plant scope.");

            var draftStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipTransfer, StatusConstants.Codes.Draft, token);
            var pendingStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipTransfer, StatusConstants.Codes.Pending, token);
            var dispatchedStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipTransfer, StatusConstants.Codes.Dispatched, token);
            if (transfer.StatusId != pendingStatusId && transfer.StatusId != draftStatusId)
                return Result.Failure("Only draft or pending transfers can be dispatched.");

            var source = await context.WIPBatch.FirstOrDefaultAsync(w => w.Id == transfer.SourceWIPBatchId && !w.IsDelete, token);
            if (source == null || source.Quantity < transfer.TransferQuantity)
                return Result.Failure("Insufficient source WIP balance to dispatch.");

            var toOp = await context.ProductionOperation.AsNoTracking().FirstOrDefaultAsync(o => o.Id == transfer.ToProductionOperationId, token);

            source.Quantity -= transfer.TransferQuantity;
            source.Weight = Math.Max(0, source.Weight - transfer.TransferWeight);
            source.UpdatedBy = request.UserId;
            source.UpdatedOn = DateTime.UtcNow;

            transfer.StatusId = dispatchedStatusId;
            transfer.TransferDateTime = DateTime.UtcNow;
            transfer.TransferredByUserId = request.UserId;
            transfer.UpdatedBy = request.UserId;
            transfer.UpdatedOn = DateTime.UtcNow;

            context.WIPTransaction.Add(new Domain.Entities.Core.WIPTransaction
            {
                CompanyId = transfer.CompanyId,
                BranchId = request.BranchId,
                PlantId = request.PlantId,
                TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTR", request.PlantId),
                WIPBatchId = source.Id,
                TransactionType = "TRANSFER_OUT",
                Direction = "OUT",
                FromProcessId = source.ProcessId,
                ToProcessId = toOp?.ProcessId,
                FromLocationId = transfer.FromLocationId,
                ToLocationId = transfer.ToLocationId,
                Quantity = transfer.TransferQuantity,
                UomId = source.UomId,
                Weight = transfer.TransferWeight,
                TransactionDate = DateTime.UtcNow,
                PerformedByUserId = request.UserId,
                EventKey = Guid.NewGuid(),
                LegNo = 1,
                ProductionOperationId = source.ProductionOperationId,
                WIPTransferId = transfer.Id,
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow
            });

            await context.SaveChangesAsync(token);
            return Result.Success($"Transfer '{transfer.TransferNo}' dispatched.");
        }, ct);
    }
}
