using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Queries;

public record GetPackingMaterialUsageByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingMaterialUsageRecordDto>>;

public sealed class GetPackingMaterialUsageByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingMaterialUsageByIdQuery, Result<PackingMaterialUsageRecordDto>>
{
    public async Task<Result<PackingMaterialUsageRecordDto>> Handle(GetPackingMaterialUsageByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingMaterialUsage.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingMaterialUsageRecordDto>.Success(dto)
            : Result<PackingMaterialUsageRecordDto>.Failure("PackingMaterialUsage record not found.");
    }
}