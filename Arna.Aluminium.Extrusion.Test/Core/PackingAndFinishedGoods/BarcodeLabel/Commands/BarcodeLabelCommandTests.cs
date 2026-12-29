using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;

public class BarcodeLabelCommandTests
{
    private static BarcodeLabelRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new BarcodeLabelRecordDto { PrintedOn = DateTime.UtcNow, IsActive = true, BarcodeValue = "TEST-BarcodeValue", LabelType = "TEST-LabelType", EntityType = "TEST-EntityType", IsPrimary = true, EntityId = 1, PrintStatus = "TEST-PrintStatus", EntityReferenceNo = "TEST-EntityReferenceNo", BarcodeType = "TEST-BarcodeType" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateBarcodeLabel_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var handler = new CreateBarcodeLabelCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.BarcodeLabel.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateBarcodeLabel_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var result = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.BarcodeLabel.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateBarcodeLabel_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var result = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateBarcodeLabel_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var result = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateBarcodeLabel_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var created = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateBarcodeLabelCommandHandler(ctx).Handle(
            new UpdateBarcodeLabelCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.BarcodeLabel.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateBarcodeLabelCommandHandler(ctx).Handle(
            new UpdateBarcodeLabelCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.BarcodeLabel.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateBarcodeLabel_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var created = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateBarcodeLabelCommandHandler(ctx).Handle(
            new UpdateBarcodeLabelCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateBarcodeLabel_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var res = await new UpdateBarcodeLabelCommandHandler(ctx).Handle(
            new UpdateBarcodeLabelCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteBarcodeLabel_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var created = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteBarcodeLabelCommandHandler(ctx).Handle(
            new DeleteBarcodeLabelCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.BarcodeLabel.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteBarcodeLabel_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var created = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteBarcodeLabelCommandHandler(ctx).Handle(
            new DeleteBarcodeLabelCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.BarcodeLabel.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteBarcodeLabel_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BarcodeLabel");
        var res = await new DeleteBarcodeLabelCommandHandler(ctx).Handle(
            new DeleteBarcodeLabelCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
