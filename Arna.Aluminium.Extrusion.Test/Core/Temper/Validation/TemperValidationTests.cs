using Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Temper.Validation;

public class TemperValidationTests
{
    private readonly CreateTemperCommandValidator _createValidator = new();
    private readonly UpdateTemperCommandValidator _updateValidator = new();

    [Fact]
    public void CreateTemperValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T6",
            TemperName = "Solution Treated and Artificially Aged",
            TemperType = "Thermally Treated",
            Description = "Standard structural heat treatment"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateTemperValidator_WhenRequiredFieldsEmpty_ShouldFail()
    {
        var command = new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 0,
            TemperCode = "",
            TemperName = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TemperCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TemperName"));
    }

    [Fact]
    public void CreateTemperValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = new string('T', 31),
            TemperName = new string('N', 101),
            TemperType = new string('Y', 51),
            Description = new string('D', 501)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(4, result.Errors.Count);
    }

    [Fact]
    public void UpdateTemperValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateTemperCommand(new UpdateTemperDto
        {
            Id = 1,
            BranchId = 1,
            TemperCode = "T6",
            TemperName = "Temper 6"
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateTemperValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateTemperCommand(new UpdateTemperDto
        {
            Id = 0,
            BranchId = 1,
            TemperCode = "T6",
            TemperName = "Temper 6"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
