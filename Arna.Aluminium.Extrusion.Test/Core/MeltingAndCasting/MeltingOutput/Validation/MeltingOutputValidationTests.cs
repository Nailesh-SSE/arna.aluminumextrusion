using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingOutput.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingOutput.Validation;

public class MeltingOutputValidationTests
{
    private static MeltingOutputRecordDto CreateValidDto(int id = 0)
    {
        var dto = new MeltingOutputRecordDto { IsActive = true, UomId = 1, MeltingBatchId = 1, CastingBatchId = 1, Quantity = 10m, OutputType = "TEST-OutputType", ItemId = 1, OutputDateTime = DateTime.UtcNow, ReasonCodeId = 1, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateMeltingOutputValidator_WhenValid_ShouldPass()
    {
        var result = new CreateMeltingOutputCommandValidator().Validate(new CreateMeltingOutputCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingOutputValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingOutputValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteMeltingOutputCommandValidator().Validate(new DeleteMeltingOutputCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingOutputCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingOutputCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingOutputCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateMeltingOutputCommand(null!, 1, 1, 1);
        var result = new CreateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeltingBatchId = 0;
        var result = new CreateMeltingOutputCommandValidator().Validate(new CreateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenOutputTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.OutputType = "";
        var result = new CreateMeltingOutputCommandValidator().Validate(new CreateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateMeltingOutputCommandValidator().Validate(new CreateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateMeltingOutputCommandValidator().Validate(new CreateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingOutputCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateMeltingOutputCommandValidator().Validate(new CreateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingOutputCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingOutputCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingOutputCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateMeltingOutputCommand(null!, 1, 1, 1);
        var result = new UpdateMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeltingBatchId = 0;
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenOutputTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.OutputType = "";
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingOutputCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateMeltingOutputCommandValidator().Validate(new UpdateMeltingOutputCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingOutputCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingOutputCommand(0, 1, 1, 1);
        var result = new DeleteMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingOutputCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingOutputCommand(1, 0, 1, 1);
        var result = new DeleteMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingOutputCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingOutputCommand(1, 1, 0, 1);
        var result = new DeleteMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingOutputCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingOutputCommand(1, 1, 1, 0);
        var result = new DeleteMeltingOutputCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
