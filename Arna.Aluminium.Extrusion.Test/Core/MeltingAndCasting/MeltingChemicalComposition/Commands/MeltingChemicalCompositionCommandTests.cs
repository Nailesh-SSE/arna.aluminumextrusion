using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;

public class MeltingChemicalCompositionCommandTests
{
    private static MeltingChemicalCompositionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingChemicalCompositionRecordDto { IsActive = true, TestedByUserId = 1, UomId = 1, ChemicalValue = 10m, ChemicalKey = "TEST-ChemicalKey", MeltingBatchId = 1, UpperLimit = 10m, TestedOn = DateTime.UtcNow, SampleNo = "TEST-SampleNo", IsWithinSpecification = true, LowerLimit = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateMeltingChemicalComposition_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var handler = new CreateMeltingChemicalCompositionCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.MeltingChemicalComposition.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateMeltingChemicalComposition_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var result = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.MeltingChemicalComposition.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateMeltingChemicalComposition_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var result = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateMeltingChemicalComposition_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var result = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateMeltingChemicalComposition_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateMeltingChemicalCompositionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.MeltingChemicalComposition.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateMeltingChemicalCompositionCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.MeltingChemicalComposition.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateMeltingChemicalComposition_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateMeltingChemicalCompositionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateMeltingChemicalComposition_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var res = await new UpdateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateMeltingChemicalCompositionCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteMeltingChemicalComposition_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteMeltingChemicalCompositionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.MeltingChemicalComposition.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteMeltingChemicalComposition_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteMeltingChemicalCompositionCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.MeltingChemicalComposition.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteMeltingChemicalComposition_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var res = await new DeleteMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteMeltingChemicalCompositionCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
