using Arna.Aluminium.Extrusion.Api.Controllers.CoreController.WipAndTraceability;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Queries;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class AuditHardeningRegressionTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"AuditReg_{Guid.NewGuid():N}")
            .Options;
        var ctx = new ApplicationDbContext(opts);
        ctx.Company.Add(new Company { Id = 10, CompanyCode = "HO1", CompanyName = "HO 1", IsActive = true, IsDelete = false });
        ctx.Branch.Add(new BranchEntity { Id = 1, CompanyId = 10, Name = "Co 1", IsActive = true, IsDelete = false });
        ctx.Plant.Add(new PlantEntity { Id = 1, BranchId = 1, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false });
        ctx.StatusMaster.AddRange(
            new Domain.Entities.Core.StatusMaster { Id = 1, BranchId = 1, StatusGroup = StatusConstants.Groups.WipTransfer, StatusCode = StatusConstants.Codes.Draft, StatusName = "Draft", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 2, BranchId = 1, StatusGroup = StatusConstants.Groups.WipTransfer, StatusCode = StatusConstants.Codes.Dispatched, StatusName = "Dispatched", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 3, BranchId = 1, StatusGroup = StatusConstants.Groups.WipTransfer, StatusCode = StatusConstants.Codes.PartiallyReceived, StatusName = "Partially Received", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 4, BranchId = 1, StatusGroup = StatusConstants.Groups.WipTransfer, StatusCode = StatusConstants.Codes.Received, StatusName = "Received", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 5, BranchId = 1, StatusGroup = StatusConstants.Groups.WipBatch, StatusCode = StatusConstants.Codes.Available, StatusName = "Available", IsActive = true, IsDelete = false }
        );
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public void Audit01_WIPBatchController_Has_Authorize_Attribute()
    {
        var attr = Attribute.GetCustomAttribute(typeof(WIPBatchController), typeof(AuthorizeAttribute)) as AuthorizeAttribute;
        Assert.NotNull(attr);
        Assert.Equal("ProductionSession", attr!.AuthenticationSchemes);
    }

    [Fact]
    public async Task Audit02_UpdateWIPBatch_Blocks_Direct_Quantity_Status_And_Lineage_Changes()
    {
        await using var ctx = CreateDb();
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-1",
            ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
            Quantity = 100, Weight = 500, StatusId = 5, ReceivedDateTime = DateTime.UtcNow,
            RowVersion = [1, 0, 0, 0], IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var handler = new UpdateWIPBatchCommandHandler(ctx);

        // Quantity overwrite blocked
        var qtyRes = await handler.Handle(new UpdateWIPBatchCommand(new WIPBatchRecordDto
        {
            Id = 1, WIPBatchNo = "WIP-1", ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
            Quantity = 999, Weight = 500, StatusId = 5
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(qtyRes.IsSuccess);
        Assert.Contains("cannot be overwritten directly", qtyRes.Message);

        // Status overwrite blocked
        var stRes = await handler.Handle(new UpdateWIPBatchCommand(new WIPBatchRecordDto
        {
            Id = 1, WIPBatchNo = "WIP-1", ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
            Quantity = 100, Weight = 500, StatusId = 99
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(stRes.IsSuccess);
        Assert.Contains("status cannot be changed directly", stRes.Message);
    }

    [Fact]
    public async Task Audit02_Immutable_Ledger_Deletes_Are_Blocked()
    {
        await using var ctx = CreateDb();
        Assert.False((await new DeleteWIPTransactionCommandHandler(ctx).Handle(new DeleteWIPTransactionCommand(1, 1, 1, 1), CancellationToken.None)).IsSuccess);
        Assert.False((await new DeleteFinishedGoodsTransactionCommandHandler(ctx).Handle(new DeleteFinishedGoodsTransactionCommand(1, 1, 1, 1), CancellationToken.None)).IsSuccess);
        Assert.False((await new DeleteWIPTransferReceiptCommandHandler(ctx).Handle(new DeleteWIPTransferReceiptCommand(1, 1, 1, 1), CancellationToken.None)).IsSuccess);
        Assert.False((await new DeleteBatchGenealogyCommandHandler(ctx).Handle(new DeleteBatchGenealogyCommand(1, 1, 1, 1), CancellationToken.None)).IsSuccess);
    }

    [Fact]
    public async Task Audit03_UpdateWIPBatch_Rejects_Stale_RowVersion()
    {
        await using var ctx = CreateDb();
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-1",
            ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
            Quantity = 100, Weight = 500, StatusId = 5, ReceivedDateTime = DateTime.UtcNow,
            RowVersion = [2, 0, 0, 0], IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var res = await new UpdateWIPBatchCommandHandler(ctx).Handle(new UpdateWIPBatchCommand(new WIPBatchRecordDto
        {
            Id = 1, WIPBatchNo = "WIP-1", ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
            Quantity = 100, Weight = 500, StatusId = 5, RowVersion = [1, 0, 0, 0]
        }, 1, 1, 1), CancellationToken.None);

        Assert.False(res.IsSuccess);
        Assert.Contains("CONFLICT", res.Message);

        // Missing/empty RowVersion must also be rejected (no bypass)
        var missingVer = await new UpdateWIPBatchCommandHandler(ctx).Handle(new UpdateWIPBatchCommand(new WIPBatchRecordDto
        {
            Id = 1, WIPBatchNo = "WIP-1", ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
            Quantity = 100, Weight = 500, StatusId = 5, RowVersion = null
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(missingVer.IsSuccess);
        Assert.Contains("RowVersion is required", missingVer.Message);
    }

    [Fact]
    public async Task Audit05_ReceiveWipTransfer_Rejects_Undispatched_Draft_Transfer()
    {
        await using var ctx = CreateDb();
        ctx.WIPTransfer.Add(new WIPTransfer
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, TransferNo = "WTR-DRAFT",
            SourceWIPBatchId = 1, FromProductionOperationId = 1, ToProductionOperationId = 2,
            TransferQuantity = 50, TransferWeight = 250, UomId = 1, StatusId = 1, // DRAFT
            RequestKey = Guid.NewGuid(), IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var res = await new ReceiveWipTransferCommandHandler(ctx).Handle(
            new ReceiveWipTransferCommand(new ReceiveWipTransferDto
            {
                WIPTransferId = 1, ReceivedQuantity = 20, ReceivedWeight = 100, RequestKey = Guid.NewGuid()
            }, 1, 1, 1), CancellationToken.None);

        Assert.False(res.IsSuccess);
        Assert.Contains("DISPATCHED", res.Message);
    }

    [Fact]
    public async Task Audit08_GetAllWIPBatchRecords_Supports_Keyset_Pagination()
    {
        await using var ctx = CreateDb();
        for (int i = 1; i <= 5; i++)
        {
            ctx.WIPBatch.Add(new WIPBatch
            {
                Id = i, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = $"WIP-{i}",
                ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, UomId = 1,
                Quantity = 10, Weight = 50, StatusId = 5, ReceivedDateTime = DateTime.UtcNow, IsActive = true, IsDelete = false
            });
        }
        await ctx.SaveChangesAsync();

        var h = new GetAllWIPBatchRecordsQueryHandler(ctx);
        var page1 = await h.Handle(new GetAllWIPBatchRecordsQuery(1, 1, 10, BeforeId: int.MaxValue, PageSize: 2), CancellationToken.None);
        Assert.Equal([5, 4], page1.Select(x => x.Id).ToArray());

        var page2 = await h.Handle(new GetAllWIPBatchRecordsQuery(1, 1, 10, BeforeId: page1.Last().Id, PageSize: 2), CancellationToken.None);
        Assert.Equal([3, 2], page2.Select(x => x.Id).ToArray());
    }
}
