using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Queries;

public record GetFinishedGoodsReceiptByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<FinishedGoodsReceiptRecordDto>>;

public sealed class GetFinishedGoodsReceiptByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetFinishedGoodsReceiptByIdQuery, Result<FinishedGoodsReceiptRecordDto>>
{
    public async Task<Result<FinishedGoodsReceiptRecordDto>> Handle(GetFinishedGoodsReceiptByIdQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsReceipt.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<FinishedGoodsReceiptRecordDto>.Success(dto)
            : Result<FinishedGoodsReceiptRecordDto>.Failure("FinishedGoodsReceipt record not found.");
    }
}