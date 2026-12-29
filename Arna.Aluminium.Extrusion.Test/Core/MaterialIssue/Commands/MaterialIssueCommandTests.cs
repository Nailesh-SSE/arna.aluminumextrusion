using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using StockBalanceEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StockBalance;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialIssueTests.Commands;

public class MaterialIssueCommandTests
{
    private async Task<(int StockId, int LotId, int StatusId, int IssuedStatusId)> SeedInventoryAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var draftStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "MATERIAL_ISSUE",
            StatusCode = "DRAFT",
            StatusName = "Draft Issue",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(draftStatus);

        var issuedStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "MATERIAL_ISSUE",
            StatusCode = "ISSUED",
            StatusName = "Issued",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(issuedStatus);

        var lot = new RawMaterialLot
        {
            BranchId = 1,
            PlantId = 1,
            LotNumber = "LOT-ISSUE-1",
            HeatNumber = "HEAT-ISSUE-1",
            ItemId = 1,
            AlloyId = 1,
            ReceivedPieces = 50,
            CurrentPieces = 50,
            ReceivedWeightKg = 2000,
            CurrentWeightKg = 2000,
            StatusId = draftStatus.Id,
            IsActive = true,
            IsDelete = false
        };
        context.RawMaterialLot.Add(lot);
        await context.SaveChangesAsync();

