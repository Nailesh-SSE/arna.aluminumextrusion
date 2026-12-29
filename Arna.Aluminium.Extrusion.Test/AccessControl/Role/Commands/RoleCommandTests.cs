using Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Role.Commands;

public class RoleCommandTests
{
    [Fact]
    public async Task CreateRole_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateRoleCommandHandler(context);

        var command = new CreateRoleCommand(new CreateRoleDto
        {
            BranchId = 1,
            RoleName = "ProductionSupervisor",
            RoleLevel = 4,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var role = await context.Role.FindAsync(result.Data);
        Assert.NotNull(role);
        Assert.Equal("ProductionSupervisor", role.RoleName);
        Assert.Equal(4, role.RoleLevel);
    }

    [Fact]
    public async Task CreateRole_WithoutBranch_ShouldBeRejectedForNonSuperAdmin()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateRoleCommandHandler(context);

        var command = new CreateRoleCommand(new CreateRoleDto
        {
            BranchId = null,
            RoleName = "GlobalAdminClone",
            RoleLevel = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Branch is required", result.Message);
    }
}
