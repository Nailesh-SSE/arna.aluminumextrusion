using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingChemicalComposition.Commands;

public class CastingChemicalCompositionCommandTests
{
    private static CastingChemicalCompositionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new CastingChemicalCompositionRecordDto { IsActive = true, UomId = 1, ChemicalValue = 10m, ChemicalKey = "TEST-ChemicalKey", TestedByUserId = 1, UpperLimit = 10m, CastingBatchId = 1, TestedOn = DateTime.UtcNow, SampleNo = "TEST-SampleNo", IsWithinSpecification = true, LowerLimit = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateCastingChemicalComposition_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var handler = new CreateCastingChemicalCompositionCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.CastingChemicalComposition.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateCastingChemicalComposition_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var result = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.CastingChemicalComposition.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateCastingChemicalComposition_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var result = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateCastingChemicalComposition_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var result = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateCastingChemicalComposition_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateCastingChemicalCompositionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.CastingChemicalComposition.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateCastingChemicalCompositionCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.CastingChemicalComposition.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateCastingChemicalComposition_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateCastingChemicalCompositionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateCastingChemicalComposition_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var res = await new UpdateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new UpdateCastingChemicalCompositionCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteCastingChemicalComposition_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteCastingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteCastingChemicalCompositionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.CastingChemicalComposition.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteCastingChemicalComposition_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteCastingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteCastingChemicalCompositionCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.CastingChemicalComposition.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteCastingChemicalComposition_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var res = await new DeleteCastingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteCastingChemicalCompositionCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
