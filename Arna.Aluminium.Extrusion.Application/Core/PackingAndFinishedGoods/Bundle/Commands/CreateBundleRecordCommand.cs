using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Bundle.Commands;

public record CreateBundleRecordCommand(BundleRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBundleRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBundleRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBundleRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.Bundle
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BundleNo = request.Dto.BundleNo,
            PackingOrderId = request.Dto.PackingOrderId,
            SalesOrderItemId = request.Dto.SalesOrderItemId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            ItemId = request.Dto.ItemId,
            PackingSpecificationId = request.Dto.PackingSpecificationId,
            ProfileId = request.Dto.ProfileId,
            CustomerId = request.Dto.CustomerId,
            PackingTypeId = request.Dto.PackingTypeId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            NetWeight = request.Dto.NetWeight,
            GrossWeight = request.Dto.GrossWeight,
            StatusId = request.Dto.StatusId,
            BarcodeId = request.Dto.BarcodeId,
            PackedByUserId = request.Dto.PackedByUserId,
            PackedOn = request.Dto.PackedOn,
            PackingOrderItemId = request.Dto.PackingOrderItemId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.Bundle.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "Bundle created successfully.");
    }
}