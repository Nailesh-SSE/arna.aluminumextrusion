using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Commands;

public record UpdateCastingBatchCommand(CastingBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateCastingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateCastingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateCastingBatchCommand request, CancellationToken ct)
    {
        var entity = await context.CastingBatch
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("CastingBatch record not found in your scope.");

        entity.BatchNo = request.Dto.BatchNo;
        entity.MachineId = request.Dto.MachineId;
        entity.AlloyId = request.Dto.AlloyId;
        entity.Diameter = request.Dto.Diameter;
        entity.Weight = request.Dto.Weight;
        entity.StartTime = request.Dto.StartTime;
        entity.EndTime = request.Dto.EndTime;
        entity.OperatorUserId = request.Dto.OperatorUserId;
        entity.StatusId = request.Dto.StatusId;
        entity.BilletCastMasterId = request.Dto.BilletCastMasterId;
        entity.NoOfBillets = request.Dto.NoOfBillets;
        entity.WarehouseLocationId = request.Dto.WarehouseLocationId;
        entity.OutputQuantity = request.Dto.OutputQuantity;
        entity.OutputUomId = request.Dto.OutputUomId;
        entity.LossWeight = request.Dto.LossWeight;
        entity.OutputLotId = request.Dto.OutputLotId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "CastingBatch updated successfully.");
    }
}