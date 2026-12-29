using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Commands;

public record RecordSurfaceVendorMovementCommand(RecordSurfaceVendorMovementDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class RecordSurfaceVendorMovementCommandHandler(IApplicationDbContext context)
    : IRequestHandler<RecordSurfaceVendorMovementCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RecordSurfaceVendorMovementCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var type = (dto.MovementType ?? string.Empty).Trim().ToUpperInvariant();
        if (type != "DISPATCH" && type != "RETURN")
            return Result<int>.Failure("MovementType must be DISPATCH or RETURN.");
        if (dto.Quantity <= 0 || dto.Weight < 0)
            return Result<int>.Failure("Quantity must be positive and weight non-negative.");

        var dup = await context.SurfaceVendorMovement.AsNoTracking()
            .FirstOrDefaultAsync(m => m.PlantId == request.PlantId && m.RequestKey == dto.RequestKey && !m.IsDelete, ct);
        if (dup != null)
            return Result<int>.Success(dup.Id, $"Vendor movement '{dup.DocumentNo}' already recorded.");

        var item = await context.SurfaceTreatmentItem.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == dto.SurfaceTreatmentItemId && !i.IsDelete, ct);
        if (item == null || item.BranchId != request.BranchId || item.PlantId != request.PlantId)
            return Result<int>.Failure("Surface treatment item not found in your plant scope.");

        // T20: Cap returns strictly at outstanding dispatched quantity
        if (type == "RETURN")
        {
            if (!dto.DispatchId.HasValue || dto.DispatchId.Value <= 0)
                return Result<int>.Failure("DispatchId is required for vendor RETURN movements.");

            var dispatch = await context.SurfaceVendorMovement.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == dto.DispatchId.Value && m.SurfaceTreatmentItemId == item.Id && m.MovementType == "DISPATCH" && !m.IsDelete, ct);
            if (dispatch == null)
                return Result<int>.Failure("Referenced vendor dispatch not found.");

            var returnedSoFar = await context.SurfaceVendorMovement.AsNoTracking()
                .Where(m => m.DispatchId == dispatch.Id && m.MovementType == "RETURN" && !m.IsDelete)
                .SumAsync(m => (decimal?)m.Quantity, ct) ?? 0m;

            var outstanding = dispatch.Quantity - returnedSoFar;
            if (dto.Quantity > outstanding)
                return Result<int>.Failure($"Cannot return {dto.Quantity}; only {outstanding} remains outstanding at vendor.");
        }

        var move = new Domain.Entities.Core.SurfaceVendorMovement
        {
            CompanyId = item.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            SurfaceTreatmentItemId = item.Id,
            MovementType = type,
            DispatchId = type == "RETURN" ? dto.DispatchId : null,
            DocumentNo = DownstreamScopeHelper.GenerateDocNo(type == "DISPATCH" ? "VD" : "VR", request.PlantId),
            Quantity = dto.Quantity,
            UomId = item.UomId,
            Weight = dto.Weight,
            MovementDateTime = DateTime.UtcNow,
            PerformedByUserId = request.UserId,
            RequestKey = dto.RequestKey,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow
        };
        context.SurfaceVendorMovement.Add(move);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(move.Id, $"Vendor {type.ToLowerInvariant()} '{move.DocumentNo}' recorded.");
    }
}
