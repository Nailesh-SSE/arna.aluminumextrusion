using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Queries;

public record GetAllPackingOrdersQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingOrderDto>>;

public sealed class GetAllPackingOrdersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingOrdersQuery, List<PackingOrderDto>>
{
    public async Task<List<PackingOrderDto>> Handle(GetAllPackingOrdersQuery request, CancellationToken ct)
    {
        var query = context.PackingOrder.AsNoTracking().Where(p => !p.IsDelete);
        if (request.CompanyId > 0) query = query.Where(p => p.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(p => p.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(p => p.PlantId == request.PlantId);

        return await (from p in query
                      join st in context.StatusMaster.AsNoTracking() on p.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby p.Id descending
                      select new PackingOrderDto
                      {
                          Id = p.Id,
                          PackingOrderNo = p.PackingOrderNo,
                          ProductionOrderId = p.ProductionOrderId,
                          SalesOrderId = p.SalesOrderId,
                          PlannedDate = p.PlannedDate,
                          StatusId = p.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          ItemCount = context.PackingOrderItem.Count(i => i.PackingOrderId == p.Id && !i.IsDelete)
                      }).Take(200).ToListAsync(ct);
    }
}
