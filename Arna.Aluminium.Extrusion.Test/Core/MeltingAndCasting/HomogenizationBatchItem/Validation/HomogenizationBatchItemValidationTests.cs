using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationBatchItem.Validation;

public class HomogenizationBatchItemValidationTests
{
    private static HomogenizationBatchItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new HomogenizationBatchItemRecordDto { LossWeight = 10m, WarehouseLocationId = 1, OutputWeight = 10m, OutputLotId = 1, UomId = 1, CastingBatchId = 1, Quantity = 10m, HomogenizationBatchId = 1, IsActive = true, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateHomogenizationBatchItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(new CreateHomogenizationBatchItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateHomogenizationBatchItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteHomogenizationBatchItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteHomogenizationBatchItemCommandValidator().Validate(new DeleteHomogenizationBatchItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateHomogenizationBatchItemCommand(null!, 1, 1, 1);
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenHomogenizationBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.HomogenizationBatchId = 0;
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(new CreateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenCastingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.CastingBatchId = 0;
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(new CreateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(new CreateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(new CreateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateHomogenizationBatchItemCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateHomogenizationBatchItemCommandValidator().Validate(new CreateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateHomogenizationBatchItemCommand(null!, 1, 1, 1);
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenHomogenizationBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.HomogenizationBatchId = 0;
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenCastingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.CastingBatchId = 0;
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateHomogenizationBatchItemCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateHomogenizationBatchItemCommandValidator().Validate(new UpdateHomogenizationBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteHomogenizationBatchItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchItemCommand(0, 1, 1, 1);
        var result = new DeleteHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationBatchItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchItemCommand(1, 0, 1, 1);
        var result = new DeleteHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationBatchItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchItemCommand(1, 1, 0, 1);
        var result = new DeleteHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteHomogenizationBatchItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteHomogenizationBatchItemCommand(1, 1, 1, 0);
        var result = new DeleteHomogenizationBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
