using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingChemicalComposition.Queries;

public class MeltingChemicalCompositionQueryTests
{
    private static MeltingChemicalCompositionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingChemicalCompositionRecordDto { IsActive = true, TestedByUserId = 1, UomId = 1, ChemicalValue = 10m, ChemicalKey = "TEST-ChemicalKey", MeltingBatchId = 1, UpperLimit = 10m, TestedOn = DateTime.UtcNow, SampleNo = "TEST-SampleNo", IsWithinSpecification = true, LowerLimit = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllMeltingChemicalComposition_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var r1 = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllMeltingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllMeltingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllMeltingChemicalComposition_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var active = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllMeltingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdMeltingChemicalComposition_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetMeltingChemicalCompositionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdMeltingChemicalComposition_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetMeltingChemicalCompositionByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdMeltingChemicalComposition_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var res = await new GetMeltingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetMeltingChemicalCompositionByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllMeltingChemicalComposition_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingChemicalComposition");
        var created = await new CreateMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateMeltingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteMeltingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteMeltingChemicalCompositionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllMeltingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetMeltingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetMeltingChemicalCompositionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
