using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.GoodsReceiptTests.Queries;

public class GoodsReceiptQueryTests
{
    [Fact]
    public async Task GetAllGoodsReceipts_ShouldFilterDeletedAndInactive()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.GoodsReceipt.AddRange(
            new GoodsReceipt { BranchId = 1, PlantId = 1, GoodsReceiptNo = "GRN-ACT-1", SupplierId = 1, ReceiptDateTime = DateTime.UtcNow, StatusId = 1, IsActive = true, IsDelete = false },
            new GoodsReceipt { BranchId = 1, PlantId = 1, GoodsReceiptNo = "GRN-INACT", SupplierId = 1, ReceiptDateTime = DateTime.UtcNow, StatusId = 1, IsActive = false, IsDelete = false },
            new GoodsReceipt { BranchId = 1, PlantId = 1, GoodsReceiptNo = "GRN-DEL", SupplierId = 1, ReceiptDateTime = DateTime.UtcNow, StatusId = 1, IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllGoodsReceiptsQueryHandler(context);
        var result = await handler.Handle(new GetAllGoodsReceiptsQuery(1, 1), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("GRN-ACT-1", result[0].GoodsReceiptNo);
    }

    [Fact]
    public async Task GetGoodsReceiptById_IncludesItemLines()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var grn = new GoodsReceipt
        {
            BranchId = 1,
            PlantId = 1,
            GoodsReceiptNo = "GRN-DETAIL-1",
            SupplierId = 1,
            ReceiptDateTime = DateTime.UtcNow,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.GoodsReceipt.Add(grn);
        await context.SaveChangesAsync();

        context.GoodsReceiptItem.Add(new GoodsReceiptItem
        {
            GoodsReceiptId = grn.Id,
            LineNo = 1,
            ItemId = 1,
            ReceivedQuantity = 50,
            UomId = 1,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new GetGoodsReceiptByIdQueryHandler(context);
        var result = await handler.Handle(new GetGoodsReceiptByIdQuery(grn.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("GRN-DETAIL-1", result.GoodsReceiptNo);
        Assert.Single(result.Items);
        Assert.Equal(50m, result.Items[0].ReceivedQuantity);
    }
}

