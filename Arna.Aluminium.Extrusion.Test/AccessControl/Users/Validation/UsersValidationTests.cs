using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Users.Validation;

public class UsersValidationTests
{
    [Fact]
    public async Task CreateUserValidator_WhenValid_ShouldPassValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateUserCommandValidator(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            FirstName = "Rajesh",
            LastName = "Patel",
            UserName = "rpatel_press",
            EmailId = "rpatel@arnaextrusions.com",
            Password = "SecurePassword123!",
            BranchId = 1,
            IsGlobal = false,
            IsActive = true
        });

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task CreateUserValidator_WhenUserNameEmpty_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateUserCommandValidator(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            FirstName = "Rajesh",
            LastName = "Patel",
            UserName = "",
            EmailId = "rpatel@arnaextrusions.com",
            Password = "SecurePassword123!",
            BranchId = 1
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("UserName"));
    }

    [Fact]
    public async Task CreateUserValidator_WhenInvalidEmailFormat_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateUserCommandValidator(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            FirstName = "Rajesh",
            LastName = "Patel",
            UserName = "rpatel",
            EmailId = "not_an_email",
            Password = "SecurePassword123!",
            BranchId = 1
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("EmailId"));
    }

    [Fact]
    public async Task CreateUserValidator_WhenPasswordTooShort_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateUserCommandValidator(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            FirstName = "Rajesh",
            LastName = "Patel",
            UserName = "rpatel",
            EmailId = "rpatel@arna.com",
            Password = "123", // Short password (< 6 chars)
            BranchId = 1
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Password"));
    }

    [Fact]
    public async Task CreateUserValidator_WhenInvalidContactNo_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateUserCommandValidator(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            FirstName = "Rajesh",
            LastName = "Patel",
            UserName = "rpatel",
            EmailId = "rpatel@arna.com",
            Password = "SecurePassword123!",
            ContactNo = "12345", // Invalid contact number format
            BranchId = 1
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ContactNo"));
    }

    [Fact]
    public async Task CreateUserValidator_WhenValidContactNo_ShouldPass()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateUserCommandValidator(context);

        var command = new CreateUserCommand(new CreateUserDto
        {
            FirstName = "Rajesh",
            LastName = "Patel",
            UserName = "rpatel_valid_contact",
            EmailId = "rpatel@arna.com",
            Password = "SecurePassword123!",
            ContactNo = "+91 9876543210", // Valid contact number
            BranchId = 1
        });

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}
