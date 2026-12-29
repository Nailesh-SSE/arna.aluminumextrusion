using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.EntityRemark.Commands;

public class EntityRemarkCommandTests
{
    [Fact]
    public async Task CreateEntityRemark_WithValidData_ShouldSucceedAndPersist()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "Sales",
            EntityName = "SalesOrder",
            EntityId = 100,
            BranchId = 1,
            PlantId = 1,
            UserId = 1,
            RemarkText = "Customer requested urgent dispatch"
        }), CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.True(res.Data > 0);
        var saved = await ctx.EntityRemark.FindAsync(res.Data);
        Assert.NotNull(saved);
        Assert.Equal("Customer requested urgent dispatch", saved!.RemarkText);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenRemarkTextEmpty_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "Sales", EntityName = "SalesOrder", EntityId = 100, BranchId = 1, UserId = 1, RemarkText = "   "
        }), CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenEntityInfoInvalid_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "", EntityName = "SalesOrder", EntityId = 0, BranchId = 1, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenBranchMissingOrInvalid_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var resZero = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "Sales", EntityName = "SalesOrder", EntityId = 1, BranchId = 0, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(resZero.IsSuccess);

        var resMissing = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "Sales", EntityName = "SalesOrder", EntityId = 1, BranchId = 999999, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(resMissing.IsSuccess);
    }
}
