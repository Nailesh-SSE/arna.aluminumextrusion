using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProductionOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProductionOrder;

namespace Arna.Aluminium.Extrusion.Test.Core.ProductionOrderTests.Queries;

public class ProductionOrderQueryTests
{
    [Fact]
    public async Task GetAllProductionOrders_ShouldFilterDeletedAndInactive()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.ProductionOrder.AddRange(
            new ProductionOrderEntity { BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-ACT-1", StatusId = 1, OrderType = "MAKE_TO_ORDER", IsActive = true, IsDelete = false },
            new ProductionOrderEntity { BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-INACT", StatusId = 1, OrderType = "MAKE_TO_ORDER", IsActive = false, IsDelete = false },
            new ProductionOrderEntity { BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-DEL", StatusId = 1, OrderType = "MAKE_TO_ORDER", IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllProductionOrdersQueryHandler(context);
        var result = await handler.Handle(new GetAllProductionOrdersQuery(1, 1), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.ProductionOrderNo == "PO-DEL");
    }
}

