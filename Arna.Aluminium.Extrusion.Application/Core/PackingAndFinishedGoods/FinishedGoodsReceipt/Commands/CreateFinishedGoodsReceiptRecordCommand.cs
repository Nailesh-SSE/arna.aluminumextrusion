using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;

public record CreateFinishedGoodsReceiptRecordCommand(FinishedGoodsReceiptRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateFinishedGoodsReceiptRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateFinishedGoodsReceiptRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateFinishedGoodsReceiptRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.FinishedGoodsReceipt
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ReceiptNo = request.Dto.ReceiptNo,
            ProductionOrderId = request.Dto.ProductionOrderId,
            WarehouseLocationId = request.Dto.WarehouseLocationId,
            ReceiptDateTime = request.Dto.ReceiptDateTime,
            StatusId = request.Dto.StatusId,
            ReceiptByUserId = request.Dto.ReceiptByUserId,
            WarehouseId = request.Dto.WarehouseId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.FinishedGoodsReceipt.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "FinishedGoodsReceipt created successfully.");
    }
}