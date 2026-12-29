using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Commands;

public record CreateNonConformanceCommand(NonConformanceRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateNonConformanceCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateNonConformanceCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateNonConformanceCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.NonConformance
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            NCRNo = request.Dto.NCRNo,
            RawMaterialLotId = request.Dto.RawMaterialLotId,
            ProductionBatchId = request.Dto.ProductionBatchId,
            QualityCheckId = request.Dto.QualityCheckId,
            ProcessId = request.Dto.ProcessId,
            ReasonCodeId = request.Dto.ReasonCodeId,
            Severity = request.Dto.Severity,
            Disposition = request.Dto.Disposition,
            StatusId = request.Dto.StatusId,
            RaisedByUserId = request.Dto.RaisedByUserId,
            WIPBatchId = request.Dto.WIPBatchId,
            AffectedQuantity = request.Dto.AffectedQuantity,
            UomId = request.Dto.UomId,
            AffectedWeight = request.Dto.AffectedWeight,
            ProductionRejectionId = request.Dto.ProductionRejectionId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.NonConformance.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "NonConformance created successfully.");
    }
}