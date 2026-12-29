using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleTareWeight.Commands;

public record CreateBundleTareWeightCommand(BundleTareWeightRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBundleTareWeightCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBundleTareWeightCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBundleTareWeightCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.BundleTareWeight
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BundleId = request.Dto.BundleId,
            PackingMaterialId = request.Dto.PackingMaterialId,
            Weight = request.Dto.Weight,
            UomId = request.Dto.UomId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.BundleTareWeight.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BundleTareWeight created successfully.");
    }
}