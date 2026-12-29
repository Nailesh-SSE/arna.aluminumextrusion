using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Queries;

public record GetAllWIPTransferRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<WIPTransferRecordDto>>;

public sealed class GetAllWIPTransferRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllWIPTransferRecordsQuery, List<WIPTransferRecordDto>>
{
    public async Task<List<WIPTransferRecordDto>> Handle(GetAllWIPTransferRecordsQuery request, CancellationToken ct)
    {
        var query = context.WIPTransfer.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new WIPTransferRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                TransferNo = e.TransferNo,
                SourceWIPBatchId = e.SourceWIPBatchId,
                FromProductionOperationId = e.FromProductionOperationId,
                ToProductionOperationId = e.ToProductionOperationId,
                FromLocationId = e.FromLocationId,
                ToLocationId = e.ToLocationId,
                TransferQuantity = e.TransferQuantity,
                UomId = e.UomId,
                TransferWeight = e.TransferWeight,
                TransferDateTime = e.TransferDateTime,
                TransferredByUserId = e.TransferredByUserId,
                StatusId = e.StatusId,
                ReasonCodeId = e.ReasonCodeId,
                RequestKey = e.RequestKey,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}