using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Queries;

public record GetAllPackingMaterialUsageRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingMaterialUsageRecordDto>>;

public sealed class GetAllPackingMaterialUsageRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingMaterialUsageRecordsQuery, List<PackingMaterialUsageRecordDto>>
{
    public async Task<List<PackingMaterialUsageRecordDto>> Handle(GetAllPackingMaterialUsageRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingMaterialUsage.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new PackingMaterialUsageRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleId = e.BundleId,
                PackingMaterialId = e.PackingMaterialId,
                StockBalanceId = e.StockBalanceId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                RequestKey = e.RequestKey,
                ReversalOfUsageId = e.ReversalOfUsageId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}