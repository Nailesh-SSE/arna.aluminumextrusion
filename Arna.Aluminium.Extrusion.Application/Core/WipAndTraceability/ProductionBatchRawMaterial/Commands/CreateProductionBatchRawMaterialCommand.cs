using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;

public record CreateProductionBatchRawMaterialCommand(ProductionBatchRawMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateProductionBatchRawMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateProductionBatchRawMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateProductionBatchRawMaterialCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.ProductionBatchRawMaterial
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            RawMaterialLotId = request.Dto.RawMaterialLotId,
            BilletHeatingChargeItemId = request.Dto.BilletHeatingChargeItemId,
            MaterialIssueItemId = request.Dto.MaterialIssueItemId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            ExtrusionRunItemId = request.Dto.ExtrusionRunItemId,
            ConsumptionDateTime = request.Dto.ConsumptionDateTime,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.ProductionBatchRawMaterial.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ProductionBatchRawMaterial created successfully.");
    }
}