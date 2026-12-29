using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingSpecification.Commands;

public class PackingSpecificationCommandTests
{
    private static PackingSpecificationRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingSpecificationRecordDto { PackingSpecificationName = "TEST-PackingSpecificationName", SpecialInstruction = "TEST-SpecialInstruction", EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), LabelRequired = true, BundleQuantityUomId = 1, LabelInstruction = "TEST-LabelInstruction", CustomerId = 1, EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow), ItemId = 1, StatusId = 1, IsActive = true, ProfileId = 1, PackingSpecificationCode = "TEST-PackingSpecificationCode", PackingTypeId = 1, PackingBasis = "TEST-PackingBasis", IsDefault = true, BundleQuantity = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreatePackingSpecification_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var handler = new CreatePackingSpecificationCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.PackingSpecification.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreatePackingSpecification_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var result = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.PackingSpecification.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreatePackingSpecification_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var result = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreatePackingSpecification_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var result = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingSpecification_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdatePackingSpecificationCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.PackingSpecification.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdatePackingSpecificationCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.PackingSpecification.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdatePackingSpecification_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdatePackingSpecificationCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingSpecification_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var res = await new UpdatePackingSpecificationCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeletePackingSpecification_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeletePackingSpecificationCommandHandler(ctx).Handle(
            new DeletePackingSpecificationCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.PackingSpecification.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeletePackingSpecification_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeletePackingSpecificationCommandHandler(ctx).Handle(
            new DeletePackingSpecificationCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.PackingSpecification.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeletePackingSpecification_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var res = await new DeletePackingSpecificationCommandHandler(ctx).Handle(
            new DeletePackingSpecificationCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
