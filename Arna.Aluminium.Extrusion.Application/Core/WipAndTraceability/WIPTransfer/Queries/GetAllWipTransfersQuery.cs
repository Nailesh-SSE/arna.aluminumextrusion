using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Queries;

public record GetAllWipTransfersQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0) : IRequest<List<WipTransferDto>>;

public sealed class GetAllWipTransfersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllWipTransfersQuery, List<WipTransferDto>>
{
    public async Task<List<WipTransferDto>> Handle(GetAllWipTransfersQuery request, CancellationToken ct)
    {
        var query = context.WIPTransfer.AsNoTracking().Where(t => !t.IsDelete);
        if (request.CompanyId > 0) query = query.Where(t => t.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(t => t.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(t => t.PlantId == request.PlantId);

        var receipts = context.WIPTransferReceipt.AsNoTracking().Where(r => !r.IsDelete);
        return await (from t in query
                      join st in context.StatusMaster.AsNoTracking() on t.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby t.Id descending
                      select new WipTransferDto
                      {
                          Id = t.Id,
                          TransferNo = t.TransferNo,
                          SourceWIPBatchId = t.SourceWIPBatchId,
                          FromProductionOperationId = t.FromProductionOperationId,
                          ToProductionOperationId = t.ToProductionOperationId,
                          FromLocationId = t.FromLocationId,
                          ToLocationId = t.ToLocationId,
                          TransferQuantity = t.TransferQuantity,
                          ReceivedQuantity = receipts.Where(r => r.WIPTransferId == t.Id)
                              .Sum(r => (decimal?)(r.ReversalOfReceiptId.HasValue ? -r.ReceivedQuantity : r.ReceivedQuantity)) ?? 0m,
                          TransferWeight = t.TransferWeight,
                          UomId = t.UomId,
                          StatusId = t.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          TransferDateTime = t.TransferDateTime,
                          TransferredByUserId = t.TransferredByUserId,
                          RowVersion = t.RowVersion
                      }).Take(200).ToListAsync(ct);
    }
}
