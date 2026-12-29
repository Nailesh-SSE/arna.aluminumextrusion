using Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.DieMaster.Validation;

public class DieMasterValidationTests
{
    private readonly CreateDieMasterCommandValidator _createValidator = new();
    private readonly UpdateDieMasterCommandValidator _updateValidator = new();

    [Fact]
    public void CreateDieMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-6063",
            DieName = "Solid Extrusion Die 6063",
            ProfileId = 1,
            CavityCount = 2,
            StatusId = 5,
            DieType = "Solid"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateDieMasterValidator_WhenRequiredFieldsMissing_ShouldFail()
    {
        var command = new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 0,
            PlantId = 0,
            DieCode = "",
            DieName = "",
            ProfileId = 0,
            CavityCount = 0,
            StatusId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DieCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DieName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProfileId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("CavityCount"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StatusId"));
    }

    [Fact]
    public void CreateDieMasterValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            ProfileId = 1,
            StatusId = 5,
            CavityCount = 1,
            DieCode = new string('D', 51),
            DieName = new string('N', 151),
            DieType = new string('T', 51)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DieCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DieName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DieType"));
    }

    [Fact]
    public void UpdateDieMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-6063",
            DieName = "Updated Die Name",
            ProfileId = 1,
            CavityCount = 2,
            StatusId = 5,
            IsActive = true
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateDieMasterValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = 0,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-01",
            DieName = "Die Name",
            ProfileId = 1,
            CavityCount = 1,
            StatusId = 5
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
