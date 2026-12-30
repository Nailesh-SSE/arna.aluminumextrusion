using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Commands;

public record CompleteSurfaceTreatmentItemCommand(CompleteSurfaceTreatmentItemDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CompleteSurfaceTreatmentItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CompleteSurfaceTreatmentItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CompleteSurfaceTreatmentItemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        return await context.ExecuteInTransactionAsync(async token =>
        {
            var item = await context.SurfaceTreatmentItem.FirstOrDefaultAsync(i => i.Id == dto.SurfaceTreatmentItemId && !i.IsDelete, token);
            if (item == null || item.BranchId != request.BranchId || item.PlantId != request.PlantId)
                return Result<int>.Failure("Surface treatment item not found in your plant scope.");

            if (item.OutputWIPBatchId.HasValue && item.OutputWIPBatchId.Value > 0)
                return Result<int>.Failure("Surface treatment item is already completed.");

            if (dto.OutputQuantity < 0 || dto.OutputWeight < 0 || dto.CoatingWeight < 0 || dto.RejectedWeight < 0)
                return Result<int>.Failure("Quantities and weights cannot be negative.");

            // T21: Reconcile InputWeight + CoatingWeight == OutputWeight + RejectedWeight
            if (item.InputWeight + dto.CoatingWeight != dto.OutputWeight + dto.RejectedWeight)
                return Result<int>.Failure($"Mass balance mismatch: Input ({item.InputWeight}) + Coating ({dto.CoatingWeight}) must equal Output ({dto.OutputWeight}) + Rejected ({dto.RejectedWeight}).");

            var availWipId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, token);
            var srcWip = await context.WIPBatch.FirstOrDefaultAsync(w => w.Id == item.SourceWIPBatchId && !w.IsDelete, token);

            if (srcWip != null)
            {
                srcWip.Quantity = Math.Max(0, srcWip.Quantity - item.InputQuantity);
                srcWip.Weight = Math.Max(0, srcWip.Weight - item.InputWeight);
                srcWip.UpdatedBy = request.UserId;
                srcWip.UpdatedOn = DateTime.UtcNow;

                context.WIPTransaction.Add(new WIPTransaction
                {
                    CompanyId = item.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    WIPBatchId = srcWip.Id,
                    TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTX", request.PlantId),
                    TransactionType = "SURFACE_OUT",
                    Direction = "OUT",
                    Quantity = item.InputQuantity,
                    UomId = item.UomId,
                    Weight = item.InputWeight,
                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserId = request.UserId,
                    EventKey = Guid.NewGuid(),
                    LegNo = 1,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.UserId,
                    UpdatedOn = DateTime.UtcNow
                });
            }

            int outputWipId = 0;

            if (dto.OutputQuantity > 0)
            {
                var outWip = new WIPBatch
                {
                    CompanyId = item.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    WIPBatchNo = DownstreamScopeHelper.GenerateDocNo("WIP", request.PlantId),
                    ProductionBatchId = item.ProductionBatchId,
                    ProductionOperationId = srcWip?.ProductionOperationId ?? 0,
                    ProcessId = srcWip?.ProcessId ?? 0,
                    WarehouseLocationId = srcWip?.WarehouseLocationId,
                    Quantity = dto.OutputQuantity,
                    UomId = item.UomId,
                    Weight = dto.OutputWeight,
                    StatusId = availWipId,
                    ReceivedDateTime = DateTime.UtcNow,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                };
                context.WIPBatch.Add(outWip);
                await context.SaveChangesAsync(token);
                outputWipId = outWip.Id;
                item.OutputWIPBatchId = outWip.Id;
            }

            item.OutputQuantity = dto.OutputQuantity;
            item.OutputWeight = dto.OutputWeight;
            item.CoatingWeight = dto.CoatingWeight;
            item.UpdatedBy = request.UserId;
            item.UpdatedOn = DateTime.UtcNow;

            await context.SaveChangesAsync(token);
            return Result<int>.Success(outputWipId, "Surface treatment item completed and output WIP created.");
        }, ct);
    }
}
