using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;

public record UpdateScrapRecoveryCommand(ScrapRecoveryRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateScrapRecoveryCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateScrapRecoveryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateScrapRecoveryCommand request, CancellationToken ct)
    {
        var entity = await context.ScrapRecovery
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("ScrapRecovery record not found in your scope.");

        entity.ProductionRejectionId = request.Dto.ProductionRejectionId;
        entity.DestinationItemId = request.Dto.DestinationItemId;
        entity.RecoveryNo = request.Dto.RecoveryNo;
        entity.WIPBatchId = request.Dto.WIPBatchId;
        entity.RecoveryQuantity = request.Dto.RecoveryQuantity;
        entity.UomId = request.Dto.UomId;
        entity.RecoveryWeight = request.Dto.RecoveryWeight;
        entity.WarehouseLocationId = request.Dto.WarehouseLocationId;
        entity.RecoveryDateTime = request.Dto.RecoveryDateTime;
        entity.RecoveredByUserId = request.Dto.RecoveredByUserId;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ScrapRecovery updated successfully.");
    }
}