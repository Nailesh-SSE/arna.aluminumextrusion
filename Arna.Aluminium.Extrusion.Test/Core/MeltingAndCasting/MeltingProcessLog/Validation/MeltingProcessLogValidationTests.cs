using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingProcessLog.Validation;

public class MeltingProcessLogValidationTests
{
    private static MeltingProcessLogRecordDto CreateValidDto(int id = 0)
    {
        var dto = new MeltingProcessLogRecordDto { StartTime = DateTime.UtcNow, UserId = 1, EndTime = DateTime.UtcNow, ProcessId = 1, IsActive = true, MeltingBatchId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateMeltingProcessLogValidator_WhenValid_ShouldPass()
    {
        var result = new CreateMeltingProcessLogCommandValidator().Validate(new CreateMeltingProcessLogCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingProcessLogValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(new UpdateMeltingProcessLogCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingProcessLogValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteMeltingProcessLogCommandValidator().Validate(new DeleteMeltingProcessLogCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingProcessLogCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingProcessLogCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingProcessLogCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateMeltingProcessLogCommand(null!, 1, 1, 1);
        var result = new CreateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeltingBatchId = 0;
        var result = new CreateMeltingProcessLogCommandValidator().Validate(new CreateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProcessId = 0;
        var result = new CreateMeltingProcessLogCommandValidator().Validate(new CreateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingProcessLogCommandValidator_WhenUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UserId = 0;
        var result = new CreateMeltingProcessLogCommandValidator().Validate(new CreateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingProcessLogCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingProcessLogCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingProcessLogCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateMeltingProcessLogCommand(null!, 1, 1, 1);
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(new UpdateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeltingBatchId = 0;
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(new UpdateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProcessId = 0;
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(new UpdateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingProcessLogCommandValidator_WhenUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UserId = 0;
        var result = new UpdateMeltingProcessLogCommandValidator().Validate(new UpdateMeltingProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingProcessLogCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingProcessLogCommand(0, 1, 1, 1);
        var result = new DeleteMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingProcessLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingProcessLogCommand(1, 0, 1, 1);
        var result = new DeleteMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingProcessLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingProcessLogCommand(1, 1, 0, 1);
        var result = new DeleteMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingProcessLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingProcessLogCommand(1, 1, 1, 0);
        var result = new DeleteMeltingProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
