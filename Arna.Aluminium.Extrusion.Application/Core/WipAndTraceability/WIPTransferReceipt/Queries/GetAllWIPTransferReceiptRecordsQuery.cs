using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Queries;

public record GetAllWIPTransferReceiptRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<WIPTransferReceiptRecordDto>>;

public sealed class GetAllWIPTransferReceiptRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllWIPTransferReceiptRecordsQuery, List<WIPTransferReceiptRecordDto>>
{
    public async Task<List<WIPTransferReceiptRecordDto>> Handle(GetAllWIPTransferReceiptRecordsQuery request, CancellationToken ct)
    {
        var query = context.WIPTransferReceipt.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}