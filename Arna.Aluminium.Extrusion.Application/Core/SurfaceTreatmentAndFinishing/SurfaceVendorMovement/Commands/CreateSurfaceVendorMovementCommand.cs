using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Commands;

public record CreateSurfaceVendorMovementCommand(SurfaceVendorMovementRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateSurfaceVendorMovementCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateSurfaceVendorMovementCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSurfaceVendorMovementCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.SurfaceVendorMovement
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            SurfaceTreatmentItemId = request.Dto.SurfaceTreatmentItemId,
            MovementType = request.Dto.MovementType,
            DispatchId = request.Dto.DispatchId,
            DocumentNo = request.Dto.DocumentNo,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            MovementDateTime = request.Dto.MovementDateTime,
            PerformedByUserId = request.Dto.PerformedByUserId,
            RequestKey = request.Dto.RequestKey,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.SurfaceVendorMovement.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceVendorMovement created successfully.");
    }
}