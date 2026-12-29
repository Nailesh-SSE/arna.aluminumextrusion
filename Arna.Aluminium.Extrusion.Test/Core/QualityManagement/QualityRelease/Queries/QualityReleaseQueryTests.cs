using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityRelease.Queries;

public class QualityReleaseQueryTests
{
    private static QualityReleaseRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityReleaseRecordDto { ReleasedQuantity = 10m, ReleasedWeight = 10m, QualityCheckId = 1, UomId = 1, ProductionBatchId = 1, WIPBatchId = 1, StatusId = 1, ReleaseDate = DateTime.UtcNow, ReleaseNo = "TEST-ReleaseNo", ReleasedByUserId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityRelease_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityRelease");
        var r1 = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityReleaseRecordsQueryHandler(ctx).Handle(
            new GetAllQualityReleaseRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityReleaseRecordsQueryHandler(ctx).Handle(
            new GetAllQualityReleaseRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityRelease_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityRelease");
        var active = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityReleaseRecordsQueryHandler(ctx).Handle(
            new GetAllQualityReleaseRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityRelease_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityRelease");
        var created = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityReleaseByIdQueryHandler(ctx).Handle(
            new GetQualityReleaseByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityRelease_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityRelease");
        var created = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityReleaseByIdQueryHandler(ctx).Handle(
            new GetQualityReleaseByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityRelease_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityRelease");
        var res = await new GetQualityReleaseByIdQueryHandler(ctx).Handle(
            new GetQualityReleaseByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityRelease_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityRelease");
        var created = await new CreateQualityReleaseCommandHandler(ctx).Handle(
            new CreateQualityReleaseCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityReleaseCommandHandler(ctx).Handle(
            new DeleteQualityReleaseCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityReleaseRecordsQueryHandler(ctx).Handle(
            new GetAllQualityReleaseRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityReleaseByIdQueryHandler(ctx).Handle(
            new GetQualityReleaseByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
