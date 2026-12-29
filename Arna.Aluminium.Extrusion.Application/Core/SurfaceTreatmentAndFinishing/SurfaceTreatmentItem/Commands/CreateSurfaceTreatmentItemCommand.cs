using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Commands;

public record CreateSurfaceTreatmentItemCommand(SurfaceTreatmentItemRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateSurfaceTreatmentItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateSurfaceTreatmentItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSurfaceTreatmentItemCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.SurfaceTreatmentItem
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            SurfaceTreatmentOrderId = request.Dto.SurfaceTreatmentOrderId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            InputQuantity = request.Dto.InputQuantity,
            InputWeight = request.Dto.InputWeight,
            RequiredColourCode = request.Dto.RequiredColourCode,
            OutputQuantity = request.Dto.OutputQuantity,
            OutputWeight = request.Dto.OutputWeight,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            UomId = request.Dto.UomId,
            OutputWIPBatchId = request.Dto.OutputWIPBatchId,
            ProductionRejectionId = request.Dto.ProductionRejectionId,
            CoatingWeight = request.Dto.CoatingWeight,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.SurfaceTreatmentItem.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceTreatmentItem created successfully.");
    }
}