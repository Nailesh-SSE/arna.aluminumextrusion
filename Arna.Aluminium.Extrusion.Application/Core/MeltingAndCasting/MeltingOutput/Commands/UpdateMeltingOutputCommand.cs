using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingOutput.Commands;

public record UpdateMeltingOutputCommand(MeltingOutputRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateMeltingOutputCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateMeltingOutputCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateMeltingOutputCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingOutput
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingOutput record not found in your scope.");

        entity.MeltingBatchId = request.Dto.MeltingBatchId;
        entity.OutputType = request.Dto.OutputType;
        entity.CastingBatchId = request.Dto.CastingBatchId;
        entity.ItemId = request.Dto.ItemId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.OutputDateTime = request.Dto.OutputDateTime;
        entity.ReasonCodeId = request.Dto.ReasonCodeId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingOutput updated successfully.");
    }
}