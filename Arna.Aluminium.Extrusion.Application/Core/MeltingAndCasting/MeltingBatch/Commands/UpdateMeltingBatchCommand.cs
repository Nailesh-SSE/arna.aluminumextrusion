using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Commands;

public record UpdateMeltingBatchCommand(MeltingBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateMeltingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateMeltingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateMeltingBatchCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingBatch
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingBatch record not found in your scope.");

        entity.MachineId = request.Dto.MachineId;
        entity.Code = request.Dto.Code;
        entity.HeatNo = request.Dto.HeatNo;
        entity.TargetAlloyId = request.Dto.TargetAlloyId;
        entity.ActualAlloyId = request.Dto.ActualAlloyId;
        entity.StartTime = request.Dto.StartTime;
        entity.EndTime = request.Dto.EndTime;
        entity.OperatorUserId = request.Dto.OperatorUserId;
        entity.SupervisorUserId = request.Dto.SupervisorUserId;
        entity.TotalInputWeight = request.Dto.TotalInputWeight;
        entity.TotalOutputWeight = request.Dto.TotalOutputWeight;
        entity.RejectedWeight = request.Dto.RejectedWeight;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingBatch updated successfully.");
    }
}