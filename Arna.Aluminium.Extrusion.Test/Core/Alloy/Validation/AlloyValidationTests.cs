using Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Alloy.Validation;

public class AlloyValidationTests
{
    private readonly CreateAlloyCommandValidator _createValidator = new();
    private readonly UpdateAlloyCommandValidator _updateValidator = new();

    [Fact]
    public void CreateAlloyValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "6063",
            AlloyName = "Architectural Aluminium 6063",
            StandardName = "ASTM B221",
            Description = "Standard structural alloy",
            IsActive = true
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateAlloyValidator_WhenBranchZero_ShouldFail()
    {
        var command = new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 0,
            AlloyCode = "6063",
            AlloyName = "Alloy Name"
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
    }

    [Fact]
    public void CreateAlloyValidator_WhenAlloyCodeEmpty_ShouldFail()
    {
        var command = new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "",
            AlloyName = "Alloy Name"
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("AlloyCode"));
    }

    [Fact]
    public void CreateAlloyValidator_WhenAlloyNameEmpty_ShouldFail()
    {
        var command = new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "6063",
            AlloyName = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("AlloyName"));
    }

    [Fact]
    public void CreateAlloyValidator_WhenFieldsExceedMaxLength_ShouldFail()
    {
        var command = new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = new string('A', 31),
            AlloyName = new string('B', 101),
            StandardName = new string('C', 101),
            Description = new string('D', 501)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(4, result.Errors.Count);
    }

    [Fact]
    public void UpdateAlloyValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateAlloyCommand(new UpdateAlloyDto
        {
            Id = 1,
            BranchId = 1,
            AlloyCode = "6063",
            AlloyName = "Aluminium 6063",
            StandardName = "ASTM B221",
            IsActive = true
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateAlloyValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateAlloyCommand(new UpdateAlloyDto
        {
            Id = 0,
            BranchId = 1,
            AlloyCode = "6063",
            AlloyName = "Alloy 6063"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
