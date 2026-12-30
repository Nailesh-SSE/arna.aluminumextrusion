using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;

public record CreateQualityReleaseSplitCommand(CreateQualityReleaseSplitDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityReleaseSplitCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityReleaseSplitCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityReleaseSplitCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        return await context.ExecuteInTransactionAsync(async token =>
        {
            var wip = await context.WIPBatch.AsNoTracking().FirstOrDefaultAsync(w => w.Id == dto.WIPBatchId && !w.IsDelete, token);
            if (wip == null || wip.BranchId != request.BranchId || wip.PlantId != request.PlantId)
                return Result<int>.Failure("WIP batch not found in your plant scope.");

            var check = await context.ProductionQualityCheck.AsNoTracking().FirstOrDefaultAsync(q => q.Id == dto.QualityCheckId && !q.IsDelete, token);
            if (check == null || check.BranchId != request.BranchId || check.PlantId != request.PlantId)
                return Result<int>.Failure("Quality check not found in your plant scope.");

            if (dto.ApprovedQuantity < 0 || dto.HeldQuantity < 0 || dto.FailedQuantity < 0 ||
                dto.ApprovedWeight < 0 || dto.FailedWeight < 0)
                return Result<int>.Failure("Decision quantities and weights cannot be negative.");

            // T18: Total approved + held + failed cannot exceed WIP quantity
            var totalQty = dto.ApprovedQuantity + dto.HeldQuantity + dto.FailedQuantity;
            if (totalQty <= 0 || totalQty > wip.Quantity)
                return Result<int>.Failure($"Total decision quantity ({totalQty}) must be positive and cannot exceed WIP ({wip.Quantity}).");

            if (dto.FailedQuantity > 0 && (!dto.FailReasonCodeId.HasValue || dto.FailReasonCodeId.Value <= 0))
                return Result<int>.Failure("A reason code is required for failed/NCR quantity.");

            var releasedStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.QualityRelease, StatusConstants.Codes.Released, token);
            var openNcrId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.NonConformance, StatusConstants.Codes.Open, token);

            int releaseId = 0;

            if (dto.ApprovedQuantity > 0)
            {
                var release = new Domain.Entities.Core.QualityRelease
                {
                    CompanyId = wip.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    QualityCheckId = check.Id,
                    ProductionBatchId = wip.ProductionBatchId,
                    WIPBatchId = wip.Id,
                    ReleaseNo = DownstreamScopeHelper.GenerateDocNo("QR", request.PlantId),
                    ReleaseDate = DateTime.UtcNow,
                    ReleasedByUserId = request.UserId,
                    ReleasedQuantity = dto.ApprovedQuantity,
                    ReleasedWeight = dto.ApprovedWeight,
                    UomId = wip.UomId,
                    StatusId = releasedStatusId,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                };
                context.QualityRelease.Add(release);
                await context.SaveChangesAsync(token);
                releaseId = release.Id;
            }

            if (dto.FailedQuantity > 0)
            {
                context.NonConformance.Add(new Domain.Entities.Core.NonConformance
                {
                    CompanyId = wip.CompanyId,
                    BranchId = request.BranchId,
                    PlantId = request.PlantId,
                    NCRNo = DownstreamScopeHelper.GenerateDocNo("NCR", request.PlantId),
                    ProductionBatchId = wip.ProductionBatchId,
                    WIPBatchId = wip.Id,
                    QualityCheckId = check.Id,
                    ProcessId = wip.ProcessId,
                    ReasonCodeId = dto.FailReasonCodeId!.Value,
                    Severity = string.IsNullOrWhiteSpace(dto.FailSeverity) ? "MAJOR" : dto.FailSeverity.Trim().ToUpperInvariant(),
                    Disposition = "HOLD",
                    StatusId = openNcrId,
                    RaisedByUserId = request.UserId,
                    AffectedQuantity = dto.FailedQuantity,
                    AffectedWeight = dto.FailedWeight,
                    UomId = wip.UomId,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow
                });
                await context.SaveChangesAsync(token);
            }

            return Result<int>.Success(releaseId, $"Quality decision saved: {dto.ApprovedQuantity} approved, {dto.HeldQuantity} held, {dto.FailedQuantity} NCR.");
        }, ct);
    }
}
