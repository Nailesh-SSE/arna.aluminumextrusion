using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Commands;

public record UpdateMeltingProcessLogCommand(MeltingProcessLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateMeltingProcessLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateMeltingProcessLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateMeltingProcessLogCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingProcessLog
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingProcessLog record not found in your scope.");

        entity.MeltingBatchId = request.Dto.MeltingBatchId;
        entity.ProcessId = request.Dto.ProcessId;
        entity.StartTime = request.Dto.StartTime;
        entity.EndTime = request.Dto.EndTime;
        entity.UserId = request.Dto.UserId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingProcessLog updated successfully.");
    }
}