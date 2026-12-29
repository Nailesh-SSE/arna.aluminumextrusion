using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Commands;

public record CreateQualityReleaseCommand(QualityReleaseRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityReleaseCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityReleaseCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityReleaseCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityRelease
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            ReleaseNo = request.Dto.ReleaseNo,
            ReleaseDate = request.Dto.ReleaseDate,
            ReleasedByUserId = request.Dto.ReleasedByUserId,
            ReleasedQuantity = request.Dto.ReleasedQuantity,
            ReleasedWeight = request.Dto.ReleasedWeight,
            StatusId = request.Dto.StatusId,
            QualityCheckId = request.Dto.QualityCheckId,
            WIPBatchId = request.Dto.WIPBatchId,
            UomId = request.Dto.UomId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityRelease.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityRelease created successfully.");
    }
}