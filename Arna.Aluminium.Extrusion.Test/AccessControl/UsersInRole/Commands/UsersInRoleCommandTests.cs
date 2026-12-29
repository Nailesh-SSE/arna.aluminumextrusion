using Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.UsersInRole.Commands;

public class UsersInRoleCommandTests
{
    [Fact]
    public async Task CreateUsersInRole_WithPlantScope_ShouldSucceedWithSelectedPlantIds()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateUsersInRoleCommandHandler(context);

        var command = new CreateUsersInRoleCommand(new CreateUsersInRoleDto
        {
            UserId = 1,
            RoleId = 2,
            BranchId = 1,
            AccessScope = Arna.Aluminium.Extrusion.Share.Enums.AccessScope.Plant,
            SelectedPlantIds = new List<int> { 1, 2 },
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var uir = await context.UsersInRole.FindAsync(result.Data);
        Assert.NotNull(uir);
        Assert.Equal(Domain.Enums.AccessScope.Plant, uir.AccessScope);
        Assert.Contains("1", uir.PlantIds);
    }

    [Fact]
    public async Task CreateUsersInRole_WithPlantScopeAndNoPlants_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateUsersInRoleCommandHandler(context);

        var command = new CreateUsersInRoleCommand(new CreateUsersInRoleDto
        {
            UserId = 1,
            RoleId = 2,
            BranchId = 1,
            AccessScope = Arna.Aluminium.Extrusion.Share.Enums.AccessScope.Plant,
            SelectedPlantIds = new List<int>() // empty!
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("at least one plant", result.Message);
    }

    [Fact]
    public async Task UpdateUsersInRole_WhenModified_ShouldUpdateScopeAndPlantIds()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new UpdateUsersInRoleCommandHandler(context);

        var command = new UpdateUsersInRoleCommand(new UpdateUsersInRoleDto
        {
            Id = 1, // Seeded user in role
            UserId = 1,
            RoleId = 2,
            BranchId = 1,
            AccessScope = Arna.Aluminium.Extrusion.Share.Enums.AccessScope.Plant,
            SelectedPlantIds = new List<int> { 1 },
            IsActive = true,
            UpdatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.UsersInRole.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal(Domain.Enums.AccessScope.Plant, updated.AccessScope);
        Assert.Contains("1", updated.PlantIds);
    }

    [Fact]
    public async Task DeleteUsersInRole_ShouldSoftDelete_WithoutDeletingRow()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new DeleteUsersInRoleCommandHandler(context);

        var result = await handler.Handle(new DeleteUsersInRoleCommand(1, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.UsersInRole.FindAsync(1);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }
}
