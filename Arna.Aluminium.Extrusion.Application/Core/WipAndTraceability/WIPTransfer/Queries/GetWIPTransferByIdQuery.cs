using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Queries;

public record GetWIPTransferByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<WIPTransferRecordDto>>;

public sealed class GetWIPTransferByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetWIPTransferByIdQuery, Result<WIPTransferRecordDto>>
{
    public async Task<Result<WIPTransferRecordDto>> Handle(GetWIPTransferByIdQuery request, CancellationToken ct)
    {
        var query = context.WIPTransfer.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<WIPTransferRecordDto>.Success(dto)
            : Result<WIPTransferRecordDto>.Failure("WIPTransfer record not found.");
    }
}