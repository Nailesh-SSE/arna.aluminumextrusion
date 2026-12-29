using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Commands;

public record UpdateMeltingRawMaterialCommand(MeltingRawMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateMeltingRawMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateMeltingRawMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateMeltingRawMaterialCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingRawMaterial
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingRawMaterial record not found in your scope.");

        entity.MeltingBatchId = request.Dto.MeltingBatchId;
        entity.ItemId = request.Dto.ItemId;
        entity.RawMaterialLotId = request.Dto.RawMaterialLotId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.ScrapRecoveryId = request.Dto.ScrapRecoveryId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingRawMaterial updated successfully.");
    }
}