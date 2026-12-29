using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingPlan.Validation;

public class AgeingPlanValidationTests
{
    private static AgeingPlanRecordDto CreateValidDto(int id = 0)
    {
        var dto = new AgeingPlanRecordDto { SoakTimeMinutes = 1, IsActive = true, PlanDate = DateOnly.FromDateTime(DateTime.UtcNow), TemperId = 1, MachineProcessMappingId = 1, StatusId = 1, PlanNo = "TEST-PlanNo", ProfileId = 1, CoolingMethod = "TEST-CoolingMethod", AgeingType = "TEST-AgeingType", RampRate = 10m, TargetTemperature = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateAgeingPlanValidator_WhenValid_ShouldPass()
    {
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(new CreateAgeingPlanRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingPlanValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateAgeingPlanCommandValidator().Validate(new UpdateAgeingPlanCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingPlanValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteAgeingPlanCommandValidator().Validate(new DeleteAgeingPlanCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingPlanRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingPlanRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingPlanRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateAgeingPlanRecordCommand(null!, 1, 1, 1);
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenPlanNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PlanNo = "";
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(new CreateAgeingPlanRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(new CreateAgeingPlanRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanRecordCommandValidator_WhenAgeingTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AgeingType = "";
        var result = new CreateAgeingPlanRecordCommandValidator().Validate(new CreateAgeingPlanRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanCommand(null!, 1, 1, 1);
        var result = new UpdateAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateAgeingPlanCommandValidator().Validate(new UpdateAgeingPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenPlanNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PlanNo = "";
        var result = new UpdateAgeingPlanCommandValidator().Validate(new UpdateAgeingPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateAgeingPlanCommandValidator().Validate(new UpdateAgeingPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanCommandValidator_WhenAgeingTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AgeingType = "";
        var result = new UpdateAgeingPlanCommandValidator().Validate(new UpdateAgeingPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingPlanCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanCommand(0, 1, 1, 1);
        var result = new DeleteAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingPlanCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanCommand(1, 0, 1, 1);
        var result = new DeleteAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingPlanCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanCommand(1, 1, 0, 1);
        var result = new DeleteAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingPlanCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanCommand(1, 1, 1, 0);
        var result = new DeleteAgeingPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
