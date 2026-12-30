using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;

public record SplitWipBatchCommand(SplitWipBatchDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<List<int>>>;

public sealed class SplitWipBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<SplitWipBatchCommand, Result<List<int>>>
{
    public async Task<Result<List<int>>> Handle(SplitWipBatchCommand request, CancellationToken ct)
    {
        if (request.Dto.Portions == null || request.Dto.Portions.Count < 2)
            return Result<List<int>>.Failure("Split requires at least two target portions.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var source = await context.WIPBatch.FirstOrDefaultAsync(w => w.Id == request.Dto.SourceWIPBatchId && !w.IsDelete, token);
            if (source == null || source.BranchId != request.BranchId || source.PlantId != request.PlantId)
                return Result<List<int>>.Failure("Source WIP batch not found in your plant scope.");

            var totalQty = request.Dto.Portions.Sum(p => p.Quantity);
            var totalWt = request.Dto.Portions.Sum(p => p.Weight);
            if (request.Dto.Portions.Any(p => p.Quantity <= 0 || p.Weight < 0))
                return Result<List<int>>.Failure("All split portions must have positive quantity and non-negative weight.");
            if (totalQty != source.Quantity || totalWt != source.Weight)
                return Result<List<int>>.Failure($"Split totals ({totalQty} qty / {totalWt} wt) must equal source ({source.Quantity} qty / {source.Weight} wt).");

            var closedStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Closed, token);
            var availStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, token);
            var parentBatch = await context.ProductionBatch.AsNoTracking().FirstOrDefaultAsync(b => b.Id == source.ProductionBatchId, token);

            var childIds = new List<int>();
            int legNo = 1;

            source.Quantity = 0;
            source.Weight = 0;
            source.StatusId = closedStatusId;
            source.ClosedDateTime = DateTime.UtcNow;
            source.UpdatedBy = request.UserId;
            source.UpdatedOn = DateTime.UtcNow;

            foreach (var portion in request.Dto.Portions)
            {
                var childProdBatch = new Domain.Entities.Core.ProductionBatch
                {
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    BatchNo = DownstreamScopeHelper.GenerateDocNo("PB", request.PlantId),
                    ProductionOrderItemId = parentBatch?.ProductionOrderItemId ?? 0,
                    ItemId = parentBatch?.ItemId ?? 0,
                    Quantity = portion.Quantity,
                    Weight = portion.Weight,
                    UomId = source.UomId,
                    StatusId = availStatusId,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                };
                context.ProductionBatch.Add(childProdBatch);
                await context.SaveChangesAsync(token);

                var childWip = new Domain.Entities.Core.WIPBatch
                {
                    CompanyId = source.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    WIPBatchNo = DownstreamScopeHelper.GenerateDocNo("WIP", request.PlantId),
                    ProductionBatchId = childProdBatch.Id,
                    ProductionOperationId = source.ProductionOperationId,
                    ProcessId = source.ProcessId,
                    WarehouseLocationId = portion.WarehouseLocationId ?? source.WarehouseLocationId,
                    Quantity = portion.Quantity,
                    UomId = source.UomId,
                    Weight = portion.Weight,
                    StatusId = availStatusId,
                    ReceivedDateTime = DateTime.UtcNow,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                };
                context.WIPBatch.Add(childWip);
                await context.SaveChangesAsync(token);
                childIds.Add(childWip.Id);

                context.BatchGenealogy.Add(new Domain.Entities.Core.BatchGenealogy
                {
                    CompanyId = source.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    ParentBatchId = source.ProductionBatchId,
                    ChildBatchId = childProdBatch.Id,
                    GenealogyType = "SPLIT",
                    ProductionOperationId = source.ProductionOperationId,
                    Quantity = portion.Quantity,
                    UomId = source.UomId,
                    Weight = portion.Weight,
                    TransactionDateTime = DateTime.UtcNow,
                    PerformedByUserId = request.UserId,
                    EventKey = request.Dto.RequestKey,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                });

                context.WIPTransaction.Add(new Domain.Entities.Core.WIPTransaction
                {
                    CompanyId = source.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTR", request.PlantId),
                    WIPBatchId = source.Id,
                    RelatedWIPBatchId = childWip.Id,
                    TransactionType = "SPLIT",
                    Direction = "OUT",
                    Quantity = portion.Quantity,
                    UomId = source.UomId,
                    Weight = portion.Weight,
                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserId = request.UserId,
                    EventKey = request.Dto.RequestKey,
                    LegNo = legNo++,
                    ProductionOperationId = source.ProductionOperationId,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                });

                context.WIPTransaction.Add(new Domain.Entities.Core.WIPTransaction
                {
                    CompanyId = source.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTR", request.PlantId),
                    WIPBatchId = childWip.Id,
                    RelatedWIPBatchId = source.Id,
                    TransactionType = "SPLIT",
                    Direction = "IN",
                    Quantity = portion.Quantity,
                    UomId = source.UomId,
                    Weight = portion.Weight,
                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserId = request.UserId,
                    EventKey = request.Dto.RequestKey,
                    LegNo = legNo++,
                    ProductionOperationId = source.ProductionOperationId,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                });
            }

            await context.SaveChangesAsync(token);
            return Result<List<int>>.Success(childIds, $"Split into {childIds.Count} WIP portions.");
        }, ct);
    }
}
