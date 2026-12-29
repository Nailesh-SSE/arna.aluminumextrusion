using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Commands;

public record UpdateBilletCastMasterCommand(BilletCastMasterRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateBilletCastMasterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBilletCastMasterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateBilletCastMasterCommand request, CancellationToken ct)
    {
        var entity = await context.BilletCastMaster
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("BilletCastMaster record not found in your scope.");

        entity.BilletCode = request.Dto.BilletCode;
        entity.AlloyId = request.Dto.AlloyId;
        entity.DiameterMm = request.Dto.DiameterMm;
        entity.StandardLengthMm = request.Dto.StandardLengthMm;
        entity.Description = request.Dto.Description;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BilletCastMaster updated successfully.");
    }
}