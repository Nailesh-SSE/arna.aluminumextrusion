using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationBatch.Validation;

public class HomogenizationBatchValidationTests
{
    private static HomogenizationBatchRecordDto CreateValidDto(int id = 0)
    {
        var dto = new HomogenizationBatchRecordDto { TargetSoakTimeMinutes = 1, BatchNo = "TEST-BatchNo", IsActive = true, ActualSoakTimeMinutes = 1, StartTime = DateTime.UtcNow, OperatorUserId = 1, StatusId = 1, FurnaceMachineProcessId = 1, ActualPeakTemperature = 10m, EndTime = DateTime.UtcNow, TargetTemperature = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateHomogenizationBatchValidator_WhenValid_ShouldPass()
    {
        var result = new CreateHomogenizationBatchCommandValidator().Validate(new CreateHomogenizationBatchCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateHomogenizationBatchValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteHomogenizationBatchValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteHomogenizationBatchCommandValidator().Validate(new DeleteHomogenizationBatchCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchCommand(null!, 1, 1, 1);
        var result = new CreateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenBatchNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BatchNo = "";
        var result = new CreateHomogenizationBatchCommandValidator().Validate(new CreateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenFurnaceMachineProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.FurnaceMachineProcessId = 0;
        var result = new CreateHomogenizationBatchCommandValidator().Validate(new CreateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenTargetTemperatureIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TargetTemperature = -1m;
        var result = new CreateHomogenizationBatchCommandValidator().Validate(new CreateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenOperatorUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.OperatorUserId = 0;
        var result = new CreateHomogenizationBatchCommandValidator().Validate(new CreateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateHomogenizationBatchCommandValidator().Validate(new CreateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchCommand(null!, 1, 1, 1);
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenBatchNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BatchNo = "";
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenFurnaceMachineProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.FurnaceMachineProcessId = 0;
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenTargetTemperatureIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TargetTemperature = -1m;
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenOperatorUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.OperatorUserId = 0;
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateHomogenizationBatchCommandValidator().Validate(new UpdateHomogenizationBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteHomogenizationBatchCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchCommand(0, 1, 1, 1);
        var result = new DeleteHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchCommand(1, 0, 1, 1);
        var result = new DeleteHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchCommand(1, 1, 0, 1);
        var result = new DeleteHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchCommand(1, 1, 1, 0);
        var result = new DeleteHomogenizationBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
