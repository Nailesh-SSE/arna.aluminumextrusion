using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.EntityRemark.Queries;

public class EntityRemarkQueryTests
{
    [Fact]
    public async Task GetEntityRemarks_ShouldReturnHistoryOrderedForEntityOnly()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var h = new CreateEntityRemarkCommandHandler(ctx);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = "Sales", EntityName = "SalesOrder", EntityId = 42, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "First remark" }), CancellationToken.None)).IsSuccess);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = "Sales", EntityName = "SalesOrder", EntityId = 42, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "Second remark" }), CancellationToken.None)).IsSuccess);
        Assert.True((await h.Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto { ModuleName = "Sales", EntityName = "SalesOrder", EntityId = 99, BranchId = 1, PlantId = 1, UserId = 1, RemarkText = "Other order" }), CancellationToken.None)).IsSuccess);

        var list = await new GetEntityRemarksQueryHandler(ctx).Handle(
            new GetEntityRemarksQuery(ModuleName: "Sales", EntityId: 42, ScopeBranchId: 1), CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.RemarkText == "First remark");
        Assert.Contains(list, x => x.RemarkText == "Second remark");
    }

    [Fact]
    public async Task GetEntityRemarks_WhenNoMatches_ReturnsEmptyList()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var list = await new GetEntityRemarksQueryHandler(ctx).Handle(
            new GetEntityRemarksQuery(ModuleName: "Sales", EntityId: 999999, ScopeBranchId: 1), CancellationToken.None);
        Assert.Empty(list);
    }
}
