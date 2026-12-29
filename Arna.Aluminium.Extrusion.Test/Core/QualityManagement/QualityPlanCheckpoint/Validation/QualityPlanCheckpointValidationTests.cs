using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlanCheckpoint.Validation;

public class QualityPlanCheckpointValidationTests
{
    private static QualityPlanCheckpointRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityPlanCheckpointRecordDto { CheckpointCode = "TEST-CheckpointCode", CheckpointName = "TEST-CheckpointName", InspectionType = "TEST-InspectionType", SequenceNo = 1, IsActive = true, IsMandatory = true, ProcessId = 1, Description = "TEST-Description", QualityPlanId = 1, SamplingMethod = "TEST-SamplingMethod" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityPlanCheckpointValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(new CreateQualityPlanCheckpointCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityPlanCheckpointValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityPlanCheckpointValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityPlanCheckpointCommandValidator().Validate(new DeleteQualityPlanCheckpointCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityPlanCheckpointCommand(null!, 1, 1, 1);
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenQualityPlanIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityPlanId = 0;
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(new CreateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProcessId = 0;
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(new CreateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenCheckpointCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.CheckpointCode = "";
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(new CreateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenCheckpointNameIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.CheckpointName = "";
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(new CreateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanCheckpointCommandValidator_WhenInspectionTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.InspectionType = "";
        var result = new CreateQualityPlanCheckpointCommandValidator().Validate(new CreateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCheckpointCommand(null!, 1, 1, 1);
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenQualityPlanIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityPlanId = 0;
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProcessId = 0;
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenCheckpointCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.CheckpointCode = "";
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenCheckpointNameIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.CheckpointName = "";
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCheckpointCommandValidator_WhenInspectionTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.InspectionType = "";
        var result = new UpdateQualityPlanCheckpointCommandValidator().Validate(new UpdateQualityPlanCheckpointCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityPlanCheckpointCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointCommand(0, 1, 1, 1);
        var result = new DeleteQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCheckpointCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointCommand(1, 0, 1, 1);
        var result = new DeleteQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCheckpointCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointCommand(1, 1, 0, 1);
        var result = new DeleteQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCheckpointCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCheckpointCommand(1, 1, 1, 0);
        var result = new DeleteQualityPlanCheckpointCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
