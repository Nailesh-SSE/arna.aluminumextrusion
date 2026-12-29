using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingBatch.Validation;

public class AgeingBatchValidationTests
{
    private static AgeingBatchRecordDto CreateValidDto(int id = 0)
    {
        var dto = new AgeingBatchRecordDto { AgeingPlanId = 1, IsActive = true, ChargeShiftId = 1, ActualSoakTimeMinutes = 1, StartTime = DateTime.UtcNow, TargetTemperature = 10m, OperatorUserId = 1, FurnaceId = 1, StatusId = 1, ActualPeakTemperature = 10m, EndTime = DateTime.UtcNow, Code = "TEST-Code", TargetSoakTimeMinutes = 1, ChargeDate = DateTime.UtcNow };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateAgeingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(new CreateAgeingBatchRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateAgeingBatchCommandValidator().Validate(new UpdateAgeingBatchCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteAgeingBatchCommandValidator().Validate(new DeleteAgeingBatchCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingBatchRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingBatchRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingBatchRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateAgeingBatchRecordCommand(null!, 1, 1, 1);
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Code = "";
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(new CreateAgeingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(new CreateAgeingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchRecordCommandValidator_WhenAgeingPlanIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AgeingPlanId = 0;
        var result = new CreateAgeingBatchRecordCommandValidator().Validate(new CreateAgeingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchCommand(null!, 1, 1, 1);
        var result = new UpdateAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateAgeingBatchCommandValidator().Validate(new UpdateAgeingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Code = "";
        var result = new UpdateAgeingBatchCommandValidator().Validate(new UpdateAgeingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateAgeingBatchCommandValidator().Validate(new UpdateAgeingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchCommandValidator_WhenAgeingPlanIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AgeingPlanId = 0;
        var result = new UpdateAgeingBatchCommandValidator().Validate(new UpdateAgeingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingBatchCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchCommand(0, 1, 1, 1);
        var result = new DeleteAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchCommand(1, 0, 1, 1);
        var result = new DeleteAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchCommand(1, 1, 0, 1);
        var result = new DeleteAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchCommand(1, 1, 1, 0);
        var result = new DeleteAgeingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
