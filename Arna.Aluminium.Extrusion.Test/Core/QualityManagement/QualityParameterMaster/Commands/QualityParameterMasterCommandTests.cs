using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityParameterMaster.Commands;

public class QualityParameterMasterCommandTests
{
    private static QualityParameterMasterRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityParameterMasterRecordDto { ParameterCode = "TEST-ParameterCode", Description = "TEST-Description", DefaultUomId = 1, IsActive = true, ParameterName = "TEST-ParameterName", ParameterType = "TEST-ParameterType" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateQualityParameterMaster_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var handler = new CreateQualityParameterMasterCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.QualityParameterMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateQualityParameterMaster_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var result = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.QualityParameterMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateQualityParameterMaster_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var result = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateQualityParameterMaster_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var result = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityParameterMaster_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateQualityParameterMasterCommandHandler(ctx).Handle(
            new UpdateQualityParameterMasterCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.QualityParameterMaster.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateQualityParameterMasterCommandHandler(ctx).Handle(
            new UpdateQualityParameterMasterCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.QualityParameterMaster.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateQualityParameterMaster_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateQualityParameterMasterCommandHandler(ctx).Handle(
            new UpdateQualityParameterMasterCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityParameterMaster_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var res = await new UpdateQualityParameterMasterCommandHandler(ctx).Handle(
            new UpdateQualityParameterMasterCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteQualityParameterMaster_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteQualityParameterMasterCommandHandler(ctx).Handle(
            new DeleteQualityParameterMasterCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.QualityParameterMaster.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteQualityParameterMaster_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteQualityParameterMasterCommandHandler(ctx).Handle(
            new DeleteQualityParameterMasterCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.QualityParameterMaster.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteQualityParameterMaster_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var res = await new DeleteQualityParameterMasterCommandHandler(ctx).Handle(
            new DeleteQualityParameterMasterCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
