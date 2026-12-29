using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Commands;

public record DeleteMeltingRawMaterialCommand(int Id, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class DeleteMeltingRawMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteMeltingRawMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(DeleteMeltingRawMaterialCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingRawMaterial
            .FirstOrDefaultAsync(e => e.Id == request.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingRawMaterial record not found in your scope.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingRawMaterial deleted successfully.");
    }
}