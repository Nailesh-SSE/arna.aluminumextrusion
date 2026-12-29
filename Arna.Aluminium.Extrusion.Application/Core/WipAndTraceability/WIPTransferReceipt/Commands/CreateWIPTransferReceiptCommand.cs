using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;

public record CreateWIPTransferReceiptCommand(WIPTransferReceiptRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateWIPTransferReceiptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateWIPTransferReceiptCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWIPTransferReceiptCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.WIPTransferReceipt
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ReceiptNo = request.Dto.ReceiptNo,
            WIPTransferId = request.Dto.WIPTransferId,
            DestinationWIPBatchId = request.Dto.DestinationWIPBatchId,
            ReceivedQuantity = request.Dto.ReceivedQuantity,
            UomId = request.Dto.UomId,
            ReceivedWeight = request.Dto.ReceivedWeight,
            ReceivedByUserId = request.Dto.ReceivedByUserId,
            ReceivedDateTime = request.Dto.ReceivedDateTime,
            ReasonCodeId = request.Dto.ReasonCodeId,
            RequestKey = request.Dto.RequestKey,
            ReversalOfReceiptId = request.Dto.ReversalOfReceiptId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.WIPTransferReceipt.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPTransferReceipt created successfully.");
    }
}