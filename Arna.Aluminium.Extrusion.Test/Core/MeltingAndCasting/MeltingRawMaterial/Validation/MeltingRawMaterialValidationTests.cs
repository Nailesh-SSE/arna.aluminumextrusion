using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingRawMaterial.Validation;

public class MeltingRawMaterialValidationTests
{
    private static MeltingRawMaterialRecordDto CreateValidDto(int id = 0)
    {
        var dto = new MeltingRawMaterialRecordDto { ItemId = 1, UomId = 1, ScrapRecoveryId = 1, Weight = 10m, Quantity = 10m, RawMaterialLotId = 1, MeltingBatchId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateMeltingRawMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(new CreateMeltingRawMaterialCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingRawMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingRawMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteMeltingRawMaterialCommandValidator().Validate(new DeleteMeltingRawMaterialCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingRawMaterialCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingRawMaterialCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingRawMaterialCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateMeltingRawMaterialCommand(null!, 1, 1, 1);
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeltingBatchId = 0;
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(new CreateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ItemId = 0;
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(new CreateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(new CreateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(new CreateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingRawMaterialCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateMeltingRawMaterialCommandValidator().Validate(new CreateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingRawMaterialCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingRawMaterialCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingRawMaterialCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateMeltingRawMaterialCommand(null!, 1, 1, 1);
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeltingBatchId = 0;
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ItemId = 0;
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingRawMaterialCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateMeltingRawMaterialCommandValidator().Validate(new UpdateMeltingRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingRawMaterialCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingRawMaterialCommand(0, 1, 1, 1);
        var result = new DeleteMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingRawMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingRawMaterialCommand(1, 0, 1, 1);
        var result = new DeleteMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingRawMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingRawMaterialCommand(1, 1, 0, 1);
        var result = new DeleteMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingRawMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingRawMaterialCommand(1, 1, 1, 0);
        var result = new DeleteMeltingRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
