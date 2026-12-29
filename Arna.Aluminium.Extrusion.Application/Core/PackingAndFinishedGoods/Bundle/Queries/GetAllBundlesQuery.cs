using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Queries;

public record GetAllBundlesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<BundleDto>>;

public sealed class GetAllBundlesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllBundlesQuery, List<BundleDto>>
{
    public async Task<List<BundleDto>> Handle(GetAllBundlesQuery request, CancellationToken ct)
    {
        var query = context.Bundle.AsNoTracking().Where(b => !b.IsDelete);
        if (request.CompanyId > 0) query = query.Where(b => b.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(b => b.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(b => b.PlantId == request.PlantId);

        return await (from b in query
                      join st in context.StatusMaster.AsNoTracking() on b.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      join bc in context.BarcodeLabel.AsNoTracking() on b.BarcodeId equals bc.Id into bcg
                      from bc in bcg.DefaultIfEmpty()
                      orderby b.Id descending
                      select new BundleDto
                      {
                          Id = b.Id,
                          BundleNo = b.BundleNo,
                          PackingOrderId = b.PackingOrderId,
                          PackingOrderItemId = b.PackingOrderItemId,
                          ProductionBatchId = b.ProductionBatchId,
                          ItemId = b.ItemId,
                          Quantity = b.Quantity,
                          NetWeight = b.NetWeight,
                          GrossWeight = b.GrossWeight,
                          StatusId = b.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          BarcodeValue = bc != null ? bc.BarcodeValue : null
                      }).Take(200).ToListAsync(ct);
    }
}
