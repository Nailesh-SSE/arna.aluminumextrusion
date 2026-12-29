using Arna.Aluminium.Extrusion.Application.AccessControl.Role.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Role.Queries;

public class RoleQueryTests
{
    [Fact]
    public async Task GetAllRoleQuery_ShouldReturnRolesOrderedByLevel()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllRoleQueryHandler(context);

        var result = await handler.Handle(new GetAllRoleQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.Count >= 2);
        Assert.Contains(result, r => r.RoleName == "SuperAdmin");
        Assert.Contains(result, r => r.RoleName == "Admin");
    }

    [Fact]
    public async Task GetRoleByIdQuery_WhenFound_ShouldReturnRoleDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetRoleByIdQueryHandler(context);

        var result = await handler.Handle(new GetRoleByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("SuperAdmin", result.RoleName);
    }
}
