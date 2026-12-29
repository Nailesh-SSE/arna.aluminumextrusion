using Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.UsersInRole.Queries;

public class UsersInRoleQueryTests
{
    [Fact]
    public async Task GetAllUsersInRoleQuery_ShouldReturnMappedRoles()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllUsersInRoleQueryHandler(context);

        var result = await handler.Handle(new GetAllUsersInRoleQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, u => u.UserId == 1 && u.RoleId == 1);
    }

    [Fact]
    public async Task GetUsersInRoleByIdQuery_WhenFound_ShouldReturnDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetUsersInRoleByIdQueryHandler(context);

        var result = await handler.Handle(new GetUsersInRoleByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.UserId);
        Assert.Equal(1, result.RoleId);
    }

    [Fact]
    public async Task GetUsersInRoleByIdQuery_WhenNotFound_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetUsersInRoleByIdQueryHandler(context);

        var result = await handler.Handle(new GetUsersInRoleByIdQuery(999), CancellationToken.None);

        Assert.Null(result);
    }
}
