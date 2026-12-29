using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Commands;

public record UpdateSurfaceVendorMovementCommand(SurfaceVendorMovementRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateSurfaceVendorMovementCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateSurfaceVendorMovementCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateSurfaceVendorMovementCommand request, CancellationToken ct)
    {
        var entity = await context.SurfaceVendorMovement
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("SurfaceVendorMovement record not found in your scope.");

        entity.SurfaceTreatmentItemId = request.Dto.SurfaceTreatmentItemId;
        entity.MovementType = request.Dto.MovementType;
        entity.DispatchId = request.Dto.DispatchId;
        entity.DocumentNo = request.Dto.DocumentNo;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.MovementDateTime = request.Dto.MovementDateTime;
        entity.PerformedByUserId = request.Dto.PerformedByUserId;
        entity.RequestKey = request.Dto.RequestKey;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceVendorMovement updated successfully.");
    }
}