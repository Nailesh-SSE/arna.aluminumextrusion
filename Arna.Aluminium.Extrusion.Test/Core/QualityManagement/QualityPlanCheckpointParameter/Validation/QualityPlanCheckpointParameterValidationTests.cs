using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlanCheckpointParameter.Validation;

public class QualityPlanCheckpointParameterValidationTests
{
    private static QualityPlanCheckpointParameterRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityPlanCheckpointParameterRecordDto { IsActive = true, SamplingUomId = 1, SpecificationText = "TEST-SpecificationText", SequenceNo = 1, SamplingQuantity = 10m, UpperLimit = 10m, TargetValue = 10m, QualityParameterId = 1, IsMandatory = true, QualityPlanCheckpointId = 1, LowerLimit = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityPlanCheckpointParameterValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityPlanCheckpointParameterValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityPlanCheckpointParameterValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityPlanCheckpointParameterCommandValidator().Validate(new DeleteQualityPlanCheckpointParameterCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityPlanCheckpointParameterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointParameterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointParameterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointParameterCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointParameterCommand(null!, 1, 1, 1);
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointParameterCommandValidator_WhenQualityPlanCheckpointIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityPlanCheckpointId = 0;
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(new CreateQualityPlanCheckpointParameterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointParameterCommandValidator_WhenQualityParameterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityParameterId = 0;
        var result = new CreateQualityPlanCheckpointParameterCommandValidator().Validate(new CreateQualityPlanCheckpointParameterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointParameterCommand(null!, 1, 1, 1);
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(new UpdateQualityPlanCheckpointParameterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenQualityPlanCheckpointIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityPlanCheckpointId = 0;
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(new UpdateQualityPlanCheckpointParameterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointParameterCommandValidator_WhenQualityParameterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityParameterId = 0;
        var result = new UpdateQualityPlanCheckpointParameterCommandValidator().Validate(new UpdateQualityPlanCheckpointParameterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityPlanCheckpointParameterCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointParameterCommand(0, 1, 1, 1);
        var result = new DeleteQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCheckpointParameterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointParameterCommand(1, 0, 1, 1);
        var result = new DeleteQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCheckpointParameterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointParameterCommand(1, 1, 0, 1);
        var result = new DeleteQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCheckpointParameterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointParameterCommand(1, 1, 1, 0);
        var result = new DeleteQualityPlanCheckpointParameterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
