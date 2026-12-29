using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Queries;

public record GetWIPTransferReceiptByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<WIPTransferReceiptRecordDto>>;

public sealed class GetWIPTransferReceiptByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetWIPTransferReceiptByIdQuery, Result<WIPTransferReceiptRecordDto>>
{
    public async Task<Result<WIPTransferReceiptRecordDto>> Handle(GetWIPTransferReceiptByIdQuery request, CancellationToken ct)
    {
        var query = context.WIPTransferReceipt.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new WIPTransferReceiptRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ReceiptNo = e.ReceiptNo,
                WIPTransferId = e.WIPTransferId,
                DestinationWIPBatchId = e.DestinationWIPBatchId,
                ReceivedQuantity = e.ReceivedQuantity,
                UomId = e.UomId,
                ReceivedWeight = e.ReceivedWeight,
                ReceivedByUserId = e.ReceivedByUserId,
                ReceivedDateTime = e.ReceivedDateTime,
                ReasonCodeId = e.ReasonCodeId,
                RequestKey = e.RequestKey,
                ReversalOfReceiptId = e.ReversalOfReceiptId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<WIPTransferReceiptRecordDto>.Success(dto)
            : Result<WIPTransferReceiptRecordDto>.Failure("WIPTransferReceipt record not found.");
    }
}