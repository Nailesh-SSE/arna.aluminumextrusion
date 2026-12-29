using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;

public record UpdatePackingMaterialUsageCommand(PackingMaterialUsageRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingMaterialUsageCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingMaterialUsageCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingMaterialUsageCommand request, CancellationToken ct)
    {
        var entity = await context.PackingMaterialUsage
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingMaterialUsage record not found in your scope.");

        entity.BundleId = request.Dto.BundleId;
        entity.PackingMaterialId = request.Dto.PackingMaterialId;
        entity.StockBalanceId = request.Dto.StockBalanceId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.RequestKey = request.Dto.RequestKey;
        entity.ReversalOfUsageId = request.Dto.ReversalOfUsageId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingMaterialUsage updated successfully.");
    }
}