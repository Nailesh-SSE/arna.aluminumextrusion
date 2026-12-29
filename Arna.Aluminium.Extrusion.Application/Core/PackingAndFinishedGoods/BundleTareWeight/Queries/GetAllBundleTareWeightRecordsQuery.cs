using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleTareWeight.Queries;

public record GetAllBundleTareWeightRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<BundleTareWeightRecordDto>>;

public sealed class GetAllBundleTareWeightRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllBundleTareWeightRecordsQuery, List<BundleTareWeightRecordDto>>
{
    public async Task<List<BundleTareWeightRecordDto>> Handle(GetAllBundleTareWeightRecordsQuery request, CancellationToken ct)
    {
        var query = context.BundleTareWeight.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new BundleTareWeightRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleId = e.BundleId,
                PackingMaterialId = e.PackingMaterialId,
                Weight = e.Weight,
                UomId = e.UomId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}