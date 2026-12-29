using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;

public record UpdateBarcodeLabelCommand(BarcodeLabelRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateBarcodeLabelCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBarcodeLabelCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateBarcodeLabelCommand request, CancellationToken ct)
    {
        var entity = await context.BarcodeLabel
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("BarcodeLabel record not found in your scope.");

        entity.BarcodeType = request.Dto.BarcodeType;
        entity.BarcodeValue = request.Dto.BarcodeValue;
        entity.EntityType = request.Dto.EntityType;
        entity.EntityId = request.Dto.EntityId;
        entity.LabelType = request.Dto.LabelType;
        entity.PrintedOn = request.Dto.PrintedOn;
        entity.PrintStatus = request.Dto.PrintStatus;
        entity.IsPrimary = request.Dto.IsPrimary;
        entity.EntityReferenceNo = request.Dto.EntityReferenceNo;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BarcodeLabel updated successfully.");
    }
}