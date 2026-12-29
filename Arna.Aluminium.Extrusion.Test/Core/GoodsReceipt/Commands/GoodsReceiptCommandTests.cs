using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using SupplierEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Supplier;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.GoodsReceiptTests.Commands;

public class GoodsReceiptCommandTests
{
    private async Task<(int BranchId, int PlantId, int SupplierId, int StatusId)> SeedPrerequisitesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var supplier = new SupplierEntity
        {
            BranchId = 1,
            SupplierCode = "SUP-GRN-TEST",
            SupplierName = "Billet Supplier Test",
            IsActive = true,
            IsDelete = false
        };
        context.Supplier.Add(supplier);

        var status = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "GOODS_RECEIPT",
            StatusCode = "POSTED",
            StatusName = "Posted",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(status);

        await context.SaveChangesAsync();
        return (1, 1, supplier.Id, status.Id);
    }

    [Fact]
    public async Task CreateGoodsReceipt_WithValidItems_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, supplierId, statusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateGoodsReceiptCommandHandler(context);
        var dto = new CreateGoodsReceiptDto
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-2026-T1",
            SupplierId = supplierId,
            ReceiptDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateGoodsReceiptItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    ReceivedQuantity = 20,
                    ReceivedWeightKg = 800,
                    UomId = 1
                }
            }
        };

        var result = await handler.Handle(new CreateGoodsReceiptCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var grn = await context.GoodsReceipt.FirstAsync(g => g.Id == result.Data);
        Assert.Equal("GRN-2026-T1", grn.GoodsReceiptNo);
        var grnItems = await context.GoodsReceiptItem.Where(gi => gi.GoodsReceiptId == grn.Id).ToListAsync();
        Assert.Single(grnItems);
    }

    [Fact]
    public async Task PostGoodsReceipt_ShouldGenerateLotsAndStockBalance()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, supplierId, statusId) = await SeedPrerequisitesAsync(context);

        var createHandler = new CreateGoodsReceiptCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-POST-01",
            SupplierId = supplierId,
            ReceiptDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateGoodsReceiptItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    HeatNumber = "HEAT-X1",
                    ReceivedQuantity = 30,
                    ReceivedWeightKg = 1200,
                    UomId = 1,
                    WarehouseId = 1
                }
            }
        }), CancellationToken.None);

        var postHandler = new PostGoodsReceiptCommandHandler(context);
        var postResult = await postHandler.Handle(new PostGoodsReceiptCommand(createResult.Data, 1), CancellationToken.None);

        Assert.True(postResult.IsSuccess);

        var lot = await context.RawMaterialLot.FirstOrDefaultAsync(l => l.HeatNumber == "HEAT-X1");
        Assert.NotNull(lot);
        Assert.Equal(30m, lot.CurrentPieces);

        var stock = await context.StockBalance.FirstOrDefaultAsync(s => s.ItemId == 1 && s.RawMaterialLotId == lot.Id);
        Assert.NotNull(stock);
        Assert.Equal(30m, stock.Quantity);
    }

    [Fact]
    public async Task DeleteGoodsReceipt_WhenDraft_SetsIsDeleteTrueAndIsActiveFalse()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, supplierId, _) = await SeedPrerequisitesAsync(context);
        var draftStatus = new StatusMasterEntity { BranchId = 1, StatusGroup = "GOODS_RECEIPT", StatusCode = "DRAFT", StatusName = "Draft", IsActive = true, IsDelete = false };
        context.StatusMaster.Add(draftStatus);
        await context.SaveChangesAsync();

        var createHandler = new CreateGoodsReceiptCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-DEL-01",
            SupplierId = supplierId,
            ReceiptDateTime = DateTime.UtcNow,
            StatusId = draftStatus.Id,
            Items = new List<CreateGoodsReceiptItemDto>
            {
                new() { LineNo = 1, ItemId = 1, ReceivedQuantity = 10, UomId = 1 }
            }
        }), CancellationToken.None);

        var deleteHandler = new DeleteGoodsReceiptCommandHandler(context);
        var delResult = await deleteHandler.Handle(new DeleteGoodsReceiptCommand(createResult.Data, 1), CancellationToken.None);

        Assert.True(delResult.IsSuccess);

        var grn = await context.GoodsReceipt.FirstAsync(g => g.Id == createResult.Data);
        Assert.True(grn.IsDelete);
        Assert.False(grn.IsActive); // MANDATORY RULE

        var items = await context.GoodsReceiptItem.Where(i => i.GoodsReceiptId == grn.Id).ToListAsync();
        Assert.All(items, i => { Assert.True(i.IsDelete); Assert.False(i.IsActive); });
    }

    [Fact]
    public async Task UpdateGoodsReceipt_WhenUnconsumed_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, supplierId, _) = await SeedPrerequisitesAsync(context);
        var draftStatus = new StatusMasterEntity { BranchId = 1, StatusGroup = "GOODS_RECEIPT", StatusCode = "DRAFT", StatusName = "Draft", IsActive = true, IsDelete = false };
        context.StatusMaster.Add(draftStatus);
        await context.SaveChangesAsync();

        var grn = new GoodsReceipt
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-POSTED-EDITABLE",
            SupplierId = supplierId,
            ReceiptDateTime = DateTime.UtcNow,
            StatusId = draftStatus.Id, // DRAFT
            IsActive = true,
            IsDelete = false
        };
        context.GoodsReceipt.Add(grn);
        await context.SaveChangesAsync();

        var updateHandler = new UpdateGoodsReceiptCommandHandler(context);
        var updateResult = await updateHandler.Handle(new UpdateGoodsReceiptCommand(new UpdateGoodsReceiptDto
        {
            Id = grn.Id,
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-POSTED-MODIFIED",
            SupplierId = supplierId,
            StatusId = draftStatus.Id
        }), CancellationToken.None);

        Assert.True(updateResult.IsSuccess);
    }

    [Fact]
    public async Task UpdateGoodsReceipt_WhenMaterialIssuedToProduction_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, supplierId, statusId) = await SeedPrerequisitesAsync(context);

        var grn = new GoodsReceipt
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-POSTED-LOCKED",
            SupplierId = supplierId,
            ReceiptDateTime = DateTime.UtcNow,
            StatusId = statusId,
            IsActive = true,
            IsDelete = false
        };
        context.GoodsReceipt.Add(grn);
        await context.SaveChangesAsync();

        var grnItem = new GoodsReceiptItem
        {
            GoodsReceiptId = grn.Id,
            LineNo = 1,
            ItemId = 1,
            ReceivedQuantity = 10,
            UomId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.GoodsReceiptItem.Add(grnItem);
        await context.SaveChangesAsync();

        var lot = new RawMaterialLot
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptItemId = grnItem.Id,
            LotNumber = "LOT-CONSUMED-01",
            ItemId = 1,
            ReceivedPieces = 10,
            CurrentPieces = 5, // 5 pieces consumed
            ReceivedWeightKg = 1000,
            CurrentWeightKg = 500,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.RawMaterialLot.Add(lot);
        await context.SaveChangesAsync();

        var updateHandler = new UpdateGoodsReceiptCommandHandler(context);
        var updateResult = await updateHandler.Handle(new UpdateGoodsReceiptCommand(new UpdateGoodsReceiptDto
        {
            Id = grn.Id,
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-POSTED-LOCKED",
            SupplierId = supplierId,
            StatusId = statusId
        }), CancellationToken.None);

        Assert.False(updateResult.IsSuccess);
        Assert.Contains("Cannot edit goods receipt because", updateResult.Message);
    }
}
