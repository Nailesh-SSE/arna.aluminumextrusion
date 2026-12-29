using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Queries;

public record GetFinishedGoodsReceiptItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<FinishedGoodsReceiptItemRecordDto>>;

public sealed class GetFinishedGoodsReceiptItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetFinishedGoodsReceiptItemByIdQuery, Result<FinishedGoodsReceiptItemRecordDto>>
{
    public async Task<Result<FinishedGoodsReceiptItemRecordDto>> Handle(GetFinishedGoodsReceiptItemByIdQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsReceiptItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<FinishedGoodsReceiptItemRecordDto>.Success(dto)
            : Result<FinishedGoodsReceiptItemRecordDto>.Failure("FinishedGoodsReceiptItem record not found.");
    }
}