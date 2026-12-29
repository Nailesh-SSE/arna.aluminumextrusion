using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleTareWeight.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.BundleTareWeight.Validation;

public class BundleTareWeightValidationTests
{
    private static BundleTareWeightRecordDto CreateValidDto(int id = 0)
    {
        var dto = new BundleTareWeightRecordDto { Weight = 10m, UomId = 1, BundleId = 1, PackingMaterialId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateBundleTareWeightValidator_WhenValid_ShouldPass()
    {
        var result = new CreateBundleTareWeightCommandValidator().Validate(new CreateBundleTareWeightCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateBundleTareWeightValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateBundleTareWeightCommandValidator().Validate(new UpdateBundleTareWeightCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteBundleTareWeightValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteBundleTareWeightCommandValidator().Validate(new DeleteBundleTareWeightCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleTareWeightCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleTareWeightCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleTareWeightCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateBundleTareWeightCommand(null!, 1, 1, 1);
        var result = new CreateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleId = 0;
        var result = new CreateBundleTareWeightCommandValidator().Validate(new CreateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateBundleTareWeightCommandValidator().Validate(new CreateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleTareWeightCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateBundleTareWeightCommandValidator().Validate(new CreateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleTareWeightCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleTareWeightCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleTareWeightCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateBundleTareWeightCommand(null!, 1, 1, 1);
        var result = new UpdateBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateBundleTareWeightCommandValidator().Validate(new UpdateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleId = 0;
        var result = new UpdateBundleTareWeightCommandValidator().Validate(new UpdateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateBundleTareWeightCommandValidator().Validate(new UpdateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleTareWeightCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateBundleTareWeightCommandValidator().Validate(new UpdateBundleTareWeightCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteBundleTareWeightCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleTareWeightCommand(0, 1, 1, 1);
        var result = new DeleteBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleTareWeightCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleTareWeightCommand(1, 0, 1, 1);
        var result = new DeleteBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleTareWeightCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleTareWeightCommand(1, 1, 0, 1);
        var result = new DeleteBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleTareWeightCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleTareWeightCommand(1, 1, 1, 0);
        var result = new DeleteBundleTareWeightCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
