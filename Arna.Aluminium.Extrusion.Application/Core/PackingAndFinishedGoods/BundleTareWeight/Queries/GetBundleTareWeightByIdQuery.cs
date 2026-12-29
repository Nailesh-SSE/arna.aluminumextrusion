using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleTareWeight.Queries;

public record GetBundleTareWeightByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<BundleTareWeightRecordDto>>;

public sealed class GetBundleTareWeightByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBundleTareWeightByIdQuery, Result<BundleTareWeightRecordDto>>
{
    public async Task<Result<BundleTareWeightRecordDto>> Handle(GetBundleTareWeightByIdQuery request, CancellationToken ct)
    {
        var query = context.BundleTareWeight.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<BundleTareWeightRecordDto>.Success(dto)
            : Result<BundleTareWeightRecordDto>.Failure("BundleTareWeight record not found.");
    }
}