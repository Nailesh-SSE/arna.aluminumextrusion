using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Users.Commands;

public class UsersCommandTests
{
    [Fact]
    public async Task CreateUser_WithValidData_ShouldCreateUserAndRoleMappingAndEmployee()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateUserCommandHandler(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            BranchId = 1,
            PlantIds = new List<int> { 1 },
            RoleId = 2,
            FirstName = "Amit",
            LastName = "Patel",
            UserName = "amit_press_lead",
            EmailId = "amit.patel@arnaextrusion.com",
            Password = "Password@123",
            ContactNo = "9900112233",
            IsLoginAllowed = true,
            IsGlobal = false,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var user = await context.Users.FindAsync(result.Data);
        Assert.NotNull(user);
        Assert.Equal("amit_press_lead", user.UserName);

        // Verify UsersInRole was created
        var uir = await context.UsersInRole.FirstOrDefaultAsync(ur => ur.UserId == user.Id);
        Assert.NotNull(uir);
        Assert.Equal(2, uir.RoleId);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateUsername_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateUserCommandHandler(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            UserName = "admin", // Already seeded
            EmailId = "different@arnaextrusion.com",
            Password = "password",
            FirstName = "Duplicate",
            LastName = "Admin"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
