using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleItem.Commands;

public record UpdateBundleItemCommand(BundleItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateBundleItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBundleItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateBundleItemCommand request, CancellationToken ct)
    {
        var entity = await context.BundleItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("BundleItem record not found in your scope.");

        entity.BundleId = request.Dto.BundleId;
        entity.PieceNo = request.Dto.PieceNo;
        entity.LengthMm = request.Dto.LengthMm;
        entity.Weight = request.Dto.Weight;
        entity.QualityStatusId = request.Dto.QualityStatusId;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BundleItem updated successfully.");
    }
}