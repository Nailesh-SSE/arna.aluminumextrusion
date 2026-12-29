using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;

public record UpdateSurfaceTreatmentProcessLogCommand(SurfaceTreatmentProcessLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateSurfaceTreatmentProcessLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateSurfaceTreatmentProcessLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateSurfaceTreatmentProcessLogCommand request, CancellationToken ct)
    {
        var entity = await context.SurfaceTreatmentProcessLog
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("SurfaceTreatmentProcessLog record not found in your scope.");

        entity.SurfaceTreatmentOrderId = request.Dto.SurfaceTreatmentOrderId;
        entity.MachineId = request.Dto.MachineId;
        entity.SequenceNo = request.Dto.SequenceNo;
        entity.TreatmentMasterId = request.Dto.TreatmentMasterId;
        entity.OperatorUserId = request.Dto.OperatorUserId;
        entity.StartTime = request.Dto.StartTime;
        entity.EndTime = request.Dto.EndTime;
        entity.InputQuantity = request.Dto.InputQuantity;
        entity.OutputQuantity = request.Dto.OutputQuantity;
        entity.InputWeight = request.Dto.InputWeight;
        entity.OutputWeight = request.Dto.OutputWeight;
        entity.ParameterData = request.Dto.ParameterData;
        entity.StatusId = request.Dto.StatusId;
        entity.SurfaceTreatmentItemId = request.Dto.SurfaceTreatmentItemId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceTreatmentProcessLog updated successfully.");
    }
}