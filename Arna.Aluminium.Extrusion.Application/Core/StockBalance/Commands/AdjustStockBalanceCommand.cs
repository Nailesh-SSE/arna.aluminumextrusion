using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;

public class AdjustStockBalanceCommand : IRequest<Result>
{
    public StockAdjustmentDto Dto { get; set; } = new();

    public AdjustStockBalanceCommand() { }
    public AdjustStockBalanceCommand(StockAdjustmentDto dto) => Dto = dto;
}

public class AdjustStockBalanceCommandHandler : IRequestHandler<AdjustStockBalanceCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public AdjustStockBalanceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(AdjustStockBalanceCommand request, CancellationToken cancellationToken)
    {
        var stock = await _context.StockBalance
            .FirstOrDefaultAsync(s => s.Id == request.Dto.Id && !s.IsDelete, cancellationToken);

        if (stock == null)
            return Result.Failure("Stock balance record not found.");

        if (request.Dto.AdjustedQuantity < 0)
            return Result.Failure("Adjusted quantity cannot be negative.");

        if (request.Dto.AdjustedWeightKg.HasValue && request.Dto.AdjustedWeightKg.Value < 0)
            return Result.Failure("Adjusted weight cannot be negative.");

        if (request.Dto.AdjustedQuantity < stock.ReservedQuantity)
            return Result.Failure($"Adjusted quantity ({request.Dto.AdjustedQuantity:N2}) cannot be less than currently reserved quantity ({stock.ReservedQuantity:N2}).");

        Domain.Entities.Core.RawMaterialLot? lot = null;
        if (stock.RawMaterialLotId.HasValue)
        {
            lot = await _context.RawMaterialLot
                .FirstOrDefaultAsync(l => l.Id == stock.RawMaterialLotId.Value && !l.IsDelete, cancellationToken);
            if (lot != null)
            {
                var lotStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == lot.StatusId && !s.IsDelete, cancellationToken);
                if (lotStatus != null && (lotStatus.StatusCode == "HOLD" || lotStatus.StatusCode == "RETURNED" || lotStatus.StatusCode == "SCRAPPED"))
                    return Result.Failure($"Cannot adjust stock for Lot '{lot.LotNumber}' because it is in '{lotStatus.StatusName}' status. Resolve via Quality Check or Inward Return first.");

                if (request.Dto.AdjustedQuantity > lot.ReceivedPieces)
                    return Result.Failure($"Adjusted quantity ({request.Dto.AdjustedQuantity:N2}) cannot exceed the QA-received lot quantity ({lot.ReceivedPieces:N2}).");

                if (request.Dto.AdjustedWeightKg.HasValue && lot.ReceivedWeightKg > 0 && request.Dto.AdjustedWeightKg.Value > lot.ReceivedWeightKg)
                    return Result.Failure($"Adjusted weight ({request.Dto.AdjustedWeightKg.Value:N2} kg) cannot exceed the QA-received lot weight ({lot.ReceivedWeightKg:N2} kg).");
            }
        }

        stock.Quantity = request.Dto.AdjustedQuantity;
        if (request.Dto.AdjustedWeightKg.HasValue)
            stock.WeightKg = request.Dto.AdjustedWeightKg.Value;

        stock.LastMovementDate = DateTime.UtcNow;
        stock.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        stock.UpdatedOn = DateTime.Now;

        if (lot != null)
        {
            lot.CurrentPieces = stock.Quantity;
            if (stock.WeightKg.HasValue)
                lot.CurrentWeightKg = stock.WeightKg.Value;
            lot.UpdatedBy = stock.UpdatedBy;
            lot.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Stock balance adjusted successfully.");
    }
}

