using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;

public record CreateAgeingBatchItemCommand(AgeingBatchItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingBatchItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingBatchItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingBatchItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.AgeingBatchItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            AgeingBatchId = request.Dto.AgeingBatchId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            ChargeQuantity = request.Dto.ChargeQuantity,
            ChargeWeight = request.Dto.ChargeWeight,
            TemperId = request.Dto.TemperId,
            AgeingPlanItemId = request.Dto.AgeingPlanItemId,
            UomId = request.Dto.UomId,
            OutputQuantity = request.Dto.OutputQuantity,
            OutputWeight = request.Dto.OutputWeight,
            OutputWIPBatchId = request.Dto.OutputWIPBatchId,
            ProductionRejectionId = request.Dto.ProductionRejectionId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.AgeingBatchItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingBatchItem created successfully.");
    }
}