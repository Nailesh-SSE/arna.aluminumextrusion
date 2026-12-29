using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Queries;

public record GetAllFinishedGoodsTransactionRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<FinishedGoodsTransactionRecordDto>>;

public sealed class GetAllFinishedGoodsTransactionRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllFinishedGoodsTransactionRecordsQuery, List<FinishedGoodsTransactionRecordDto>>
{
    public async Task<List<FinishedGoodsTransactionRecordDto>> Handle(GetAllFinishedGoodsTransactionRecordsQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsTransaction.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new FinishedGoodsTransactionRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleId = e.BundleId,
                TransactionType = e.TransactionType,
                FromLocationId = e.FromLocationId,
                ToLocationId = e.ToLocationId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                TransactionDate = e.TransactionDate,
                PerformedByUserId = e.PerformedByUserId,
                WarehouseId = e.WarehouseId,
                FinishedGoodsReceiptItemId = e.FinishedGoodsReceiptItemId,
                ReversalOfTransactionId = e.ReversalOfTransactionId,
                RequestKey = e.RequestKey,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}