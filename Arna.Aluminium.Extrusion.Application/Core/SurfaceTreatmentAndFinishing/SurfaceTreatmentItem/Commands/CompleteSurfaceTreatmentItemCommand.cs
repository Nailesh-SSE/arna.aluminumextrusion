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
        var item = await context.SurfaceTreatmentItem.FirstOrDefaultAsync(i => i.Id == dto.SurfaceTreatmentItemId && !i.IsDelete, ct);
        if (item == null || item.BranchId != request.BranchId || item.PlantId != request.PlantId)
            return Result<int>.Failure("Surface treatment item not found in your plant scope.");

        // T21: Reconcile InputWeight + CoatingWeight == OutputWeight + RejectedWeight
        if (item.InputWeight + dto.CoatingWeight != dto.OutputWeight + dto.RejectedWeight)
            return Result<int>.Failure($"Mass balance mismatch: Input ({item.InputWeight}) + Coating ({dto.CoatingWeight}) must equal Output ({dto.OutputWeight}) + Rejected ({dto.RejectedWeight}).");

        var availWipId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, ct);
        var srcWip = await context.WIPBatch.FirstOrDefaultAsync(w => w.Id == item.SourceWIPBatchId && !w.IsDelete, ct);

        await using var tx = await context.BeginTransactionIfRelationalAsync(ct);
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
            await context.SaveChangesAsync(ct);
            outputWipId = outWip.Id;
            item.OutputWIPBatchId = outWip.Id;
        }

        item.OutputQuantity = dto.OutputQuantity;
        item.OutputWeight = dto.OutputWeight;
        item.CoatingWeight = dto.CoatingWeight;
        item.UpdatedBy = request.UserId;
        item.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        if (tx != null) await tx.CommitAsync(ct);
        return Result<int>.Success(outputWipId, "Surface treatment item completed and output WIP created.");
    }
}
