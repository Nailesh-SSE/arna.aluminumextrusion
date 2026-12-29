using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Queries;

public record GetSurfaceVendorMovementsQuery(int SurfaceTreatmentItemId = 0, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<SurfaceVendorMovementDto>>;

public sealed class GetSurfaceVendorMovementsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSurfaceVendorMovementsQuery, List<SurfaceVendorMovementDto>>
{
    public async Task<List<SurfaceVendorMovementDto>> Handle(GetSurfaceVendorMovementsQuery request, CancellationToken ct)
    {
        var query = context.SurfaceVendorMovement.AsNoTracking().Where(m => !m.IsDelete);
        if (request.SurfaceTreatmentItemId > 0) query = query.Where(m => m.SurfaceTreatmentItemId == request.SurfaceTreatmentItemId);
        if (request.CompanyId > 0) query = query.Where(m => m.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(m => m.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(m => m.PlantId == request.PlantId);

        return await query.OrderByDescending(m => m.Id)
            .Select(m => new SurfaceVendorMovementDto
            {
                Id = m.Id,
                SurfaceTreatmentItemId = m.SurfaceTreatmentItemId,
                MovementType = m.MovementType,
                DispatchId = m.DispatchId,
                DocumentNo = m.DocumentNo,
                Quantity = m.Quantity,
                Weight = m.Weight,
                MovementDateTime = m.MovementDateTime
            }).Take(200).ToListAsync(ct);
    }
}
