using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;

public record ReceiveWipTransferCommand(ReceiveWipTransferDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class ReceiveWipTransferCommandHandler(IApplicationDbContext context)
    : IRequestHandler<ReceiveWipTransferCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ReceiveWipTransferCommand request, CancellationToken ct)
    {
        if (request.Dto.ReceivedQuantity <= 0 || request.Dto.ReceivedWeight < 0)
            return Result<int>.Failure("Received quantity must be greater than zero.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var dup = await context.WIPTransferReceipt.AsNoTracking()
                .FirstOrDefaultAsync(r => r.PlantId == request.PlantId && r.RequestKey == request.Dto.RequestKey && !r.IsDelete, token);
            if (dup != null)
                return Result<int>.Success(dup.Id, $"Receipt '{dup.ReceiptNo}' already posted.");

            var transfer = await context.WIPTransfer
                .FirstOrDefaultAsync(t => t.Id == request.Dto.WIPTransferId && !t.IsDelete && t.IsActive, token);
            if (transfer == null || transfer.BranchId != request.BranchId || transfer.PlantId != request.PlantId)
                return Result<int>.Failure("WIP transfer not found or inactive in your plant scope.");

            // Enforce dispatch gate: only DISPATCHED or PARTIALLY_RECEIVED transfers can be received
            var transferStatusCode = await context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == transfer.StatusId && !s.IsDelete)
                .Select(s => s.StatusCode)
                .FirstOrDefaultAsync(token);
            if (!string.Equals(transferStatusCode, StatusConstants.Codes.Dispatched, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(transferStatusCode, StatusConstants.Codes.PartiallyReceived, StringComparison.OrdinalIgnoreCase))
            {
                return Result<int>.Failure($"Cannot receive WIP transfer '{transfer.TransferNo}' in status '{transferStatusCode ?? "UNKNOWN"}'. Only DISPATCHED or PARTIALLY_RECEIVED transfers may be received.");
            }

            var receivedSoFar = await context.WIPTransferReceipt.AsNoTracking()
                .Where(r => r.WIPTransferId == transfer.Id && !r.IsDelete)
                .SumAsync(r => (decimal?)(r.ReversalOfReceiptId.HasValue ? -r.ReceivedQuantity : r.ReceivedQuantity), token) ?? 0m;

            var outstanding = transfer.TransferQuantity - receivedSoFar;
            // T09: Reject over-receipt without creating a new WIP portion
            if (request.Dto.ReceivedQuantity > outstanding)
                return Result<int>.Failure($"Cannot receive {request.Dto.ReceivedQuantity}; only {outstanding} remains in transit.");

            var source = await context.WIPBatch.AsNoTracking().FirstOrDefaultAsync(w => w.Id == transfer.SourceWIPBatchId, token);
            var toOp = await context.ProductionOperation.AsNoTracking().FirstOrDefaultAsync(o => o.Id == transfer.ToProductionOperationId, token);
            if (source == null || toOp == null)
                return Result<int>.Failure("Source WIP batch or destination operation missing.");

            var availStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, token);
            var partialStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipTransfer, StatusConstants.Codes.PartiallyReceived, token);
            var receivedStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipTransfer, StatusConstants.Codes.Received, token);

            var destWip = new Domain.Entities.Core.WIPBatch
            {
                CompanyId = transfer.CompanyId,
                BranchId = request.BranchId,
                PlantId = request.PlantId,
                WIPBatchNo = DownstreamScopeHelper.GenerateDocNo("WIP", request.PlantId),
                ProductionBatchId = source.ProductionBatchId,
                ProductionOperationId = toOp.Id,
                ProcessId = toOp.ProcessId,
                WarehouseLocationId = request.Dto.ToLocationId ?? transfer.ToLocationId,
                Quantity = request.Dto.ReceivedQuantity,
                UomId = transfer.UomId,
                Weight = request.Dto.ReceivedWeight,
                StatusId = availStatusId,
                ReceivedDateTime = DateTime.UtcNow,
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow
            };
            context.WIPBatch.Add(destWip);
            await context.SaveChangesAsync(token);

            var receipt = new Domain.Entities.Core.WIPTransferReceipt
            {
                CompanyId = transfer.CompanyId,
                BranchId = request.BranchId,
                PlantId = request.PlantId,
                ReceiptNo = DownstreamScopeHelper.GenerateDocNo("WRC", request.PlantId),
                WIPTransferId = transfer.Id,
                DestinationWIPBatchId = destWip.Id,
                ReceivedQuantity = request.Dto.ReceivedQuantity,
                UomId = transfer.UomId,
                ReceivedWeight = request.Dto.ReceivedWeight,
                ReceivedByUserId = request.UserId,
                ReceivedDateTime = DateTime.UtcNow,
                ReasonCodeId = request.Dto.ReasonCodeId,
                RequestKey = request.Dto.RequestKey,
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow
            };
            context.WIPTransferReceipt.Add(receipt);
            await context.SaveChangesAsync(token);

            context.WIPTransaction.Add(new Domain.Entities.Core.WIPTransaction
            {
                CompanyId = transfer.CompanyId,
                BranchId = request.BranchId,
                PlantId = request.PlantId,
                TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTR", request.PlantId),
                WIPBatchId = destWip.Id,
                RelatedWIPBatchId = source.Id,
                TransactionType = "TRANSFER_IN",
                Direction = "IN",
                FromProcessId = source.ProcessId,
                ToProcessId = toOp.ProcessId,
                FromLocationId = transfer.FromLocationId,
                ToLocationId = destWip.WarehouseLocationId,
                Quantity = request.Dto.ReceivedQuantity,
                UomId = transfer.UomId,
                Weight = request.Dto.ReceivedWeight,
                TransactionDate = DateTime.UtcNow,
                PerformedByUserId = request.UserId,
                EventKey = request.Dto.RequestKey,
                LegNo = 1,
                ProductionOperationId = toOp.Id,
                WIPTransferId = transfer.Id,
                WIPTransferReceiptId = receipt.Id,
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow
            });

            transfer.StatusId = (receivedSoFar + request.Dto.ReceivedQuantity) >= transfer.TransferQuantity
                ? receivedStatusId
                : partialStatusId;
            transfer.UpdatedBy = request.UserId;
            transfer.UpdatedOn = DateTime.UtcNow;

            await context.SaveChangesAsync(token);
            return Result<int>.Success(receipt.Id, $"Received {request.Dto.ReceivedQuantity} into WIP '{destWip.WIPBatchNo}'.");
        }, ct);
    }
}
