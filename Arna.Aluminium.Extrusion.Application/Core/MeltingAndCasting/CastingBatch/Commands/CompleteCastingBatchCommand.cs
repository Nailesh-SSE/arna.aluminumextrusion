using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;

public record CompleteCastingBatchCommand(
    CompleteCastingBatchDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class CompleteCastingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CompleteCastingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CompleteCastingBatchCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.GoodWeight < 0 || dto.RejectedWeight < 0 || dto.LossWeight < 0)
            return Result<int>.Failure("Weights cannot be negative.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var cast = await context.CastingBatch
                .FirstOrDefaultAsync(c => c.Id == dto.CastingBatchId && c.BranchId == request.BranchId && c.PlantId == request.PlantId && !c.IsDelete, token);
            if (cast == null)
                return Result<int>.Failure("Casting batch not found in your scope.");

            if (dto.PostDirectlyToLot && cast.OutputLotId.HasValue)
                return Result<int>.Failure("Output RawMaterialLot has already been credited for this casting batch.");

            var allocatedWeight = cast.Weight ?? 0m;
            if (allocatedWeight > 0 && dto.GoodWeight + dto.RejectedWeight + dto.LossWeight > allocatedWeight + 0.001m)
                return Result<int>.Failure($"Good + Rejected + Loss ({dto.GoodWeight + dto.RejectedWeight + dto.LossWeight} kg) exceeds cast weight ({allocatedWeight} kg).");

            var completedStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(
                context, request.BranchId, StatusConstants.Groups.CastingBatch, StatusConstants.Codes.Completed, token);

            cast.LossWeight = dto.LossWeight;
            cast.EndTime = DateTime.UtcNow;
            cast.StatusId = completedStatus;
            cast.UpdatedBy = request.UserId;
            cast.UpdatedOn = DateTime.UtcNow;

            if (dto.RejectedWeight > 0 && dto.RejectionReasonCodeId.HasValue)
            {
                context.CastingRejection.Add(new Domain.Entities.Core.CastingRejection
                {
                    CompanyId = cast.CompanyId,
                    BranchId = cast.BranchId,
                    PlantId = cast.PlantId,
                    CastingBatchId = cast.Id,
                    ReasonCodeId = dto.RejectionReasonCodeId.Value,
                    RejectionWeight = dto.RejectedWeight,
                    RejectionDate = DateTime.UtcNow,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.UserId,
                    UpdatedOn = DateTime.UtcNow
                });
            }

            if (dto.PostDirectlyToLot && dto.GoodWeight > 0 && dto.BilletItemId.HasValue)
            {
                var lotStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(
                    context, request.BranchId, StatusConstants.Groups.LotStatus, StatusConstants.Codes.Available, token);

                var heatNumbers = await (from o in context.MeltingOutput.AsNoTracking()
                                         join m in context.MeltingBatch.AsNoTracking() on o.MeltingBatchId equals m.Id
                                         where o.CastingBatchId == cast.Id && !o.IsDelete
                                         select m.HeatNo).Distinct().ToListAsync(token);

                var lot = new Domain.Entities.Core.RawMaterialLot
                {
                    BranchId = cast.BranchId,
                    PlantId = cast.PlantId,
                    LotNumber = $"LOT-{cast.BatchNo}",
                    ItemId = dto.BilletItemId.Value,
                    AlloyId = cast.AlloyId,
                    HeatNumber = heatNumbers.Count > 0 ? string.Join(",", heatNumbers) : cast.BatchNo,
                    SourceType = "INTERNAL_CAST",
                    DiameterMm = cast.Diameter,
                    ReceivedPieces = cast.OutputQuantity ?? 1m,
                    CurrentPieces = cast.OutputQuantity ?? 1m,
                    ReceivedWeightKg = dto.GoodWeight,
                    CurrentWeightKg = dto.GoodWeight,
                    StatusId = lotStatus,
                    Remarks = $"Direct cast output from {cast.BatchNo}",
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = request.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = request.UserId,
                    UpdatedOn = DateTime.UtcNow
                };
                context.RawMaterialLot.Add(lot);
                await context.SaveChangesAsync(token);
                cast.OutputLotId = lot.Id;
            }

            await context.SaveChangesAsync(token);
            return Result<int>.Success(cast.Id, $"Casting batch {cast.BatchNo} completed.");
        }, ct);
    }
}
