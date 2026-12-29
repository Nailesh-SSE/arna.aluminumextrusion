using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Queries;

public record GetAllFinishedGoodsReceiptItemRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<FinishedGoodsReceiptItemRecordDto>>;

public sealed class GetAllFinishedGoodsReceiptItemRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllFinishedGoodsReceiptItemRecordsQuery, List<FinishedGoodsReceiptItemRecordDto>>
{
    public async Task<List<FinishedGoodsReceiptItemRecordDto>> Handle(GetAllFinishedGoodsReceiptItemRecordsQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsReceiptItem.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new FinishedGoodsReceiptItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                FinishedGoodsReceiptId = e.FinishedGoodsReceiptId,
                BundleId = e.BundleId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                QualityReleaseId = e.QualityReleaseId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}