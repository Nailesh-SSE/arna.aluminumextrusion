using Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProfileMaster.Validation;

public class ProfileMasterValidationTests
{
    private readonly CreateProfileMasterCommandValidator _createValidator = new();
    private readonly UpdateProfileMasterCommandValidator _updateValidator = new();

    [Fact]
    public void CreateProfileMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-6063-GLAZ",
            ProfileName = "Glazing Section 50mm",
            AlloyId = 1,
            DrawingNumber = "DWG-100"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateProfileMasterValidator_WhenRequiredFieldsEmpty_ShouldFail()
    {
        var command = new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 0,
            ItemId = 0,
            ProfileCode = "",
            ProfileName = "",
            AlloyId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(5, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ItemId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProfileCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProfileName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("AlloyId"));
    }

    [Fact]
    public void CreateProfileMasterValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 1,
            AlloyId = 1,
            ProfileCode = new string('P', 51),
            ProfileName = new string('N', 151),
            DrawingNumber = new string('D', 101)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void UpdateProfileMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateProfileMasterCommand(new UpdateProfileMasterDto
        {
            Id = 1,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-01",
            ProfileName = "Profile 1",
            AlloyId = 1
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateProfileMasterValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateProfileMasterCommand(new UpdateProfileMasterDto
        {
            Id = 0,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-01",
            ProfileName = "Profile 1",
            AlloyId = 1
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
