using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;

public record CreateScrapRecoveryCommand(ScrapRecoveryRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateScrapRecoveryCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateScrapRecoveryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateScrapRecoveryCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.ScrapRecovery
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ProductionRejectionId = request.Dto.ProductionRejectionId,
            DestinationItemId = request.Dto.DestinationItemId,
            RecoveryNo = request.Dto.RecoveryNo,
            WIPBatchId = request.Dto.WIPBatchId,
            RecoveryQuantity = request.Dto.RecoveryQuantity,
            UomId = request.Dto.UomId,
            RecoveryWeight = request.Dto.RecoveryWeight,
            WarehouseLocationId = request.Dto.WarehouseLocationId,
            RecoveryDateTime = request.Dto.RecoveryDateTime,
            RecoveredByUserId = request.Dto.RecoveredByUserId,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.ScrapRecovery.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ScrapRecovery created successfully.");
    }
}