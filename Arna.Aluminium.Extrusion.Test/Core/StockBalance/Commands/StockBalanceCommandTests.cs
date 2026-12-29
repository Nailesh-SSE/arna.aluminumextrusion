using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using StockBalanceEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StockBalance;

namespace Arna.Aluminium.Extrusion.Test.Core.StockBalanceTests.Commands;

public class StockBalanceCommandTests
{
    [Fact]
    public async Task AdjustStockBalance_WithValidAdjustedQuantity_ShouldUpdateAndAudit()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var stock = new StockBalanceEntity
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseId = 1,
            ItemId = 1,
            Quantity = 100m,
            WeightKg = 4000m,
            ReservedQuantity = 10m,
            UomId = 1,
            LastMovementDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false
        };
        context.StockBalance.Add(stock);
        await context.SaveChangesAsync();

        var handler = new AdjustStockBalanceCommandHandler(context);
        var dto = new StockAdjustmentDto
        {
            Id = stock.Id,
            AdjustedQuantity = 120m, // +20 physical count
            AdjustedWeightKg = 4800m,
            Reason = "Cycle count adjustment found 2 extra bundles",
            UpdatedBy = 2
        };

        var result = await handler.Handle(new AdjustStockBalanceCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var updated = await context.StockBalance.FirstAsync(s => s.Id == stock.Id);
        Assert.Equal(120m, updated.Quantity);
        Assert.Equal(4800m, updated.WeightKg);
        Assert.Equal(2, updated.UpdatedBy);
    }

    [Fact]
    public async Task AdjustStockBalance_WhenNegativeQuantity_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var stock = new StockBalanceEntity
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseId = 1,
            ItemId = 1,
            Quantity = 50m,
            UomId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.StockBalance.Add(stock);
        await context.SaveChangesAsync();

        var handler = new AdjustStockBalanceCommandHandler(context);
        var dto = new StockAdjustmentDto
        {
            Id = stock.Id,
            AdjustedQuantity = -5m,
            Reason = "Invalid adjustment count"
        };

        var result = await handler.Handle(new AdjustStockBalanceCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("cannot be negative", result.Message);
    }
}

