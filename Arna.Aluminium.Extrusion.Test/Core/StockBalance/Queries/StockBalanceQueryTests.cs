using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using StockBalanceEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StockBalance;

namespace Arna.Aluminium.Extrusion.Test.Core.StockBalanceTests.Queries;

public class StockBalanceQueryTests
{
    [Fact]
    public async Task GetStockBalances_ShouldFilterOutDeletedAndMatchWarehouse()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.StockBalance.AddRange(
            new StockBalanceEntity { BranchId = 1, PlantId = 1, WarehouseId = 1, ItemId = 1, Quantity = 100, ReservedQuantity = 20, UomId = 1, LastMovementDate = DateTime.UtcNow, IsActive = true, IsDelete = false },
            new StockBalanceEntity { BranchId = 1, PlantId = 1, WarehouseId = 2, ItemId = 1, Quantity = 50, ReservedQuantity = 0, UomId = 1, LastMovementDate = DateTime.UtcNow, IsActive = true, IsDelete = false },
            new StockBalanceEntity { BranchId = 1, PlantId = 1, WarehouseId = 1, ItemId = 1, Quantity = 200, ReservedQuantity = 0, UomId = 1, LastMovementDate = DateTime.UtcNow, IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetStockBalancesQueryHandler(context);
        var result = await handler.Handle(new GetStockBalancesQuery(1, 1, 1, 1), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(100m, result[0].Quantity);
        Assert.Equal(20m, result[0].ReservedQuantity);
    }
}

