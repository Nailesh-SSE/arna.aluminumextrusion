using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;

public record CreateFinishedGoodsReceiptItemCommand(FinishedGoodsReceiptItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateFinishedGoodsReceiptItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateFinishedGoodsReceiptItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateFinishedGoodsReceiptItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.FinishedGoodsReceiptItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            FinishedGoodsReceiptId = request.Dto.FinishedGoodsReceiptId,
            BundleId = request.Dto.BundleId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            QualityReleaseId = request.Dto.QualityReleaseId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.FinishedGoodsReceiptItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "FinishedGoodsReceiptItem created successfully.");
    }
}