using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingBatch.Validation;

public class CastingBatchValidationTests
{
    private static CastingBatchRecordDto CreateValidDto(int id = 0)
    {
        var dto = new CastingBatchRecordDto { OutputUomId = 1, BatchNo = "TEST-BatchNo", AlloyId = 1, WarehouseLocationId = 1, NoOfBillets = 1, BilletCastMasterId = 1, StartTime = DateTime.UtcNow, MachineId = 1, OutputQuantity = 10m, OutputLotId = 1, OperatorUserId = 1, LossWeight = 10m, StatusId = 1, IsActive = true, EndTime = DateTime.UtcNow, Diameter = 10m, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateCastingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateCastingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteCastingBatchValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteCastingBatchCommandValidator().Validate(new DeleteCastingBatchCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingBatchRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateCastingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingBatchRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateCastingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingBatchRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateCastingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateCastingBatchRecordCommand(null!, 1, 1, 1);
        var result = new CreateCastingBatchRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenBatchNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BatchNo = "";
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenMachineIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MachineId = 0;
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenAlloyIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AlloyId = 0;
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenBilletCastMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BilletCastMasterId = 0;
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingBatchRecordCommandValidator_WhenOutputUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.OutputUomId = 0;
        var result = new CreateCastingBatchRecordCommandValidator().Validate(new CreateCastingBatchRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingBatchCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingBatchCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingBatchCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateCastingBatchCommand(null!, 1, 1, 1);
        var result = new UpdateCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenBatchNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BatchNo = "";
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenMachineIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MachineId = 0;
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenAlloyIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AlloyId = 0;
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenBilletCastMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BilletCastMasterId = 0;
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingBatchCommandValidator_WhenOutputUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.OutputUomId = 0;
        var result = new UpdateCastingBatchCommandValidator().Validate(new UpdateCastingBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteCastingBatchCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingBatchCommand(0, 1, 1, 1);
        var result = new DeleteCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingBatchCommand(1, 0, 1, 1);
        var result = new DeleteCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingBatchCommand(1, 1, 0, 1);
        var result = new DeleteCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingBatchCommand(1, 1, 1, 0);
        var result = new DeleteCastingBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
