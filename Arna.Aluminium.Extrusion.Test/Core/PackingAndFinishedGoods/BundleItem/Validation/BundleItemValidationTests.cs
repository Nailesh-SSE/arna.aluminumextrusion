using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.BundleItem.Validation;

public class BundleItemValidationTests
{
    private static BundleItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new BundleItemRecordDto { QualityStatusId = 1, Weight = 10m, SourceWIPBatchId = 1, LengthMm = 10m, BundleId = 1, IsActive = true, PieceNo = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateBundleItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreateBundleItemCommandValidator().Validate(new CreateBundleItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateBundleItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateBundleItemCommandValidator().Validate(new UpdateBundleItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteBundleItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteBundleItemCommandValidator().Validate(new DeleteBundleItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateBundleItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateBundleItemCommand(null!, 1, 1, 1);
        var result = new CreateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleItemCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleId = 0;
        var result = new CreateBundleItemCommandValidator().Validate(new CreateBundleItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreateBundleItemCommandValidator().Validate(new CreateBundleItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateBundleItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateBundleItemCommand(null!, 1, 1, 1);
        var result = new UpdateBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateBundleItemCommandValidator().Validate(new UpdateBundleItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleItemCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleId = 0;
        var result = new UpdateBundleItemCommandValidator().Validate(new UpdateBundleItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdateBundleItemCommandValidator().Validate(new UpdateBundleItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteBundleItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleItemCommand(0, 1, 1, 1);
        var result = new DeleteBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleItemCommand(1, 0, 1, 1);
        var result = new DeleteBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleItemCommand(1, 1, 0, 1);
        var result = new DeleteBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleItemCommand(1, 1, 1, 0);
        var result = new DeleteBundleItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
