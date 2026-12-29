using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityMeasurement.Validation;

public class QualityMeasurementValidationTests
{
    private static QualityMeasurementRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityMeasurementRecordDto { QualityInspectionResultId = 1, Value = 10m, MeasuredAt = DateTime.UtcNow, MeasurementPoint = "TEST-MeasurementPoint", IsActive = true, ReadingSequence = 1, MeasuredByUserId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityMeasurementValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityMeasurementCommandValidator().Validate(new CreateQualityMeasurementCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityMeasurementValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityMeasurementCommandValidator().Validate(new UpdateQualityMeasurementCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityMeasurementValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityMeasurementCommandValidator().Validate(new DeleteQualityMeasurementCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityMeasurementCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityMeasurementCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityMeasurementCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityMeasurementCommand(null!, 1, 1, 1);
        var result = new CreateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenQualityInspectionResultIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityInspectionResultId = 0;
        var result = new CreateQualityMeasurementCommandValidator().Validate(new CreateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenMeasurementPointIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeasurementPoint = "";
        var result = new CreateQualityMeasurementCommandValidator().Validate(new CreateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityMeasurementCommandValidator_WhenMeasuredByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeasuredByUserId = 0;
        var result = new CreateQualityMeasurementCommandValidator().Validate(new CreateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityMeasurementCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityMeasurementCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityMeasurementCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityMeasurementCommand(null!, 1, 1, 1);
        var result = new UpdateQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityMeasurementCommandValidator().Validate(new UpdateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenQualityInspectionResultIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityInspectionResultId = 0;
        var result = new UpdateQualityMeasurementCommandValidator().Validate(new UpdateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenMeasurementPointIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeasurementPoint = "";
        var result = new UpdateQualityMeasurementCommandValidator().Validate(new UpdateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityMeasurementCommandValidator_WhenMeasuredByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeasuredByUserId = 0;
        var result = new UpdateQualityMeasurementCommandValidator().Validate(new UpdateQualityMeasurementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityMeasurementCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityMeasurementCommand(0, 1, 1, 1);
        var result = new DeleteQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityMeasurementCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityMeasurementCommand(1, 0, 1, 1);
        var result = new DeleteQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityMeasurementCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityMeasurementCommand(1, 1, 0, 1);
        var result = new DeleteQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityMeasurementCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityMeasurementCommand(1, 1, 1, 0);
        var result = new DeleteQualityMeasurementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
