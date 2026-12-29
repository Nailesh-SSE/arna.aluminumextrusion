using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingVerification.Queries;

public class PackingVerificationQueryTests
{
    private static PackingVerificationRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingVerificationRecordDto { VerifiedOn = DateTime.UtcNow, VerifiedByUserId = 1, VerifiedQuantity = 10m, BundleId = 1, VerifiedWeight = 10m, IsActive = true, ResultStatus = "TEST-ResultStatus" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllPackingVerification_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingVerification");
        var r1 = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllPackingVerificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingVerificationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllPackingVerificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingVerificationRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllPackingVerification_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("PackingVerification");
        var active = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllPackingVerificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingVerificationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdPackingVerification_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("PackingVerification");
        var created = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingVerificationByIdQueryHandler(ctx).Handle(
            new GetPackingVerificationByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdPackingVerification_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingVerification");
        var created = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingVerificationByIdQueryHandler(ctx).Handle(
            new GetPackingVerificationByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdPackingVerification_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingVerification");
        var res = await new GetPackingVerificationByIdQueryHandler(ctx).Handle(
            new GetPackingVerificationByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllPackingVerification_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingVerification");
        var created = await new CreatePackingVerificationCommandHandler(ctx).Handle(
            new CreatePackingVerificationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeletePackingVerificationCommandHandler(ctx).Handle(
            new DeletePackingVerificationCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllPackingVerificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingVerificationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetPackingVerificationByIdQueryHandler(ctx).Handle(
            new GetPackingVerificationByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
