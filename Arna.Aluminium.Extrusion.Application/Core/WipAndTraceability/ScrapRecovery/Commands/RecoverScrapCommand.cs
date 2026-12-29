using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;

public record RecoverScrapCommand(CreateScrapRecoveryDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class RecoverScrapCommandHandler(IApplicationDbContext context)
    : IRequestHandler<RecoverScrapCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RecoverScrapCommand request, CancellationToken ct)
    {
        var (ok, hoId, err) = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!ok) return Result<int>.Failure(err);

        if (request.Dto.RecoveryQuantity <= 0 || request.Dto.RecoveryWeight <= 0)
            return Result<int>.Failure("Recovery quantity and weight must be greater than zero.");

        var rejection = await context.ProductionRejection.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.Dto.ProductionRejectionId && !r.IsDelete, ct);
        if (rejection == null || rejection.BranchId != request.BranchId || rejection.PlantId != request.PlantId)
            return Result<int>.Failure("Production rejection not found in your plant scope.");

        // T11: Sum of recoveries cannot exceed rejected weight
        var alreadyRecovered = await context.ScrapRecovery.AsNoTracking()
            .Where(s => s.ProductionRejectionId == rejection.Id && !s.IsDelete)
            .SumAsync(s => (decimal?)s.RecoveryWeight, ct) ?? 0m;

        var remaining = rejection.RejectedWeight - alreadyRecovered;
        if (request.Dto.RecoveryWeight > remaining)
            return Result<int>.Failure($"Cannot recover {request.Dto.RecoveryWeight} kg; only {remaining} kg remains unrecovered.");

        var completedId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.ScrapRecovery, StatusConstants.Codes.Completed, ct);
        var recovery = new Domain.Entities.Core.ScrapRecovery
        {
            CompanyId = hoId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            RecoveryNo = DownstreamScopeHelper.GenerateDocNo("SCR", request.PlantId),
            ProductionRejectionId = rejection.Id,
            DestinationItemId = request.Dto.DestinationItemId,
            WIPBatchId = request.Dto.WIPBatchId,
            RecoveryQuantity = request.Dto.RecoveryQuantity,
            UomId = request.Dto.UomId,
            RecoveryWeight = request.Dto.RecoveryWeight,
            WarehouseLocationId = request.Dto.WarehouseLocationId,
            RecoveryDateTime = DateTime.UtcNow,
            RecoveredByUserId = request.UserId,
            StatusId = completedId,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow
        };
        context.ScrapRecovery.Add(recovery);
        await context.SaveChangesAsync(ct);

        return Result<int>.Success(recovery.Id, $"Scrap recovery '{recovery.RecoveryNo}' recorded.");
    }
}
