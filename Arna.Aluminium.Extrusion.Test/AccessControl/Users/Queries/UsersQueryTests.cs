using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Users.Queries;

public class UsersQueryTests
{
    [Fact]
    public async Task GetAllUsersQuery_ShouldReturnActiveUsersWithRoles()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllUsersQueryHandler(context);

        var result = await handler.Handle(new GetAllUsersQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, u => u.UserName == "admin");
    }

    [Fact]
    public async Task GetUserByIdQuery_WhenFound_ShouldReturnCorrectUserDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetUserByIdQueryHandler(context);

        var result = await handler.Handle(new GetUserByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("admin", result.UserName);
        Assert.True(result.IsGlobal);
    }
}
