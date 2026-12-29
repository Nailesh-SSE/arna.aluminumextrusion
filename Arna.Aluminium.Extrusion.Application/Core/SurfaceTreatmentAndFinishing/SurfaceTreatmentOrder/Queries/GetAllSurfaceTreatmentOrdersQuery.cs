using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Queries;

public record GetAllSurfaceTreatmentOrdersQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<SurfaceTreatmentOrderDto>>;

public sealed class GetAllSurfaceTreatmentOrdersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllSurfaceTreatmentOrdersQuery, List<SurfaceTreatmentOrderDto>>
{
    public async Task<List<SurfaceTreatmentOrderDto>> Handle(GetAllSurfaceTreatmentOrdersQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentOrder.AsNoTracking().Where(s => !s.IsDelete);
        if (request.CompanyId > 0) query = query.Where(s => s.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(s => s.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(s => s.PlantId == request.PlantId);

        return await (from s in query
                      join st in context.StatusMaster.AsNoTracking() on s.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby s.Id descending
                      select new SurfaceTreatmentOrderDto
                      {
                          Id = s.Id,
                          OrderNo = s.OrderNo,
                          FinishMasterId = s.FinishMasterId,
                          TreatmentMasterId = s.TreatmentMasterId,
                          VendorSupplierId = s.VendorSupplierId,
                          ProductionOperationId = s.ProductionOperationId,
                          IsOutsourced = s.IsOutsourced,
                          RequiredDate = s.RequiredDate,
                          StatusId = s.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          ItemCount = context.SurfaceTreatmentItem.Count(i => i.SurfaceTreatmentOrderId == s.Id && !i.IsDelete)
                      }).Take(200).ToListAsync(ct);
    }
}
