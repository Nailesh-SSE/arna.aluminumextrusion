using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Commands;

public record UpdateQualityReleaseCommand(QualityReleaseRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityReleaseCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityReleaseCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityReleaseCommand request, CancellationToken ct)
    {
        var entity = await context.QualityRelease
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityRelease record not found in your scope.");

        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.ReleaseNo = request.Dto.ReleaseNo;
        entity.ReleaseDate = request.Dto.ReleaseDate;
        entity.ReleasedByUserId = request.Dto.ReleasedByUserId;
        entity.ReleasedQuantity = request.Dto.ReleasedQuantity;
        entity.ReleasedWeight = request.Dto.ReleasedWeight;
        entity.StatusId = request.Dto.StatusId;
        entity.QualityCheckId = request.Dto.QualityCheckId;
        entity.WIPBatchId = request.Dto.WIPBatchId;
        entity.UomId = request.Dto.UomId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityRelease updated successfully.");
    }
}