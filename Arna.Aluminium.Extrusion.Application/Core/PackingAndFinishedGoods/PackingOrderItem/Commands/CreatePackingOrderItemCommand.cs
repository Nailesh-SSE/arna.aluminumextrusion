using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Commands;

public record CreatePackingOrderItemCommand(PackingOrderItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingOrderItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingOrderItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingOrderItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingOrderItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            PackingOrderId = request.Dto.PackingOrderId,
            LineNo = request.Dto.LineNo,
            ProductionBatchId = request.Dto.ProductionBatchId,
            ItemId = request.Dto.ItemId,
            PackingTypeId = request.Dto.PackingTypeId,
            RequiredQuantity = request.Dto.RequiredQuantity,
            PackingSpecificationId = request.Dto.PackingSpecificationId,
            RequiredLengthMm = request.Dto.RequiredLengthMm,
            StatusId = request.Dto.StatusId,
            CustomerSpecification = request.Dto.CustomerSpecification,
            QualityReleaseId = request.Dto.QualityReleaseId,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            UomId = request.Dto.UomId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingOrderItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingOrderItem created successfully.");
    }
}