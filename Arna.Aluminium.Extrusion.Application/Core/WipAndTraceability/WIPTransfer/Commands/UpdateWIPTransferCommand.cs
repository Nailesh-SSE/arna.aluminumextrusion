using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Commands;

public record UpdateWIPTransferCommand(WIPTransferRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateWIPTransferCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateWIPTransferCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateWIPTransferCommand request, CancellationToken ct)
    {
        var entity = await context.WIPTransfer
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("WIPTransfer record not found in your scope.");

        entity.TransferNo = request.Dto.TransferNo;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.FromProductionOperationId = request.Dto.FromProductionOperationId;
        entity.ToProductionOperationId = request.Dto.ToProductionOperationId;
        entity.FromLocationId = request.Dto.FromLocationId;
        entity.ToLocationId = request.Dto.ToLocationId;
        entity.TransferQuantity = request.Dto.TransferQuantity;
        entity.UomId = request.Dto.UomId;
        entity.TransferWeight = request.Dto.TransferWeight;
        entity.TransferDateTime = request.Dto.TransferDateTime;
        entity.TransferredByUserId = request.Dto.TransferredByUserId;
        entity.StatusId = request.Dto.StatusId;
        entity.ReasonCodeId = request.Dto.ReasonCodeId;
        entity.RequestKey = request.Dto.RequestKey;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPTransfer updated successfully.");
    }
}