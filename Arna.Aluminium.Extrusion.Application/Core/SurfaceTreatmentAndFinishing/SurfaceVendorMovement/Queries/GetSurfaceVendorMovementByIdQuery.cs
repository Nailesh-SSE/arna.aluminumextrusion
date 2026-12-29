using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Queries;

public record GetSurfaceVendorMovementByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<SurfaceVendorMovementRecordDto>>;

public sealed class GetSurfaceVendorMovementByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSurfaceVendorMovementByIdQuery, Result<SurfaceVendorMovementRecordDto>>
{
    public async Task<Result<SurfaceVendorMovementRecordDto>> Handle(GetSurfaceVendorMovementByIdQuery request, CancellationToken ct)
    {
        var query = context.SurfaceVendorMovement.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new SurfaceVendorMovementRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                SurfaceTreatmentItemId = e.SurfaceTreatmentItemId,
                MovementType = e.MovementType,
                DispatchId = e.DispatchId,
                DocumentNo = e.DocumentNo,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                MovementDateTime = e.MovementDateTime,
                PerformedByUserId = e.PerformedByUserId,
                RequestKey = e.RequestKey,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<SurfaceVendorMovementRecordDto>.Success(dto)
            : Result<SurfaceVendorMovementRecordDto>.Failure("SurfaceVendorMovement record not found.");
    }
}