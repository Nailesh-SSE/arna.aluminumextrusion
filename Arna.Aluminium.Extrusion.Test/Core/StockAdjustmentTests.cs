using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using LotEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.RawMaterialLot;
using StockEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StockBalance;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class StockAdjustmentTests
{
    private static async Task<(int StockId, int LotId)> SeedLotAndStockAsync(
        ApplicationDbContext context,
        decimal receivedPieces = 45m,
        decimal currentPieces = 45m,
        decimal receivedWeightKg = 11250m,
        decimal currentWeightKg = 11250m,
        decimal reservedQuantity = 0m,
        string lotStatusCode = "ACTIVE")
    {
        var branch = await context.Branch.FirstAsync(c => !c.IsDelete);
        var plant = await context.Plant.FirstAsync(p => p.BranchId == branch.Id && !p.IsDelete);

        var status = await context.StatusMaster.FirstOrDefaultAsync(
            s => s.StatusGroup == "LOT_STATUS" && s.StatusCode == lotStatusCode && !s.IsDelete);
        if (status == null)
        {
            status = new Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster
            {
                BranchId = branch.Id,
                StatusGroup = "LOT_STATUS",
                StatusCode = lotStatusCode,
                StatusName = lotStatusCode,
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            };
            context.StatusMaster.Add(status);
            await context.SaveChangesAsync();
        }

        var lot = new LotEntity
        {
            BranchId = branch.Id,
            PlantId = plant.Id,
            LotNumber = $"LOT-TEST-{Guid.NewGuid():N}"[..20],
            ItemId = 1,
            AlloyId = 1,
            HeatNumber = "HT-6063-01",
            SourceType = "INWARD_GRN",
            ReceivedPieces = receivedPieces,
            CurrentPieces = currentPieces,
            ReceivedWeightKg = receivedWeightKg,
            CurrentWeightKg = currentWeightKg,
            StatusId = status.Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.RawMaterialLot.Add(lot);
        await context.SaveChangesAsync();

        var stock = new StockEntity
        {
            BranchId = branch.Id,
            PlantId = plant.Id,
            WarehouseId = 1,
            ItemId = 1,
            RawMaterialLotId = lot.Id,
            Quantity = currentPieces,
            WeightKg = currentWeightKg,
            ReservedQuantity = reservedQuantity,
            ReservedWeightKg = 0m,
            UomId = 1,
            LastMovementDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.StockBalance.Add(stock);
        await context.SaveChangesAsync();

        return (stock.Id, lot.Id);
    }

    [Fact]
    public async Task Adjust_Fails_WhenQuantityExceedsQaReceivedLotPieces()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, _) = await SeedLotAndStockAsync(context, receivedPieces: 45m, currentPieces: 45m);

        var handler = new AdjustStockBalanceCommandHandler(context);
        var result = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = 46m,
            AdjustedWeightKg = 11250m,
            Reason = "Attempt to increase above QA received",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("cannot exceed the QA-received lot quantity", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Adjust_Fails_WhenWeightExceedsQaReceivedLotWeight()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, _) = await SeedLotAndStockAsync(context, receivedWeightKg: 11250m, currentWeightKg: 11250m);

        var handler = new AdjustStockBalanceCommandHandler(context);
        var result = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = 45m,
            AdjustedWeightKg = 11500m,
            Reason = "Attempt to increase weight above QA received",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("cannot exceed the QA-received lot weight", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Adjust_Fails_WhenQuantityBelowReservedQuantity()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, _) = await SeedLotAndStockAsync(context, receivedPieces: 45m, currentPieces: 45m, reservedQuantity: 20m);

        var handler = new AdjustStockBalanceCommandHandler(context);
        var result = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = 15m,
            AdjustedWeightKg = 3750m,
            Reason = "Attempt to reduce below reserved",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("cannot be less than currently reserved quantity", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Adjust_Fails_WhenQuantityOrWeightIsNegative()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, _) = await SeedLotAndStockAsync(context);

        var handler = new AdjustStockBalanceCommandHandler(context);

        var negQty = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = -1m,
            AdjustedWeightKg = 1000m,
            Reason = "Negative qty",
            UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(negQty.IsSuccess);

        var negWt = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = 40m,
            AdjustedWeightKg = -5m,
            Reason = "Negative weight",
            UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(negWt.IsSuccess);
    }

    [Fact]
    public async Task Adjust_Fails_WhenLotIsOnHold()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, _) = await SeedLotAndStockAsync(context, lotStatusCode: "HOLD");

        var handler = new AdjustStockBalanceCommandHandler(context);
        var result = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = 40m,
            AdjustedWeightKg = 10000m,
            Reason = "Lot on hold",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("HOLD", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Adjust_Succeeds_WhenDownwardWithinReservedAndQaReceivedBounds()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, lotId) = await SeedLotAndStockAsync(
            context, receivedPieces: 45m, currentPieces: 45m,
            receivedWeightKg: 11250m, currentWeightKg: 11250m, reservedQuantity: 20m);

        var handler = new AdjustStockBalanceCommandHandler(context);
        var result = await handler.Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = stockId,
            AdjustedQuantity = 42m,
            AdjustedWeightKg = 10500m,
            Reason = "Physical yard cycle count found 3 damaged billets",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var updatedStock = await context.StockBalance.FirstAsync(s => s.Id == stockId);
        var updatedLot = await context.RawMaterialLot.FirstAsync(l => l.Id == lotId);
        Assert.Equal(42m, updatedStock.Quantity);
        Assert.Equal(10500m, updatedStock.WeightKg);
        Assert.Equal(42m, updatedLot.CurrentPieces);
        Assert.Equal(10500m, updatedLot.CurrentWeightKg);
    }
}
