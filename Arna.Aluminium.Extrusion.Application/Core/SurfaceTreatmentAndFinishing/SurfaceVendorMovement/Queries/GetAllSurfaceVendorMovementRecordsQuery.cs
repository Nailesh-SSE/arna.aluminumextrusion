using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Queries;

public record GetAllSurfaceVendorMovementRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<SurfaceVendorMovementRecordDto>>;

public sealed class GetAllSurfaceVendorMovementRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllSurfaceVendorMovementRecordsQuery, List<SurfaceVendorMovementRecordDto>>
{
    public async Task<List<SurfaceVendorMovementRecordDto>> Handle(GetAllSurfaceVendorMovementRecordsQuery request, CancellationToken ct)
    {
        var query = context.SurfaceVendorMovement.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}