using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;

public record CreatePackingOrderCommand(CreatePackingOrderDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingOrderCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.ProductionOrderId <= 0) return Result<int>.Failure("Valid ProductionOrderId is required.");
        if (dto.Items.Count == 0) return Result<int>.Failure("At least one packing order item is required.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, token);
            if (!scope.Ok) return Result<int>.Failure(scope.Error);

            if (dto.RequestKey != Guid.Empty)
            {
                var existing = await context.PackingOrder.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.RequestKey == dto.RequestKey && p.BranchId == request.BranchId && !p.IsDelete, token);
                if (existing != null) return Result<int>.Success(existing.Id, "Packing order already created (idempotent).");
            }

            var openStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.PackingOrder, StatusConstants.Codes.Open, token);

            var order = new Domain.Entities.Core.PackingOrder
            {
                CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                PackingOrderNo = DownstreamScopeHelper.GenerateDocNo("PKO", request.PlantId),
                ProductionOrderId = dto.ProductionOrderId, SalesOrderId = dto.SalesOrderId,
                PlannedDate = dto.PlannedDate ?? DateOnly.FromDateTime(DateTime.UtcNow), StatusId = openStatus,
                RequestKey = dto.RequestKey == Guid.Empty ? Guid.NewGuid() : dto.RequestKey,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            };
            context.PackingOrder.Add(order);
            await context.SaveChangesAsync(token);

            int lineNo = 1;
            foreach (var itemDto in dto.Items)
            {
                if (itemDto.RequiredQuantity <= 0) return Result<int>.Failure("Required quantity must be greater than zero.");
                var release = await context.QualityRelease.AsNoTracking().FirstOrDefaultAsync(q => q.Id == itemDto.QualityReleaseId && q.BranchId == request.BranchId && !q.IsDelete, token);
                if (release == null) return Result<int>.Failure($"QualityRelease #{itemDto.QualityReleaseId} not found in your scope.");
                var ordered = await context.PackingOrderItem.AsNoTracking().Where(i => i.QualityReleaseId == release.Id && !i.IsDelete).SumAsync(i => (decimal?)i.RequiredQuantity, token) ?? 0m;
                if (ordered + itemDto.RequiredQuantity > release.ReleasedQuantity) return Result<int>.Failure($"Packing quantity exceeds released quantity for {release.ReleaseNo}.");

                context.PackingOrderItem.Add(new Domain.Entities.Core.PackingOrderItem
                {
                    CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                    PackingOrderId = order.Id, LineNo = lineNo++, ProductionBatchId = release.ProductionBatchId,
                    ItemId = itemDto.ItemId, PackingTypeId = itemDto.PackingTypeId, PackingSpecificationId = itemDto.PackingSpecificationId,
                    RequiredQuantity = itemDto.RequiredQuantity, RequiredLengthMm = itemDto.RequiredLengthMm, CustomerSpecification = itemDto.CustomerSpecification,
                    QualityReleaseId = release.Id, SourceWIPBatchId = release.WIPBatchId, UomId = release.UomId, StatusId = openStatus,
                    IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
                });
            }
            await context.SaveChangesAsync(token);
            return Result<int>.Success(order.Id, $"Packing order {order.PackingOrderNo} created.");
        }, ct);
    }
}
