using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;

public record CreateWIPTransactionCommand(WIPTransactionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateWIPTransactionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateWIPTransactionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWIPTransactionCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.WIPTransaction
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            WIPBatchId = request.Dto.WIPBatchId,
            TransactionType = request.Dto.TransactionType,
            FromProcessId = request.Dto.FromProcessId,
            ToProcessId = request.Dto.ToProcessId,
            FromLocationId = request.Dto.FromLocationId,
            ToLocationId = request.Dto.ToLocationId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            TransactionDate = request.Dto.TransactionDate,
            PerformedByUserId = request.Dto.PerformedByUserId,
            ReasonCodeId = request.Dto.ReasonCodeId,
            ReferenceNo = request.Dto.ReferenceNo,
            TransactionNo = request.Dto.TransactionNo,
            RelatedWIPBatchId = request.Dto.RelatedWIPBatchId,
            Direction = request.Dto.Direction,
            EventKey = request.Dto.EventKey,
            LegNo = request.Dto.LegNo,
            ProductionOperationId = request.Dto.ProductionOperationId,
            ProductionOutputId = request.Dto.ProductionOutputId,
            ProductionRejectionId = request.Dto.ProductionRejectionId,
            WIPTransferId = request.Dto.WIPTransferId,
            WIPTransferReceiptId = request.Dto.WIPTransferReceiptId,
            ReversalOfTransactionId = request.Dto.ReversalOfTransactionId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.WIPTransaction.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPTransaction created successfully.");
    }
}