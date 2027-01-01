using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;

public record SaveProductionQualityCheckCommand(
    SaveProductionQualityCheckDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class SaveProductionQualityCheckCommandHandler(IApplicationDbContext context)
    : IRequestHandler<SaveProductionQualityCheckCommand, Result<int>>
{
    private static readonly string[] AllowedSubjects = ["WIP", "AGEING", "FINISH", "REWORK", "DIE"];

    public async Task<Result<int>> Handle(SaveProductionQualityCheckCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var subject = (dto.SubjectType ?? "WIP").Trim().ToUpperInvariant();
        if (!AllowedSubjects.Contains(subject))
            return Result<int>.Failure("SubjectType must be one of: WIP, AGEING, FINISH, REWORK, DIE.");

        if (dto.InspectedQuantity.HasValue && dto.InspectedQuantity <= 0)
            return Result<int>.Failure("Inspected quantity must be greater than zero.");

        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        if (dto.Id > 0)
        {
            var existing = await context.ProductionQualityCheck
                .FirstOrDefaultAsync(q => q.Id == dto.Id && q.BranchId == request.BranchId && q.PlantId == request.PlantId && !q.IsDelete, ct);
            if (existing == null)
                return Result<int>.Failure("Production quality check not found in your scope.");

            var previousRemark = existing.Remarks;
            existing.SubjectType = subject;
            existing.QualityPlanCheckpointId = dto.QualityPlanCheckpointId;
            existing.ProductionBatchId = dto.ProductionBatchId;
            existing.ProductionOperationId = dto.ProductionOperationId;
            existing.WIPBatchId = dto.WIPBatchId;
            existing.AgeingBatchItemId = dto.AgeingBatchItemId;
            existing.SurfaceTreatmentOrderId = dto.SurfaceTreatmentOrderId;
            existing.SurfaceTreatmentItemId = dto.SurfaceTreatmentItemId;
            existing.ReworkResultId = dto.ReworkResultId;
            existing.DieTrialId = dto.DieTrialId;
            existing.InspectedQuantity = dto.InspectedQuantity;
            existing.InspectedWeight = dto.InspectedWeight;
            existing.UomId = dto.UomId;
            existing.Remarks = dto.Remarks;
            existing.UpdatedBy = request.UserId;
            existing.UpdatedOn = DateTime.UtcNow;

            await context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.FinishQualityCheck,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionQualityCheck,
                existing.Id, existing.CheckNo, previousRemark, existing.Remarks,
                existing.BranchId, existing.PlantId, request.UserId,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, ct);

            return Result<int>.Success(existing.Id, $"Production quality check {existing.CheckNo} updated.");
        }

        if (dto.RequestKey != Guid.Empty)
        {
            var dup = await context.ProductionQualityCheck.AsNoTracking()
                .FirstOrDefaultAsync(q => q.RequestKey == dto.RequestKey && q.BranchId == request.BranchId && !q.IsDelete, ct);
            if (dup != null)
                return Result<int>.Success(dup.Id, "Production quality check already saved (idempotent).");
        }

        var pendingStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(
            context, request.BranchId, StatusConstants.Groups.Quality, StatusConstants.Codes.Pending, ct);

        var entity = new Domain.Entities.Core.ProductionQualityCheck
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            CheckNo = DownstreamScopeHelper.GenerateDocNo("PQC", request.PlantId),
            SubjectType = subject,
            QualityPlanCheckpointId = dto.QualityPlanCheckpointId,
            ProductionBatchId = dto.ProductionBatchId,
            ProductionOperationId = dto.ProductionOperationId,
            WIPBatchId = dto.WIPBatchId,
            AgeingBatchItemId = dto.AgeingBatchItemId,
            SurfaceTreatmentOrderId = dto.SurfaceTreatmentOrderId,
            SurfaceTreatmentItemId = dto.SurfaceTreatmentItemId,
            ReworkResultId = dto.ReworkResultId,
            DieTrialId = dto.DieTrialId,
            InspectedQuantity = dto.InspectedQuantity,
            InspectedWeight = dto.InspectedWeight,
            UomId = dto.UomId,
            InspectorUserId = request.UserId,
            CheckDate = DateTime.UtcNow,
            StatusId = pendingStatusId,
            Remarks = dto.Remarks,
            RequestKey = dto.RequestKey == Guid.Empty ? Guid.NewGuid() : dto.RequestKey,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.ProductionQualityCheck.Add(entity);
        await context.SaveChangesAsync(ct);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.FinishQualityCheck,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionQualityCheck,
            entity.Id, entity.CheckNo, null, entity.Remarks,
            entity.BranchId, entity.PlantId, request.UserId,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, ct);

        return Result<int>.Success(entity.Id, $"Production quality check {entity.CheckNo} created.");
    }
}
