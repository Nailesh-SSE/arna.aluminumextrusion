using Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Plant.Validation;

public class PlantValidationTests
{
    [Fact]
    public async Task CreatePlantValidator_WhenValid_ShouldPassValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-SURAT",
            PlantName = "Surat Extrusion & Anodizing Complex",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "Surat",
            Pincode = "380001",
            IsActive = true
        });

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task CreatePlantValidator_WhenAddressMissing_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-SURAT",
            PlantName = "Surat Plant",
            Address1 = "",
            StateId = 1,
            City = "Surat",
            Pincode = "380001"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Address1") && e.ErrorMessage.Contains("required"));
    }

    [Fact]
    public async Task CreatePlantValidator_WhenStateMissing_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-SURAT",
            PlantName = "Surat Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = null,
            City = "Surat",
            Pincode = "380001"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StateId"));
    }

    [Fact]
    public async Task CreatePlantValidator_WhenCityMissing_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-SURAT",
            PlantName = "Surat Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "",
            Pincode = "380001"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("City") && e.ErrorMessage.Contains("required"));
    }

    [Fact]
    public async Task CreatePlantValidator_WhenPincodeMissing_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-SURAT",
            PlantName = "Surat Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "Surat",
            Pincode = ""
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Pincode") && e.ErrorMessage.Contains("required"));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234567")]
    [InlineData("ABCDEF")]
    public async Task CreatePlantValidator_WhenInvalidPincode_ShouldFail(string invalidPincode)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-SURAT",
            PlantName = "Surat Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "Surat",
            Pincode = invalidPincode
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Pincode") && e.ErrorMessage.Contains("6-digit"));
    }

    [Fact]
    public async Task CreatePlantValidator_WhenBranchIdIsZero_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 0,
            PlantCode = "PLT-09",
            PlantName = "Test Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "Surat",
            Pincode = "380001"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
    }

    [Fact]
    public async Task CreatePlantValidator_WhenPlantCodeEmpty_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "",
            PlantName = "Test Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "Surat",
            Pincode = "380001"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantCode"));
    }

    [Fact]
    public async Task CreatePlantValidator_WhenDuplicatePlantCodeInBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreatePlantCommandValidator(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-01", // Already exists
            PlantName = "Duplicate Plant",
            Address1 = "Plot 101, GIDC Surat",
            StateId = 1,
            City = "Surat",
            Pincode = "380001"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("already exists"));
    }
}
