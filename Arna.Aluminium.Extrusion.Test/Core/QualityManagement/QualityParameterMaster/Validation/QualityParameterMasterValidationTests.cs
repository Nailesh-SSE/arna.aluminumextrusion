using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityParameterMaster.Validation;

public class QualityParameterMasterValidationTests
{
    private static QualityParameterMasterRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityParameterMasterRecordDto { ParameterCode = "TEST-ParameterCode", Description = "TEST-Description", DefaultUomId = 1, IsActive = true, ParameterName = "TEST-ParameterName", ParameterType = "TEST-ParameterType" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityParameterMasterValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityParameterMasterCommandValidator().Validate(new CreateQualityParameterMasterCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityParameterMasterValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(new UpdateQualityParameterMasterCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityParameterMasterValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityParameterMasterCommandValidator().Validate(new DeleteQualityParameterMasterCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityParameterMasterCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityParameterMasterCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityParameterMasterCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityParameterMasterCommand(null!, 1, 1, 1);
        var result = new CreateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenParameterCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ParameterCode = "";
        var result = new CreateQualityParameterMasterCommandValidator().Validate(new CreateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenParameterNameIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ParameterName = "";
        var result = new CreateQualityParameterMasterCommandValidator().Validate(new CreateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityParameterMasterCommandValidator_WhenParameterTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ParameterType = "";
        var result = new CreateQualityParameterMasterCommandValidator().Validate(new CreateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityParameterMasterCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityParameterMasterCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityParameterMasterCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityParameterMasterCommand(null!, 1, 1, 1);
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(new UpdateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenParameterCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ParameterCode = "";
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(new UpdateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenParameterNameIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ParameterName = "";
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(new UpdateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityParameterMasterCommandValidator_WhenParameterTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ParameterType = "";
        var result = new UpdateQualityParameterMasterCommandValidator().Validate(new UpdateQualityParameterMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityParameterMasterCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityParameterMasterCommand(0, 1, 1, 1);
        var result = new DeleteQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityParameterMasterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityParameterMasterCommand(1, 0, 1, 1);
        var result = new DeleteQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityParameterMasterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityParameterMasterCommand(1, 1, 0, 1);
        var result = new DeleteQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityParameterMasterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityParameterMasterCommand(1, 1, 1, 0);
        var result = new DeleteQualityParameterMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
