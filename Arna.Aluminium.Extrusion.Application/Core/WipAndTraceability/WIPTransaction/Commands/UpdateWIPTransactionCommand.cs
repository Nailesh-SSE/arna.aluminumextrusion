using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;

public record UpdateWIPTransactionCommand(WIPTransactionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateWIPTransactionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateWIPTransactionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateWIPTransactionCommand request, CancellationToken ct)
    {
        var entity = await context.WIPTransaction
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("WIPTransaction record not found in your scope.");

        entity.WIPBatchId = request.Dto.WIPBatchId;
        entity.TransactionType = request.Dto.TransactionType;
        entity.FromProcessId = request.Dto.FromProcessId;
        entity.ToProcessId = request.Dto.ToProcessId;
        entity.FromLocationId = request.Dto.FromLocationId;
        entity.ToLocationId = request.Dto.ToLocationId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.TransactionDate = request.Dto.TransactionDate;
        entity.PerformedByUserId = request.Dto.PerformedByUserId;
        entity.ReasonCodeId = request.Dto.ReasonCodeId;
        entity.ReferenceNo = request.Dto.ReferenceNo;
        entity.TransactionNo = request.Dto.TransactionNo;
        entity.RelatedWIPBatchId = request.Dto.RelatedWIPBatchId;
        entity.Direction = request.Dto.Direction;
        entity.EventKey = request.Dto.EventKey;
        entity.LegNo = request.Dto.LegNo;
        entity.ProductionOperationId = request.Dto.ProductionOperationId;
        entity.ProductionOutputId = request.Dto.ProductionOutputId;
        entity.ProductionRejectionId = request.Dto.ProductionRejectionId;
        entity.WIPTransferId = request.Dto.WIPTransferId;
        entity.WIPTransferReceiptId = request.Dto.WIPTransferReceiptId;
        entity.ReversalOfTransactionId = request.Dto.ReversalOfTransactionId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPTransaction updated successfully.");
    }
}