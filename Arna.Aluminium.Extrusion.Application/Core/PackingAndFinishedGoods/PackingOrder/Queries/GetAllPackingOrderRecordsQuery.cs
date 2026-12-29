using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Queries;

public record GetAllPackingOrderRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingOrderRecordDto>>;

public sealed class GetAllPackingOrderRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingOrderRecordsQuery, List<PackingOrderRecordDto>>
{
    public async Task<List<PackingOrderRecordDto>> Handle(GetAllPackingOrderRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingOrder.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new PackingOrderRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PackingOrderNo = e.PackingOrderNo,
                SalesOrderId = e.SalesOrderId,
                ProductionOrderId = e.ProductionOrderId,
                StatusId = e.StatusId,
                PlannedDate = e.PlannedDate,
                RequestKey = e.RequestKey,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}