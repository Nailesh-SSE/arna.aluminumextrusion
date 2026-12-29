using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Queries;

public record GetAllFinishedGoodsReceiptRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<FinishedGoodsReceiptRecordDto>>;

public sealed class GetAllFinishedGoodsReceiptRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllFinishedGoodsReceiptRecordsQuery, List<FinishedGoodsReceiptRecordDto>>
{
    public async Task<List<FinishedGoodsReceiptRecordDto>> Handle(GetAllFinishedGoodsReceiptRecordsQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsReceipt.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new FinishedGoodsReceiptRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ReceiptNo = e.ReceiptNo,
                ProductionOrderId = e.ProductionOrderId,
                WarehouseLocationId = e.WarehouseLocationId,
                ReceiptDateTime = e.ReceiptDateTime,
                StatusId = e.StatusId,
                ReceiptByUserId = e.ReceiptByUserId,
                WarehouseId = e.WarehouseId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}