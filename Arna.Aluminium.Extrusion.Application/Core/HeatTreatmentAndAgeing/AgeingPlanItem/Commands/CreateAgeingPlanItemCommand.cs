using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Commands;

public record CreateAgeingPlanItemCommand(AgeingPlanItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingPlanItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingPlanItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingPlanItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.AgeingPlanItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            AgeingPlanId = request.Dto.AgeingPlanId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            TemperId = request.Dto.TemperId,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            PlannedQuantity = request.Dto.PlannedQuantity,
            UomId = request.Dto.UomId,
            PlannedWeight = request.Dto.PlannedWeight,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.AgeingPlanItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingPlanItem created successfully.");
    }
}