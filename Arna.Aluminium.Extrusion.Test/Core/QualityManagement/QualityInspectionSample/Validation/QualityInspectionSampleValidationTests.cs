using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityInspectionSample.Validation;

public class QualityInspectionSampleValidationTests
{
    private static QualityInspectionSampleRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityInspectionSampleRecordDto { IsActive = true, UomId = 1, Quantity = 10m, SampleIdentifier = "TEST-SampleIdentifier", SampleNo = "TEST-SampleNo", QualityCheckId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityInspectionSampleValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(new CreateQualityInspectionSampleCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityInspectionSampleValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(new UpdateQualityInspectionSampleCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityInspectionSampleValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityInspectionSampleCommandValidator().Validate(new DeleteQualityInspectionSampleCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityInspectionSampleCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityInspectionSampleCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionSampleCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityInspectionSampleCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionSampleCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityInspectionSampleCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionSampleCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityInspectionSampleCommand(null!, 1, 1, 1);
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionSampleCommandValidator_WhenQualityCheckIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityCheckId = 0;
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(new CreateQualityInspectionSampleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityInspectionSampleCommandValidator_WhenSampleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SampleNo = "";
        var result = new CreateQualityInspectionSampleCommandValidator().Validate(new CreateQualityInspectionSampleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionSampleCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionSampleCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionSampleCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityInspectionSampleCommand(null!, 1, 1, 1);
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(new UpdateQualityInspectionSampleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenQualityCheckIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityCheckId = 0;
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(new UpdateQualityInspectionSampleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityInspectionSampleCommandValidator_WhenSampleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SampleNo = "";
        var result = new UpdateQualityInspectionSampleCommandValidator().Validate(new UpdateQualityInspectionSampleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityInspectionSampleCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionSampleCommand(0, 1, 1, 1);
        var result = new DeleteQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityInspectionSampleCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionSampleCommand(1, 0, 1, 1);
        var result = new DeleteQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityInspectionSampleCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionSampleCommand(1, 1, 0, 1);
        var result = new DeleteQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityInspectionSampleCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityInspectionSampleCommand(1, 1, 1, 0);
        var result = new DeleteQualityInspectionSampleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
