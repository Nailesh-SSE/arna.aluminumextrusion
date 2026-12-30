using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;

public record CompleteHomogenizationItemCommand(
    CompleteHomogenizationItemDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class CompleteHomogenizationItemCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CompleteHomogenizationItemCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CompleteHomogenizationItemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.OutputWeight <= 0 || dto.LossWeight < 0)
            return Result<int>.Failure("Output weight must be positive and loss weight cannot be negative.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var item = await context.HomogenizationBatchItem
                .FirstOrDefaultAsync(i => i.Id == dto.HomogenizationBatchItemId && i.BranchId == request.BranchId && i.PlantId == request.PlantId && !i.IsDelete, token);
            if (item == null)
                return Result<int>.Failure("Homogenization batch item not found in your scope.");

            if (item.OutputLotId.HasValue)
                return Result<int>.Failure("Output RawMaterialLot has already been credited for this homogenization item.");

            if (dto.OutputWeight + dto.LossWeight > item.Weight + 0.001m)
                return Result<int>.Failure("Output + Loss weight cannot exceed input weight.");

            var cast = await context.CastingBatch.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == item.CastingBatchId && !c.IsDelete, token);
            if (cast == null)
                return Result<int>.Failure("Linked CastingBatch not found.");

            var lotStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(
                context, request.BranchId, StatusConstants.Groups.LotStatus, StatusConstants.Codes.Available, token);

            var lot = new Domain.Entities.Core.RawMaterialLot
            {
                BranchId = item.BranchId,
                PlantId = item.PlantId,
                LotNumber = $"HMG-{cast.BatchNo}-{item.Id}",
                ItemId = dto.BilletItemId,
                AlloyId = cast.AlloyId,
                HeatNumber = cast.BatchNo,
                SourceType = "INTERNAL_CAST",
                DiameterMm = cast.Diameter,
                ReceivedPieces = item.Quantity,
                CurrentPieces = item.Quantity,
                ReceivedWeightKg = dto.OutputWeight,
                CurrentWeightKg = dto.OutputWeight,
                StatusId = lotStatus,
                Remarks = $"Homogenized output from CastingBatch {cast.BatchNo}",
                IsActive = true,
                IsDelete = false,
                CreatedBy = request.UserId,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = request.UserId,
                UpdatedOn = DateTime.UtcNow
            };
            context.RawMaterialLot.Add(lot);
            await context.SaveChangesAsync(token);

            item.OutputWeight = dto.OutputWeight;
            item.LossWeight = dto.LossWeight;
            item.OutputLotId = lot.Id;
            item.UpdatedBy = request.UserId;
            item.UpdatedOn = DateTime.UtcNow;

            await context.SaveChangesAsync(token);
            return Result<int>.Success(lot.Id, $"Homogenization completed and lot {lot.LotNumber} created.");
        }, ct);
    }
}
