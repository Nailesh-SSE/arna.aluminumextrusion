using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;

public class ProductionBatchRawMaterialCommandTests
{
    private static ProductionBatchRawMaterialRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new ProductionBatchRawMaterialRecordDto { RawMaterialLotId = 1, BilletHeatingChargeItemId = 1, MaterialIssueItemId = 1, UomId = 1, ConsumptionDateTime = DateTime.UtcNow, ProductionBatchId = 1, Quantity = 10m, ExtrusionRunItemId = 1, IsActive = true, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateProductionBatchRawMaterial_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var handler = new CreateProductionBatchRawMaterialCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.ProductionBatchRawMaterial.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateProductionBatchRawMaterial_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var result = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.ProductionBatchRawMaterial.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateProductionBatchRawMaterial_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var result = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateProductionBatchRawMaterial_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var result = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateProductionBatchRawMaterial_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new UpdateProductionBatchRawMaterialCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.ProductionBatchRawMaterial.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new UpdateProductionBatchRawMaterialCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.ProductionBatchRawMaterial.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateProductionBatchRawMaterial_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new UpdateProductionBatchRawMaterialCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateProductionBatchRawMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var res = await new UpdateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new UpdateProductionBatchRawMaterialCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteProductionBatchRawMaterial_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new DeleteProductionBatchRawMaterialCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.ProductionBatchRawMaterial.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteProductionBatchRawMaterial_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new DeleteProductionBatchRawMaterialCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.ProductionBatchRawMaterial.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteProductionBatchRawMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var res = await new DeleteProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new DeleteProductionBatchRawMaterialCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
