using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Bundle.Queries;

public record GetAllBundleRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<BundleRecordDto>>;

public sealed class GetAllBundleRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllBundleRecordsQuery, List<BundleRecordDto>>
{
    public async Task<List<BundleRecordDto>> Handle(GetAllBundleRecordsQuery request, CancellationToken ct)
    {
        var query = context.Bundle.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new BundleRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleNo = e.BundleNo,
                PackingOrderId = e.PackingOrderId,
                SalesOrderItemId = e.SalesOrderItemId,
                ProductionBatchId = e.ProductionBatchId,
                ItemId = e.ItemId,
                PackingSpecificationId = e.PackingSpecificationId,
                ProfileId = e.ProfileId,
                CustomerId = e.CustomerId,
                PackingTypeId = e.PackingTypeId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                NetWeight = e.NetWeight,
                GrossWeight = e.GrossWeight,
                StatusId = e.StatusId,
                BarcodeId = e.BarcodeId,
                PackedByUserId = e.PackedByUserId,
                PackedOn = e.PackedOn,
                PackingOrderItemId = e.PackingOrderItemId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}