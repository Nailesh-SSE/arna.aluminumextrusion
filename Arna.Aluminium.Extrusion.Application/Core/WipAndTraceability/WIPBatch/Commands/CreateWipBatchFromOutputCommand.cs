using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;

public record CreateWipBatchFromOutputCommand(CreateWipFromOutputDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateWipBatchFromOutputCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateWipBatchFromOutputCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWipBatchFromOutputCommand request, CancellationToken ct)
    {
        return await context.ExecuteInTransactionAsync(async token =>
        {
            var (ok, hoId, err) = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, token);
            if (!ok) return Result<int>.Failure(err);

            var output = await context.ProductionOutput
                .FirstOrDefaultAsync(o => o.Id == request.Dto.ProductionOutputId && !o.IsDelete, token);
            if (output == null)
                return Result<int>.Failure("Production output not found.");
            if (output.BranchId != request.BranchId || output.PlantId != request.PlantId)
                return Result<int>.Failure("Production output is outside your authorized plant scope.");
            if (output.Quantity <= 0)
                return Result<int>.Failure("Cannot create WIP batch from zero output quantity.");

            // T06: Idempotency — only ONE initial WIPBatch per ProductionOutputId
            var existing = await context.WIPBatch.AsNoTracking()
                .FirstOrDefaultAsync(w => w.ProductionOutputId == output.Id && !w.IsDelete, token);
            if (existing != null)
                return Result<int>.Success(existing.Id, "WIP batch already created for this production output.");

            var op = await context.ProductionOperation.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == output.ProductionOperationId && !p.IsDelete, token);
            if (op == null)
                return Result<int>.Failure("Linked production operation not found.");

            var availStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.WipBatch, StatusConstants.Codes.Available, token);

            var wip = new Domain.Entities.Core.WIPBatch
            {
                CompanyId = hoId,
                BranchId = request.BranchId,
                PlantId = request.PlantId,
                WIPBatchNo = DownstreamScopeHelper.GenerateDocNo("WIP", request.PlantId),
                ProductionBatchId = output.ProductionBatchId,
                ProductionOperationId = output.ProductionOperationId,
                ProcessId = op.ProcessId,
                WarehouseLocationId = request.Dto.WarehouseLocationId,
                ProductionOutputId = output.Id,
                Quantity = output.Quantity,
                UomId = output.UomId,
                Weight = output.Weight,
                StatusId = availStatusId,
                ReceivedDateTime = DateTime.UtcNow,
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow
            };
            context.WIPBatch.Add(wip);
            await context.SaveChangesAsync(token);

            context.WIPTransaction.Add(new Domain.Entities.Core.WIPTransaction
            {
                CompanyId = hoId,
                BranchId = request.BranchId,
                PlantId = request.PlantId,
                TransactionNo = DownstreamScopeHelper.GenerateDocNo("WTR", request.PlantId),
                WIPBatchId = wip.Id,
                TransactionType = "CREATE",
                Direction = "IN",
                ToProcessId = op.ProcessId,
                ToLocationId = request.Dto.WarehouseLocationId,
                Quantity = output.Quantity,
                UomId = output.UomId,
                Weight = output.Weight,
                TransactionDate = DateTime.UtcNow,
                PerformedByUserId = request.UserId,
                EventKey = request.Dto.RequestKey,
                LegNo = 1,
                ProductionOperationId = output.ProductionOperationId,
                ProductionOutputId = output.Id,
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow
            });
            await context.SaveChangesAsync(token);

            return Result<int>.Success(wip.Id, $"WIP Batch '{wip.WIPBatchNo}' created.");
        }, ct);
    }
}
