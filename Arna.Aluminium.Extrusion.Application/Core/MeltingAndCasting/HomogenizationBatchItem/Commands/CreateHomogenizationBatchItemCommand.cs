using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Commands;

public record CreateHomogenizationBatchItemCommand(HomogenizationBatchItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateHomogenizationBatchItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateHomogenizationBatchItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateHomogenizationBatchItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.HomogenizationBatchItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            HomogenizationBatchId = request.Dto.HomogenizationBatchId,
            CastingBatchId = request.Dto.CastingBatchId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            WarehouseLocationId = request.Dto.WarehouseLocationId,
            OutputWeight = request.Dto.OutputWeight,
            LossWeight = request.Dto.LossWeight,
            OutputLotId = request.Dto.OutputLotId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.HomogenizationBatchItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "HomogenizationBatchItem created successfully.");
    }
}