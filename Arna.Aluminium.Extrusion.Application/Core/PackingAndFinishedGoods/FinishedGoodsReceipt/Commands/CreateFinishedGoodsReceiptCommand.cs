using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;

public record CreateFinishedGoodsReceiptCommand(CreateFinishedGoodsReceiptDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateFinishedGoodsReceiptCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateFinishedGoodsReceiptCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateFinishedGoodsReceiptCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.BundleIds.Count == 0) return Result<int>.Failure("At least one bundle must be selected for finished goods receipt.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, token);
            if (!scope.Ok) return Result<int>.Failure(scope.Error);

            var verifiedId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.Bundle, StatusConstants.Codes.Verified, token);
            if (verifiedId <= 0) return Result<int>.Failure("Required bundle status 'VERIFIED' is not configured.");
            var receivedId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.FinishedGoodsReceipt, StatusConstants.Codes.Completed, token);
            if (receivedId <= 0) return Result<int>.Failure("Required finished goods receipt status 'COMPLETED' is not configured.");

            var distinctIds = dto.BundleIds.Distinct().ToList();
            var bundles = await context.Bundle.Where(b => distinctIds.Contains(b.Id) && b.BranchId == request.BranchId && b.PlantId == request.PlantId && !b.IsDelete).ToListAsync(token);
            if (bundles.Count != distinctIds.Count) return Result<int>.Failure("One or more selected bundles were not found in your scope.");

            var unverified = bundles.Where(b => b.StatusId != verifiedId).Select(b => b.BundleNo).ToList();
            if (unverified.Count > 0) return Result<int>.Failure($"Unverified bundle(s) cannot be received into Finished Goods: {string.Join(", ", unverified)}.");

            var alreadyReceived = await context.FinishedGoodsReceiptItem.AsNoTracking().Where(ri => distinctIds.Contains(ri.BundleId) && !ri.IsDelete).AnyAsync(token);
            if (alreadyReceived) return Result<int>.Failure("One or more selected bundles have already been received into Finished Goods.");

            var receipt = new Domain.Entities.Core.FinishedGoodsReceipt
            {
                CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                ReceiptNo = DownstreamScopeHelper.GenerateDocNo("FGR", request.PlantId), ProductionOrderId = dto.ProductionOrderId,
                WarehouseId = dto.WarehouseId, WarehouseLocationId = dto.WarehouseLocationId, ReceiptDateTime = DateTime.UtcNow,
                ReceiptByUserId = request.UserId, StatusId = receivedId,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            };
            context.FinishedGoodsReceipt.Add(receipt);
            await context.SaveChangesAsync(token);

            var itemIds = bundles.Select(b => b.PackingOrderItemId).Distinct().ToList();
            var relMap = await context.PackingOrderItem.AsNoTracking().Where(i => itemIds.Contains(i.Id)).ToDictionaryAsync(i => i.Id, i => i.QualityReleaseId, token);

            foreach (var b in bundles)
            {
                var ri = new Domain.Entities.Core.FinishedGoodsReceiptItem
                {
                    CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                    FinishedGoodsReceiptId = receipt.Id, BundleId = b.Id, Quantity = b.Quantity, UomId = b.UomId, Weight = b.GrossWeight,
                    QualityReleaseId = relMap.GetValueOrDefault(b.PackingOrderItemId),
                    IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
                };
                context.FinishedGoodsReceiptItem.Add(ri);
                await context.SaveChangesAsync(token);

                context.FinishedGoodsTransaction.Add(new Domain.Entities.Core.FinishedGoodsTransaction
                {
                    CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                    BundleId = b.Id, TransactionType = "RECEIPT", ToLocationId = dto.WarehouseLocationId, WarehouseId = dto.WarehouseId,
                    FinishedGoodsReceiptItemId = ri.Id, Quantity = b.Quantity, UomId = b.UomId, Weight = b.GrossWeight,
                    TransactionDate = DateTime.UtcNow, PerformedByUserId = request.UserId, RequestKey = Guid.NewGuid(),
                    IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
                });
            }
            await context.SaveChangesAsync(token);
            return Result<int>.Success(receipt.Id, $"Finished Goods Receipt {receipt.ReceiptNo} posted for {bundles.Count} bundle(s).");
        }, ct);
    }
}
