using Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ItemMaster.Validation;

public class ItemMasterValidationTests
{
    private readonly CreateItemMasterCommandValidator _createValidator = new();
    private readonly UpdateItemMasterCommandValidator _updateValidator = new();

    [Fact]
    public void CreateItemMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "RM-BILLET-6063",
            ItemName = "Aluminium Billet 6063 Grade",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateItemMasterValidator_WhenRequiredFieldsEmpty_ShouldFail()
    {
        var command = new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 0,
            ItemCode = "",
            ItemName = "",
            UomId = 0,
            ItemType = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(5, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ItemCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ItemName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("UomId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ItemType"));
    }

    [Fact]
    public void CreateItemMasterValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            UomId = 1,
            ItemCode = new string('I', 101),
            ItemName = new string('N', 256),
            ItemType = new string('T', 31)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void UpdateItemMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateItemMasterCommand(new UpdateItemMasterDto
        {
            Id = 1,
            BranchId = 1,
            ItemCode = "RM-BILLET",
            ItemName = "Billet",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateItemMasterValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateItemMasterCommand(new UpdateItemMasterDto
        {
            Id = 0,
            BranchId = 1,
            ItemCode = "RM-BILLET",
            ItemName = "Billet",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
