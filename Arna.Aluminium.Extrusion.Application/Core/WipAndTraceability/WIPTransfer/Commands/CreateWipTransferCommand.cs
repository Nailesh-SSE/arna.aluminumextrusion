using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;

public record CreateWipTransferCommand(CreateWipTransferDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateWipTransferCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateWipTransferCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWipTransferCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.TransferQuantity <= 0) return Result<int>.Failure("Transfer quantity must be greater than zero.");

        if (dto.RequestKey != Guid.Empty)
        {
            var existing = await context.WIPTransfer.AsNoTracking()
                .FirstOrDefaultAsync(t => t.RequestKey == dto.RequestKey && t.BranchId == request.BranchId && !t.IsDelete, ct);
            if (existing != null) return Result<int>.Success(existing.Id, "WIP transfer already created (idempotent).");
        }

        var wip = await context.WIPBatch.AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == dto.SourceWIPBatchId && w.BranchId == request.BranchId && w.PlantId == request.PlantId && !w.IsDelete, ct);
        if (wip == null) return Result<int>.Failure("Source WIP batch not found in your scope.");
        if (dto.TransferQuantity > wip.Quantity) return Result<int>.Failure("Transfer quantity exceeds available WIP quantity.");

        var draftStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipTransfer, StatusConstants.Codes.Draft, ct);
        var transfer = new Domain.Entities.Core.WIPTransfer
        {
            CompanyId = wip.CompanyId, BranchId = wip.BranchId, PlantId = wip.PlantId,
            TransferNo = DownstreamScopeHelper.GenerateDocNo("WTR", wip.PlantId),
            SourceWIPBatchId = wip.Id, FromProductionOperationId = wip.ProductionOperationId, ToProductionOperationId = dto.ToProductionOperationId,
            FromLocationId = dto.FromLocationId ?? wip.WarehouseLocationId, ToLocationId = dto.ToLocationId,
            TransferQuantity = dto.TransferQuantity, TransferWeight = dto.TransferWeight, UomId = wip.UomId,
            ReasonCodeId = dto.ReasonCodeId, StatusId = draftStatus,
            RequestKey = dto.RequestKey == Guid.Empty ? Guid.NewGuid() : dto.RequestKey,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.WIPTransfer.Add(transfer);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(transfer.Id, $"WIP transfer {transfer.TransferNo} created.");
    }
}
