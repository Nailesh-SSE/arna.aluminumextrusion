using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Commands;

public record UpdateReworkOrderCommand(ReworkOrderRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateReworkOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateReworkOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateReworkOrderCommand request, CancellationToken ct)
    {
        var entity = await context.ReworkOrder
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("ReworkOrder record not found in your scope.");

        entity.ReworkNo = request.Dto.ReworkNo;
        entity.NonConformanceId = request.Dto.NonConformanceId;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.ReworkProcessId = request.Dto.ReworkProcessId;
        entity.PlannedQuantity = request.Dto.PlannedQuantity;
        entity.PlannedByUserId = request.Dto.PlannedByUserId;
        entity.StatusId = request.Dto.StatusId;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.UomId = request.Dto.UomId;
        entity.PlannedWeight = request.Dto.PlannedWeight;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ReworkOrder updated successfully.");
    }
}