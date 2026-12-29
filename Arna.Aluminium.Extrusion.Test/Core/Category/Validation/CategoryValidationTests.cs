using Arna.Aluminium.Extrusion.Application.Core.Category.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Category.Validation;

public class CategoryValidationTests
{
    private readonly CreateCategoryCommandValidator _createValidator = new();
    private readonly UpdateCategoryCommandValidator _updateValidator = new();

    [Fact]
    public void CreateCategoryValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "BILLET",
            CategoryName = "Aluminium Billets",
            CategoryImage = "/images/cat/billet.png"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateCategoryValidator_WhenBranchZero_ShouldFail()
    {
        var command = new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 0,
            CategoryCode = "CAT1",
            CategoryName = "Cat Name"
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
    }

    [Fact]
    public void CreateCategoryValidator_WhenCodeOrNameEmpty_ShouldFail()
    {
        var command = new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = "",
            CategoryName = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void CreateCategoryValidator_WhenFieldsExceedMaxLength_ShouldFail()
    {
        var command = new CreateCategoryCommand(new CreateCategoryDto
        {
            BranchId = 1,
            CategoryCode = new string('C', 31),
            CategoryName = new string('N', 101),
            CategoryImage = new string('I', 501)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void UpdateCategoryValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = 1,
            BranchId = 1,
            CategoryCode = "CAT1",
            CategoryName = "Updated Category",
            IsActive = true
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateCategoryValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateCategoryCommand(new UpdateCategoryDto
        {
            Id = 0,
            BranchId = 1,
            CategoryCode = "CAT1",
            CategoryName = "Cat Name"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
