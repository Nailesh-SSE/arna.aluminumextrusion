using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationTemperatureLog.Validation;

public class HomogenizationTemperatureLogValidationTests
{
    private static HomogenizationTemperatureLogRecordDto CreateValidDto(int id = 0)
    {
        var dto = new HomogenizationTemperatureLogRecordDto { ZoneNo = 1, Temperature = 10m, RecordedByUserId = 1, HomogenizationBatchId = 1, IsActive = true, TargetTemperature = 10m, RecordedAt = DateTime.UtcNow };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateHomogenizationTemperatureLogValidator_WhenValid_ShouldPass()
    {
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateHomogenizationTemperatureLogValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteHomogenizationTemperatureLogValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteHomogenizationTemperatureLogCommandValidator().Validate(new DeleteHomogenizationTemperatureLogCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateHomogenizationTemperatureLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationTemperatureLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationTemperatureLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationTemperatureLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateHomogenizationTemperatureLogCommand(null!, 1, 1, 1);
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationTemperatureLogCommandValidator_WhenHomogenizationBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.HomogenizationBatchId = 0;
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(new CreateHomogenizationTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationTemperatureLogCommandValidator_WhenTemperatureIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Temperature = -1m;
        var result = new CreateHomogenizationTemperatureLogCommandValidator().Validate(new CreateHomogenizationTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateHomogenizationTemperatureLogCommand(null!, 1, 1, 1);
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(new UpdateHomogenizationTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenHomogenizationBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.HomogenizationBatchId = 0;
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(new UpdateHomogenizationTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationTemperatureLogCommandValidator_WhenTemperatureIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Temperature = -1m;
        var result = new UpdateHomogenizationTemperatureLogCommandValidator().Validate(new UpdateHomogenizationTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteHomogenizationTemperatureLogCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationTemperatureLogCommand(0, 1, 1, 1);
        var result = new DeleteHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationTemperatureLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationTemperatureLogCommand(1, 0, 1, 1);
        var result = new DeleteHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationTemperatureLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationTemperatureLogCommand(1, 1, 0, 1);
        var result = new DeleteHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationTemperatureLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationTemperatureLogCommand(1, 1, 1, 0);
        var result = new DeleteHomogenizationTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
