using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Commands;

public record UpdateSurfaceTreatmentItemCommand(SurfaceTreatmentItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateSurfaceTreatmentItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateSurfaceTreatmentItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateSurfaceTreatmentItemCommand request, CancellationToken ct)
    {
        var entity = await context.SurfaceTreatmentItem
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("SurfaceTreatmentItem record not found in your scope.");

        entity.SurfaceTreatmentOrderId = request.Dto.SurfaceTreatmentOrderId;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.InputQuantity = request.Dto.InputQuantity;
        entity.InputWeight = request.Dto.InputWeight;
        entity.RequiredColourCode = request.Dto.RequiredColourCode;
        entity.OutputQuantity = request.Dto.OutputQuantity;
        entity.OutputWeight = request.Dto.OutputWeight;
        entity.SourceWIPBatchId = request.Dto.SourceWIPBatchId;
        entity.UomId = request.Dto.UomId;
        entity.OutputWIPBatchId = request.Dto.OutputWIPBatchId;
        entity.ProductionRejectionId = request.Dto.ProductionRejectionId;
        entity.CoatingWeight = request.Dto.CoatingWeight;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceTreatmentItem updated successfully.");
    }
}