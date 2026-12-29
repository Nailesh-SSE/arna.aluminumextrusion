using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionRegisters;

public record GetMyTransferReceiptsQuery(int AuthenticatedUserId, int AfterId)
    : IRequest<Result<List<TransferReceiptTaskDto>>>;

public sealed class GetMyTransferReceiptsHandler(IApplicationDbContext context, ICurrentUserService selection)
    : IRequestHandler<GetMyTransferReceiptsQuery, Result<List<TransferReceiptTaskDto>>>
{
    public async Task<Result<List<TransferReceiptTaskDto>>> Handle(GetMyTransferReceiptsQuery request, CancellationToken cancellationToken)
    {
        if (!await new ProductionAccess(context, selection).AllowsAsync(request.AuthenticatedUserId, 8, "RECEIVE", cancellationToken))
            return Result<List<TransferReceiptTaskDto>>.Failure("Receipt permission is required for this plant.");

        var operations = context.ProductionOperationOperator.AsNoTracking()
            .Where(worker => worker.BranchId == selection.BranchId && worker.PlantId == selection.PlantId)
            .Where(worker => worker.UserId == request.AuthenticatedUserId && worker.IsActive && !worker.IsDelete)
            .Select(worker => worker.ProductionOperationId);

        var dispatchedStatuses = context.StatusMaster.AsNoTracking()
            .Where(status => status.BranchId == selection.BranchId && status.StatusGroup == "WIP_TRANSFER" &&
                (status.StatusCode == "DISPATCHED" || status.StatusCode == "PARTIALLY_RECEIVED"))
            .Select(status => status.Id);

        var receipts = context.WIPTransferReceipt.AsNoTracking()
            .Where(receipt => receipt.CompanyId == selection.CompanyId && receipt.BranchId == selection.BranchId &&
                receipt.PlantId == selection.PlantId && !receipt.IsDelete && receipt.IsActive);

        var tasks = await context.WIPTransfer.AsNoTracking()
            .Where(transfer => transfer.CompanyId == selection.CompanyId && transfer.BranchId == selection.BranchId &&
                transfer.PlantId == selection.PlantId && transfer.Id > request.AfterId && transfer.IsActive && !transfer.IsDelete)
            .Where(transfer => operations.Contains(transfer.ToProductionOperationId) && dispatchedStatuses.Contains(transfer.StatusId))
            .Select(transfer => new { transfer.Id, transfer.TransferNo, transfer.ToProductionOperationId, transfer.UomId,
                Outstanding = transfer.TransferQuantity - (receipts.Where(receipt => receipt.WIPTransferId == transfer.Id)
                    .Sum(receipt => (decimal?)(receipt.ReversalOfReceiptId.HasValue ? -receipt.ReceivedQuantity : receipt.ReceivedQuantity)) ?? 0m) })
            .Where(task => task.Outstanding > 0)
            .OrderBy(task => task.Id).Take(50)
            .Select(task => new TransferReceiptTaskDto(task.Id, task.TransferNo, task.ToProductionOperationId, task.Outstanding, task.UomId))
            .ToListAsync(cancellationToken);
        return Result<List<TransferReceiptTaskDto>>.Success(tasks);
    }
}
