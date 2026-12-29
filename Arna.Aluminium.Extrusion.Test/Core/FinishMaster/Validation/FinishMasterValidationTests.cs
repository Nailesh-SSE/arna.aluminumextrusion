using Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.FinishMaster.Validation;

public class FinishMasterValidationTests
{
    private readonly CreateFinishMasterCommandValidator _createValidator = new();
    private readonly UpdateFinishMasterCommandValidator _updateValidator = new();

    [Fact]
    public void CreateFinishMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-01",
            FinishName = "Bronze Anodized 20 Micron",
            FinishCategory = "Anodized",
            Description = "Dark bronze anodizing finish"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateFinishMasterValidator_WhenRequiredFieldsEmpty_ShouldFail()
    {
        var command = new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 0,
            PlantId = 0,
            FinishCode = "",
            FinishName = "",
            FinishCategory = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(5, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("FinishCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("FinishName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("FinishCategory"));
    }

    [Fact]
    public void CreateFinishMasterValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = new string('F', 31),
            FinishName = new string('N', 101),
            FinishCategory = new string('C', 51),
            Description = new string('D', 501)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(4, result.Errors.Count);
    }

    [Fact]
    public void UpdateFinishMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateFinishMasterCommand(new UpdateFinishMasterDto
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-01",
            FinishName = "Finish 1",
            FinishCategory = "Anodized"
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateFinishMasterValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateFinishMasterCommand(new UpdateFinishMasterDto
        {
            Id = 0,
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-01",
            FinishName = "Finish 1",
            FinishCategory = "Anodized"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
