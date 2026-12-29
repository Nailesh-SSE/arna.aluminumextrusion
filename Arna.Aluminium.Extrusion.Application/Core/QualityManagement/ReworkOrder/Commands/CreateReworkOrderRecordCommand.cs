using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Commands;

public record CreateReworkOrderRecordCommand(ReworkOrderRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateReworkOrderRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateReworkOrderRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateReworkOrderRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.ReworkOrder
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ReworkNo = request.Dto.ReworkNo,
            NonConformanceId = request.Dto.NonConformanceId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            ReworkProcessId = request.Dto.ReworkProcessId,
            PlannedQuantity = request.Dto.PlannedQuantity,
            PlannedByUserId = request.Dto.PlannedByUserId,
            StatusId = request.Dto.StatusId,
            SourceWIPBatchId = request.Dto.SourceWIPBatchId,
            UomId = request.Dto.UomId,
            PlannedWeight = request.Dto.PlannedWeight,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.ReworkOrder.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ReworkOrder created successfully.");
    }
}