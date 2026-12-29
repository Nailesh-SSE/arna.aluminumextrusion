using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Queries;

public record GetFinishedGoodsTransactionByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<FinishedGoodsTransactionRecordDto>>;

public sealed class GetFinishedGoodsTransactionByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetFinishedGoodsTransactionByIdQuery, Result<FinishedGoodsTransactionRecordDto>>
{
    public async Task<Result<FinishedGoodsTransactionRecordDto>> Handle(GetFinishedGoodsTransactionByIdQuery request, CancellationToken ct)
    {
        var query = context.FinishedGoodsTransaction.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<FinishedGoodsTransactionRecordDto>.Success(dto)
            : Result<FinishedGoodsTransactionRecordDto>.Failure("FinishedGoodsTransaction record not found.");
    }
}