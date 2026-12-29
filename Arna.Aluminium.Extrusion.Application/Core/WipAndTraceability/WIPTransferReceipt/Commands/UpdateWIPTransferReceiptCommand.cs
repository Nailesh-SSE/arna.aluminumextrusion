using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;

public record UpdateWIPTransferReceiptCommand(WIPTransferReceiptRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateWIPTransferReceiptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateWIPTransferReceiptCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateWIPTransferReceiptCommand request, CancellationToken ct)
    {
        var entity = await context.WIPTransferReceipt
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("WIPTransferReceipt record not found in your scope.");

        entity.ReceiptNo = request.Dto.ReceiptNo;
        entity.WIPTransferId = request.Dto.WIPTransferId;
        entity.DestinationWIPBatchId = request.Dto.DestinationWIPBatchId;
        entity.ReceivedQuantity = request.Dto.ReceivedQuantity;
        entity.UomId = request.Dto.UomId;
        entity.ReceivedWeight = request.Dto.ReceivedWeight;
        entity.ReceivedByUserId = request.Dto.ReceivedByUserId;
        entity.ReceivedDateTime = request.Dto.ReceivedDateTime;
        entity.ReasonCodeId = request.Dto.ReasonCodeId;
        entity.RequestKey = request.Dto.RequestKey;
        entity.ReversalOfReceiptId = request.Dto.ReversalOfReceiptId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPTransferReceipt updated successfully.");
    }
}