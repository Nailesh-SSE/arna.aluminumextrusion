using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Commands;

public record CreateWIPTransferRecordCommand(WIPTransferRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateWIPTransferRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateWIPTransferRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWIPTransferRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.WIPTransfer
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            TransferNo = request.Dto.TransferNo,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            FromProductionOperationId = request.Dto.FromProductionOperationId,
            ToProductionOperationId = request.Dto.ToProductionOperationId,
            FromLocationId = request.Dto.FromLocationId,
            ToLocationId = request.Dto.ToLocationId,
            TransferQuantity = request.Dto.TransferQuantity,
            UomId = request.Dto.UomId,
            TransferWeight = request.Dto.TransferWeight,
            TransferDateTime = request.Dto.TransferDateTime,
            TransferredByUserId = request.Dto.TransferredByUserId,
            StatusId = request.Dto.StatusId,
            ReasonCodeId = request.Dto.ReasonCodeId,
            RequestKey = request.Dto.RequestKey,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.WIPTransfer.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "WIPTransfer created successfully.");
    }
}