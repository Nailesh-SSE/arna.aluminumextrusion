using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingBatch.Validation;

public class MeltingBatchValidationTests
{
    private static MeltingBatchRecordDto CreateValidDto(int id = 0)
    {
        var dto = new MeltingBatchRecordDto { TargetAlloyId = 1, OperatorUserId = 1, TotalOutputWeight = 10m, HeatNo = "TEST-HeatNo", SupervisorUserId = 1, TotalInputWeight = 10m, StartTime = DateTime.UtcNow, MachineId = 1, StatusId = 1, IsActive = true, EndTime = DateTime.UtcNow, Code = "TEST-Code", ActualAlloyId = 1, RejectedWeight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateMeltingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteMeltingBatchCommandValidator().Validate(new DeleteMeltingBatchCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingBatchRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingBatchRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingBatchRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateMeltingBatchRecordCommand(null!, 1, 1, 1);
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenMachineIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MachineId = 0;
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Code = "";
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenHeatNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.HeatNo = "";
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenTargetAlloyIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TargetAlloyId = 0;
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenTotalInputWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TotalInputWeight = -1m;
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenTotalOutputWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TotalOutputWeight = -1m;
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenRejectedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RejectedWeight = -1m;
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingBatchRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateMeltingBatchRecordCommandValidator().Validate(new CreateMeltingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingBatchCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingBatchCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingBatchCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateMeltingBatchCommand(null!, 1, 1, 1);
        var result = new UpdateMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenMachineIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MachineId = 0;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Code = "";
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenHeatNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.HeatNo = "";
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenTargetAlloyIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TargetAlloyId = 0;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenTotalInputWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TotalInputWeight = -1m;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenTotalOutputWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TotalOutputWeight = -1m;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenRejectedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RejectedWeight = -1m;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateMeltingBatchCommandValidator().Validate(new UpdateMeltingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingBatchCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingBatchCommand(0, 1, 1, 1);
        var result = new DeleteMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingBatchCommand(1, 0, 1, 1);
        var result = new DeleteMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingBatchCommand(1, 1, 0, 1);
        var result = new DeleteMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingBatchCommand(1, 1, 1, 0);
        var result = new DeleteMeltingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
