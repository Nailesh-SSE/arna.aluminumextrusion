using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleItem.Commands;

public record CreateBundleItemCommand(BundleItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBundleItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBundleItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBundleItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.BundleItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BundleId = request.Dto.BundleId,
            PieceNo = request.Dto.PieceNo,
            LengthMm = request.Dto.LengthMm,
            Weight = request.Dto.Weight,
            QualityStatusId = request.Dto.QualityStatusId,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.BundleItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BundleItem created successfully.");
    }
}