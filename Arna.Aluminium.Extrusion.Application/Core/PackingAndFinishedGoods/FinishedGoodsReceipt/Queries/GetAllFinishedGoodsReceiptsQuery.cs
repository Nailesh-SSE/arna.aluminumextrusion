using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Queries;

public record GetAllFinishedGoodsReceiptsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<FinishedGoodsReceiptDto>>;

public sealed class GetAllFinishedGoodsReceiptsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllFinishedGoodsReceiptsQuery, List<FinishedGoodsReceiptDto>>
{
    public async Task<List<FinishedGoodsReceiptDto>> Handle(GetAllFinishedGoodsReceiptsQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsReceipt.AsNoTracking().Where(r => !r.IsDelete);
        if (request.CompanyId > 0) query = query.Where(r => r.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(r => r.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(r => r.PlantId == request.PlantId);

        return await query.OrderByDescending(r => r.Id)
            .Select(r => new FinishedGoodsReceiptDto
            {
                Id = r.Id,
                ReceiptNo = r.ReceiptNo,
                ProductionOrderId = r.ProductionOrderId,
                WarehouseId = r.WarehouseId,
                WarehouseLocationId = r.WarehouseLocationId,
                ReceiptDateTime = r.ReceiptDateTime,
                StatusId = r.StatusId,
                ItemCount = context.FinishedGoodsReceiptItem.Count(i => i.FinishedGoodsReceiptId == r.Id && !i.IsDelete)
            }).Take(200).ToListAsync(ct);
    }
}
