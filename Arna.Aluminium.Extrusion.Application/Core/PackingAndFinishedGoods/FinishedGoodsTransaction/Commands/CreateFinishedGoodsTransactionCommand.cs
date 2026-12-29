using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;

public record CreateFinishedGoodsTransactionCommand(FinishedGoodsTransactionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateFinishedGoodsTransactionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateFinishedGoodsTransactionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateFinishedGoodsTransactionCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.FinishedGoodsTransaction
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BundleId = request.Dto.BundleId,
            TransactionType = request.Dto.TransactionType,
            FromLocationId = request.Dto.FromLocationId,
            ToLocationId = request.Dto.ToLocationId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            TransactionDate = request.Dto.TransactionDate,
            PerformedByUserId = request.Dto.PerformedByUserId,
            WarehouseId = request.Dto.WarehouseId,
            FinishedGoodsReceiptItemId = request.Dto.FinishedGoodsReceiptItemId,
            ReversalOfTransactionId = request.Dto.ReversalOfTransactionId,
            RequestKey = request.Dto.RequestKey,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.FinishedGoodsTransaction.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "FinishedGoodsTransaction created successfully.");
    }
}