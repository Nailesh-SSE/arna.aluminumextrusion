using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Validation;

public class AgeingTemperatureLogValidationTests
{
    private static AgeingTemperatureLogRecordDto CreateValidDto(int id = 0)
    {
        var dto = new AgeingTemperatureLogRecordDto { ZoneNo = 1, Temperature = 10m, AgeingBatchId = 1, RecordedByUserId = 1, IsActive = true, TargetTemperature = 10m, RecordedAt = DateTime.UtcNow };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateAgeingTemperatureLogValidator_WhenValid_ShouldPass()
    {
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(new CreateAgeingTemperatureLogCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingTemperatureLogValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(new UpdateAgeingTemperatureLogCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingTemperatureLogValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteAgeingTemperatureLogCommandValidator().Validate(new DeleteAgeingTemperatureLogCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateAgeingTemperatureLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingTemperatureLogCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingTemperatureLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingTemperatureLogCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingTemperatureLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingTemperatureLogCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingTemperatureLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateAgeingTemperatureLogCommand(null!, 1, 1, 1);
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingTemperatureLogCommandValidator_WhenAgeingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AgeingBatchId = 0;
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(new CreateAgeingTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingTemperatureLogCommandValidator_WhenTemperatureIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Temperature = -1m;
        var result = new CreateAgeingTemperatureLogCommandValidator().Validate(new CreateAgeingTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingTemperatureLogCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingTemperatureLogCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingTemperatureLogCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateAgeingTemperatureLogCommand(null!, 1, 1, 1);
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(new UpdateAgeingTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenAgeingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AgeingBatchId = 0;
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(new UpdateAgeingTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingTemperatureLogCommandValidator_WhenTemperatureIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Temperature = -1m;
        var result = new UpdateAgeingTemperatureLogCommandValidator().Validate(new UpdateAgeingTemperatureLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingTemperatureLogCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingTemperatureLogCommand(0, 1, 1, 1);
        var result = new DeleteAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingTemperatureLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingTemperatureLogCommand(1, 0, 1, 1);
        var result = new DeleteAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingTemperatureLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingTemperatureLogCommand(1, 1, 0, 1);
        var result = new DeleteAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingTemperatureLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingTemperatureLogCommand(1, 1, 1, 0);
        var result = new DeleteAgeingTemperatureLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
