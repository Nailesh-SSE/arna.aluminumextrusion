using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Queries;

public record GetWIPTransactionByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<WIPTransactionRecordDto>>;

public sealed class GetWIPTransactionByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetWIPTransactionByIdQuery, Result<WIPTransactionRecordDto>>
{
    public async Task<Result<WIPTransactionRecordDto>> Handle(GetWIPTransactionByIdQuery request, CancellationToken ct)
    {
        var query = context.WIPTransaction.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new WIPTransactionRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                WIPBatchId = e.WIPBatchId,
                TransactionType = e.TransactionType,
                FromProcessId = e.FromProcessId,
                ToProcessId = e.ToProcessId,
                FromLocationId = e.FromLocationId,
                ToLocationId = e.ToLocationId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                TransactionDate = e.TransactionDate,
                PerformedByUserId = e.PerformedByUserId,
                ReasonCodeId = e.ReasonCodeId,
                ReferenceNo = e.ReferenceNo,
                TransactionNo = e.TransactionNo,
                RelatedWIPBatchId = e.RelatedWIPBatchId,
                Direction = e.Direction,
                EventKey = e.EventKey,
                LegNo = e.LegNo,
                ProductionOperationId = e.ProductionOperationId,
                ProductionOutputId = e.ProductionOutputId,
                ProductionRejectionId = e.ProductionRejectionId,
                WIPTransferId = e.WIPTransferId,
                WIPTransferReceiptId = e.WIPTransferReceiptId,
                ReversalOfTransactionId = e.ReversalOfTransactionId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<WIPTransactionRecordDto>.Success(dto)
            : Result<WIPTransactionRecordDto>.Failure("WIPTransaction record not found.");
    }
}