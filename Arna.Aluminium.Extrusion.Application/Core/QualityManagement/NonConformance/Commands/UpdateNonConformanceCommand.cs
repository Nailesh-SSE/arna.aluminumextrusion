using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Commands;

public record UpdateNonConformanceCommand(NonConformanceRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateNonConformanceCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateNonConformanceCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateNonConformanceCommand request, CancellationToken ct)
    {
        var entity = await context.NonConformance
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("NonConformance record not found in your scope.");

        entity.NCRNo = request.Dto.NCRNo;
        entity.RawMaterialLotId = request.Dto.RawMaterialLotId;
        entity.ProductionBatchId = request.Dto.ProductionBatchId;
        entity.QualityCheckId = request.Dto.QualityCheckId;
        entity.ProcessId = request.Dto.ProcessId;
        entity.ReasonCodeId = request.Dto.ReasonCodeId;
        entity.Severity = request.Dto.Severity;
        entity.Disposition = request.Dto.Disposition;
        entity.StatusId = request.Dto.StatusId;
        entity.RaisedByUserId = request.Dto.RaisedByUserId;
        entity.WIPBatchId = request.Dto.WIPBatchId;
        entity.AffectedQuantity = request.Dto.AffectedQuantity;
        entity.UomId = request.Dto.UomId;
        entity.AffectedWeight = request.Dto.AffectedWeight;
        entity.ProductionRejectionId = request.Dto.ProductionRejectionId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "NonConformance updated successfully.");
    }
}