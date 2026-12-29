using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityInspectionResult.Validation;

public class QualityInspectionResultValidationTests
{
    private static QualityInspectionResultRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityInspectionResultRecordDto { QualityCheckId = 1, TextValue = "TEST-TextValue", QualityInspectionSampleId = 1, UomId = 1, IsActive = true, UpperLimit = 10m, MeasuredValue = 10m, QualityParameterId = 1, QualityPlanCheckpointParameterId = 1, TestCode = "TEST-TestCode", LowerLimit = 10m, ResultStatus = "TEST-ResultStatus" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityInspectionResultValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityInspectionResultCommandValidator().Validate(new CreateQualityInspectionResultCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityInspectionResultValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(new UpdateQualityInspectionResultCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityInspectionResultValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityInspectionResultCommandValidator().Validate(new DeleteQualityInspectionResultCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityInspectionResultCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityInspectionResultCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityInspectionResultCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityInspectionResultCommand(null!, 1, 1, 1);
        var result = new CreateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenQualityCheckIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityCheckId = 0;
        var result = new CreateQualityInspectionResultCommandValidator().Validate(new CreateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenTestCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TestCode = "";
        var result = new CreateQualityInspectionResultCommandValidator().Validate(new CreateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenResultStatusIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ResultStatus = "";
        var result = new CreateQualityInspectionResultCommandValidator().Validate(new CreateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionResultCommandValidator_WhenQualityParameterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityParameterId = 0;
        var result = new CreateQualityInspectionResultCommandValidator().Validate(new CreateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionResultCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionResultCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionResultCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionResultCommand(null!, 1, 1, 1);
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(new UpdateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenQualityCheckIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityCheckId = 0;
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(new UpdateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenTestCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TestCode = "";
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(new UpdateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenResultStatusIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ResultStatus = "";
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(new UpdateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionResultCommandValidator_WhenQualityParameterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityParameterId = 0;
        var result = new UpdateQualityInspectionResultCommandValidator().Validate(new UpdateQualityInspectionResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityInspectionResultCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionResultCommand(0, 1, 1, 1);
        var result = new DeleteQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityInspectionResultCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionResultCommand(1, 0, 1, 1);
        var result = new DeleteQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityInspectionResultCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionResultCommand(1, 1, 0, 1);
        var result = new DeleteQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityInspectionResultCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionResultCommand(1, 1, 1, 0);
        var result = new DeleteQualityInspectionResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
