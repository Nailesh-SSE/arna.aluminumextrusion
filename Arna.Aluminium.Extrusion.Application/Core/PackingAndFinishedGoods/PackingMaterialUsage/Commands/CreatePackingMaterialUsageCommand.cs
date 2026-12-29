using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;

public record CreatePackingMaterialUsageCommand(PackingMaterialUsageRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingMaterialUsageCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingMaterialUsageCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingMaterialUsageCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingMaterialUsage
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BundleId = request.Dto.BundleId,
            PackingMaterialId = request.Dto.PackingMaterialId,
            StockBalanceId = request.Dto.StockBalanceId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            RequestKey = request.Dto.RequestKey,
            ReversalOfUsageId = request.Dto.ReversalOfUsageId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingMaterialUsage.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingMaterialUsage created successfully.");
    }
}