using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;

public record MoveFinishedGoodsBundleCommand(
    MoveFinishedGoodsBundleDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class MoveFinishedGoodsBundleCommandHandler(IApplicationDbContext context)
    : IRequestHandler<MoveFinishedGoodsBundleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(MoveFinishedGoodsBundleCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.RequestKey != Guid.Empty)
        {
            var existing = await context.FinishedGoodsTransaction.AsNoTracking()
                .FirstOrDefaultAsync(t => t.RequestKey == dto.RequestKey && t.BranchId == request.BranchId && !t.IsDelete, ct);
            if (existing != null)
                return Result<int>.Success(existing.Id, "Finished goods move already recorded (idempotent).");
        }

        var bundle = await context.Bundle.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == dto.BundleId && b.BranchId == request.BranchId && b.PlantId == request.PlantId && !b.IsDelete, ct);
        if (bundle == null)
            return Result<int>.Failure("Bundle not found in your scope.");

        var lastTx = await context.FinishedGoodsTransaction.AsNoTracking()
            .Where(t => t.BundleId == bundle.Id && !t.IsDelete)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);
        if (lastTx == null)
            return Result<int>.Failure("Bundle has not been received into Finished Goods yet.");

        var moveTx = new Domain.Entities.Core.FinishedGoodsTransaction
        {
            CompanyId = bundle.CompanyId,
            BranchId = bundle.BranchId,
            PlantId = bundle.PlantId,
            BundleId = bundle.Id,
            TransactionType = "LOCATION_MOVE",
            FromLocationId = lastTx.ToLocationId,
            ToLocationId = dto.ToLocationId,
            WarehouseId = dto.WarehouseId,
            Quantity = bundle.Quantity,
            UomId = bundle.UomId,
            Weight = bundle.GrossWeight,
            TransactionDate = DateTime.UtcNow,
            PerformedByUserId = request.UserId,
            RequestKey = dto.RequestKey == Guid.Empty ? Guid.NewGuid() : dto.RequestKey,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };
        context.FinishedGoodsTransaction.Add(moveTx);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(moveTx.Id, $"Bundle {bundle.BundleNo} moved to location #{dto.ToLocationId}.");
    }
}
