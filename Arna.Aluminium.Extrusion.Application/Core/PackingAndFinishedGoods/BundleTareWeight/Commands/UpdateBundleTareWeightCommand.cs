using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleTareWeight.Commands;

public record UpdateBundleTareWeightCommand(BundleTareWeightRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateBundleTareWeightCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBundleTareWeightCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateBundleTareWeightCommand request, CancellationToken ct)
    {
        var entity = await context.BundleTareWeight
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("BundleTareWeight record not found in your scope.");

        entity.BundleId = request.Dto.BundleId;
        entity.PackingMaterialId = request.Dto.PackingMaterialId;
        entity.Weight = request.Dto.Weight;
        entity.UomId = request.Dto.UomId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BundleTareWeight updated successfully.");
    }
}