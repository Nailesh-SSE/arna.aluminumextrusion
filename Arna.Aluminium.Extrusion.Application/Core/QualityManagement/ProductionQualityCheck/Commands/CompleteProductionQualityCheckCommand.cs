using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;

public record CompleteProductionQualityCheckCommand(
    CompleteProductionQualityCheckDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class CompleteProductionQualityCheckCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CompleteProductionQualityCheckCommand, Result<int>>
{
    private static readonly string[] AllowedResults = ["PASS", "FAIL", "HOLD", "CONDITIONAL"];

    public async Task<Result<int>> Handle(CompleteProductionQualityCheckCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var result = (dto.OverallResult ?? string.Empty).Trim().ToUpperInvariant();
        if (!AllowedResults.Contains(result))
            return Result<int>.Failure("OverallResult must be PASS, FAIL, HOLD, or CONDITIONAL.");

        var entity = await context.ProductionQualityCheck
            .FirstOrDefaultAsync(q => q.Id == dto.QualityCheckId
                && q.BranchId == request.BranchId
                && q.PlantId == request.PlantId
                && !q.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("Production quality check not found in your scope.");

        var statusCode = result switch
        {
            "PASS" => StatusConstants.Codes.Passed,
            "FAIL" => StatusConstants.Codes.Rejected,
            "HOLD" => StatusConstants.Codes.Hold,
            _ => StatusConstants.Codes.Conditional
        };

        var previousRemark = entity.Remarks;
        entity.OverallResult = result;
        entity.StatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(
            context, request.BranchId, StatusConstants.Groups.Quality, statusCode, ct);
        entity.InspectedDate = DateTime.UtcNow;
        entity.InspectorUserId = request.UserId;
        entity.IsConditionalApproval = result == "CONDITIONAL";
        if (dto.InspectedQuantity.HasValue) entity.InspectedQuantity = dto.InspectedQuantity;
        if (dto.InspectedWeight.HasValue) entity.InspectedWeight = dto.InspectedWeight;
        if (!string.IsNullOrWhiteSpace(dto.Remarks)) entity.Remarks = dto.Remarks;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);

        var pqcRemarkType = result switch
        {
            "PASS" => Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Approval,
            "FAIL" => Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection,
            "HOLD" => Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Hold,
            _ => Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Correction
        };

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.FinishQualityCheck,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionQualityCheck,
            entity.Id, entity.CheckNo, previousRemark, entity.Remarks,
            entity.BranchId, entity.PlantId, request.UserId, pqcRemarkType, ct);

        return Result<int>.Success(entity.Id, $"Production quality check {entity.CheckNo} completed as {result}.");
    }
}
