using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Branch.Validation;

public class BranchValidationTests
{
    [Fact]
    public async Task CreateBranchValidator_WhenValid_ShouldPassValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Apex Aluminium Profiles Corp",
                GSTNo = "24AAPCA9999Z1Z8",
                Email = "info@apexextrusion.com",
                PhoneNo = "9825012345",
                Address1 = "Plot 101, Phase 2, GIDC Vatva",
                City = "Ahmedabad",
                StateId = 1,
                Pincode = "382445",
                IsActive = true
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task CreateBranchValidator_WhenGSTNoMissing_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Valid Name",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = ""
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("GSTNo") && e.ErrorMessage.Contains("required"));
    }

    [Theory]
    [InlineData("INVALIDGST")]
    [InlineData("123456789012345")]
    [InlineData("24ABCDE1234F1A5")] // 14th character must be Z
    [InlineData("24ABCDE123451Z5")] // PAN 10th char must be alphabet
    public async Task CreateBranchValidator_WhenInvalidGSTNoFormat_ShouldFailValidation(string invalidGst)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Valid Name",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = invalidGst
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("GSTNo") && e.ErrorMessage.Contains("Invalid GST Number format"));
    }

    [Fact]
    public async Task CreateBranchValidator_WhenStateMissing_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Valid Name",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = null,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StateId"));
    }

    [Fact]
    public async Task CreateBranchValidator_WhenCityMissing_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Valid Name",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "",
                Pincode = "382445",
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("City"));
    }

    [Fact]
    public async Task CreateBranchValidator_WhenPincodeMissing_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Valid Name",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = "",
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Pincode"));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234567")]
    [InlineData("ABCDEF")]
    public async Task CreateBranchValidator_WhenInvalidPincode_ShouldFailValidation(string invalidPincode)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Valid Name",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = invalidPincode,
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Pincode"));
    }

    [Fact]
    public async Task CreateBranchValidator_WhenNameMissing_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Name"));
    }

    [Fact]
    public async Task CreateBranchValidator_WhenDuplicateName_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Arna Aluminium Extrusions Pvt Ltd", // Already seeded in TestDbContext
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("already exists"));
    }

    [Fact]
    public async Task CreateBranchValidator_WhenInvalidEmail_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateBranchCommandValidator(context);

        var command = new CreateBranchCommand
        {
            Dto = new CreateBranchDto
            {
                Name = "Unique Name",
                Email = "not-an-email",
                PhoneNo = "9825012345",
                Address1 = "GIDC Vatva",
                StateId = 1,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = "24ABCDE1234F1Z5"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Email"));
    }
}