        var stock = new StockBalanceEntity
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseId = 1,
            ItemId = 1,
            RawMaterialLotId = lot.Id,
            Quantity = 50,
            WeightKg = 2000,
            ReservedQuantity = 0,
            UomId = 1,
            LastMovementDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false
        };
        context.StockBalance.Add(stock);
        await context.SaveChangesAsync();

        return (stock.Id, lot.Id, draftStatus.Id, issuedStatus.Id);
    }

    [Fact]
    public async Task CreateMaterialIssue_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, lotId, statusId, _) = await SeedInventoryAsync(context);

        var handler = new CreateMaterialIssueCommandHandler(context);
        var dto = new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-TEST-01",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    RawMaterialLotId = lotId,
                    WarehouseId = 1,
                    IssuedQuantity = 10,
                    IssuedWeightKg = 400,
                    UomId = 1
                }
            }
        };

        var result = await handler.Handle(new CreateMaterialIssueCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var issue = await context.MaterialIssue.FirstAsync(m => m.Id == result.Data);
        Assert.Equal("MI-TEST-01", issue.IssueNo);
        var issueItems = await context.MaterialIssueItem.Where(mi => mi.MaterialIssueId == issue.Id).ToListAsync();
        Assert.Single(issueItems);
    }

    [Theory]
    [InlineData(51, 600, false)]
    [InlineData(15, 2001, false)]
    [InlineData(15, 600, true)]
    [InlineData(10, 400, false)]
    public async Task SplitPosting_ValidatesBeforePersisting(int pieces, int weight, bool duplicate)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, lotId, statusId, _) = await SeedInventoryAsync(context);
        var created = await new CreateMaterialIssueCommandHandler(context).Handle(
            new CreateMaterialIssueCommand(new CreateMaterialIssueDto
            {
                BranchId = 1, PlantId = 1, IssueNo = "MI-SPLIT", IssuedByUserId = 1,
                IssueDateTime = DateTime.UtcNow, StatusId = statusId,
                Items = new List<CreateMaterialIssueItemDto>
                {
                    new() { LineNo = 1, ItemId = 1, RawMaterialLotId = lotId, WarehouseId = 1,
                        IssuedQuantity = 15, IssuedWeightKg = 600, UomId = 1 }
                }
            }), CancellationToken.None);
        Assert.True(created.IsSuccess);
        var line = await context.MaterialIssueItem.SingleAsync(i => i.MaterialIssueId == created.Data);
        var stock = await context.StockBalance.SingleAsync(x => x.RawMaterialLotId == lotId);
        stock.ReservedQuantity = 20;
        await context.SaveChangesAsync();
        var change = new MaterialIssueLineAdjustment(line.Id, pieces, weight, null, null);
        var service = new MaterialWorkflowService(context, null!, new TestClock());
        var result = await service.PostMaterialIssueWithSplitAsync(created.Data,
            duplicate ? new[] { change, change } : new[] { change }, 1);
        bool valid = pieces == 10;
        Assert.Equal(valid, result.IsSuccess);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var saved = await context.MaterialIssueItem.SingleAsync(i => i.Id == line.Id);
        Assert.Equal(valid ? 10m : 15m, saved.IssuedQuantity);
        Assert.Equal(valid ? 400m : 600m, saved.IssuedWeightKg);
        var balance = await context.StockBalance.SingleAsync(x => x.Id == stock.Id);
        Assert.Equal(valid ? 40m : 50m, balance.Quantity);
        Assert.Equal(20m, balance.ReservedQuantity);
    }

    private sealed class TestClock : Application.Common.Interfaces.IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    [Fact]
    public async Task PostMaterialIssue_ShouldDeductStockAndLotBalances()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (stockId, lotId, statusId, _) = await SeedInventoryAsync(context);

        var createHandler = new CreateMaterialIssueCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-POST-DEDUCT",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    RawMaterialLotId = lotId,
                    WarehouseId = 1,
                    IssuedQuantity = 15,
                    IssuedWeightKg = 600,
                    UomId = 1
                }
            }
        }), CancellationToken.None);

        var postHandler = new PostMaterialIssueCommandHandler(context);
        var postResult = await postHandler.Handle(new PostMaterialIssueCommand(createResult.Data, 1), CancellationToken.None);

        Assert.True(postResult.IsSuccess);

        var updatedStock = await context.StockBalance.FirstAsync(s => s.Id == stockId);
        Assert.Equal(35m, updatedStock.Quantity); // 50 - 15 = 35
        Assert.Equal(1400m, updatedStock.WeightKg); // 2000 - 600 = 1400

        var updatedLot = await context.RawMaterialLot.FirstAsync(l => l.Id == lotId);
        Assert.Equal(35m, updatedLot.CurrentPieces);
        Assert.Equal(1400m, updatedLot.CurrentWeightKg);
    }

    [Fact]
    public async Task PostMaterialIssue_WhenInsufficientStock_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, lotId, statusId, _) = await SeedInventoryAsync(context);

        var createHandler = new CreateMaterialIssueCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-FAIL-OVERDRAW",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    RawMaterialLotId = lotId,
                    WarehouseId = 1,
                    IssuedQuantity = 999, // Exceeds 50
                    UomId = 1
                }
            }
        }), CancellationToken.None);

        var postHandler = new PostMaterialIssueCommandHandler(context);
        var postResult = await postHandler.Handle(new PostMaterialIssueCommand(createResult.Data, 1), CancellationToken.None);

        Assert.False(postResult.IsSuccess);
        Assert.Contains("Insufficient stock", postResult.Message);
    }

    [Fact]
    public async Task DeleteMaterialIssue_WhenAlreadyIssued_ShouldBeBlocked()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, issuedStatusId) = await SeedInventoryAsync(context);

        var issue = new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-LOCKED-COMPLETED",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = issuedStatusId,
            IsActive = true,
            IsDelete = false
        };
        context.MaterialIssue.Add(issue);
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteMaterialIssueCommandHandler(context);
        var delResult = await deleteHandler.Handle(new DeleteMaterialIssueCommand(issue.Id, 1), CancellationToken.None);

        Assert.False(delResult.IsSuccess);
        Assert.Contains("Cannot delete a material issue in '", delResult.Message);
    }

    [Fact]
    public async Task PostMaterialIssue_WhenMultipleLinesExceedAggregatedStock_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, lotId, statusId, _) = await SeedInventoryAsync(context); // Stock is 50

        var createHandler = new CreateMaterialIssueCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-MULTI-OVERDRAW",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new() { LineNo = 1, ItemId = 1, RawMaterialLotId = lotId, WarehouseId = 1, IssuedQuantity = 30, UomId = 1 },
                new() { LineNo = 2, ItemId = 1, RawMaterialLotId = lotId, WarehouseId = 1, IssuedQuantity = 30, UomId = 1 } // Total 60 > 50
            }
        }), CancellationToken.None);

        var postHandler = new PostMaterialIssueCommandHandler(context);
        var postResult = await postHandler.Handle(new PostMaterialIssueCommand(createResult.Data, 1), CancellationToken.None);

        Assert.False(postResult.IsSuccess);
        Assert.Contains("Insufficient", postResult.Message);
    }

    [Fact]
    public async Task UpdateMaterialIssue_WhenAlreadyIssued_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (_, _, _, issuedStatusId) = await SeedInventoryAsync(context);

        var issue = new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-LOCKED-UPDATE",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = issuedStatusId,
            IsActive = true,
            IsDelete = false
        };
        context.MaterialIssue.Add(issue);
        await context.SaveChangesAsync();

        var updateHandler = new UpdateMaterialIssueCommandHandler(context);
        var updateResult = await updateHandler.Handle(new UpdateMaterialIssueCommand(new UpdateMaterialIssueDto
        {
            Id = issue.Id,
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-LOCKED-UPDATE-NEW",
            StatusId = issuedStatusId
        }), CancellationToken.None);

        Assert.False(updateResult.IsSuccess);
        Assert.Contains("Cannot edit a material issue that is in '", updateResult.Message);
    }
}
