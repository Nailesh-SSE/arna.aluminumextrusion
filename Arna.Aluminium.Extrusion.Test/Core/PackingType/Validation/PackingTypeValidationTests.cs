using Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingType.Validation;

public class PackingTypeValidationTests
{
    private readonly CreatePackingTypeCommandValidator _createValidator = new();
    private readonly UpdatePackingTypeCommandValidator _updateValidator = new();

    [Fact]
    public void CreatePackingTypeValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = "PKG-STRAP-WOOD",
            PackingTypeName = "Wooden Box with Steel Strapping",
            Description = "Export bundle packaging"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreatePackingTypeValidator_WhenRequiredFieldsEmpty_ShouldFail()
    {
        var command = new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 0,
            PackingTypeCode = "",
            PackingTypeName = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PackingTypeCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PackingTypeName"));
    }

    [Fact]
    public void CreatePackingTypeValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = new string('P', 31),
            PackingTypeName = new string('N', 101),
            Description = new string('D', 501)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void UpdatePackingTypeValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdatePackingTypeCommand(new UpdatePackingTypeDto
        {
            Id = 1,
            BranchId = 1,
            PackingTypeCode = "PKG-01",
            PackingTypeName = "Packing One"
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdatePackingTypeValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdatePackingTypeCommand(new UpdatePackingTypeDto
        {
            Id = 0,
            BranchId = 1,
            PackingTypeCode = "PKG-01",
            PackingTypeName = "Packing One"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
