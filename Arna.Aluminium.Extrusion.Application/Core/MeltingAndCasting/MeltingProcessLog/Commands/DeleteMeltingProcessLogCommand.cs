using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Commands;

public record DeleteMeltingProcessLogCommand(int Id, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class DeleteMeltingProcessLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteMeltingProcessLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(DeleteMeltingProcessLogCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingProcessLog
            .FirstOrDefaultAsync(e => e.Id == request.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingProcessLog record not found in your scope.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingProcessLog deleted successfully.");
    }
}