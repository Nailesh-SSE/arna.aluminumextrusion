using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Validation;

public class FinishedGoodsReceiptItemValidationTests
{
    private static FinishedGoodsReceiptItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new FinishedGoodsReceiptItemRecordDto { Weight = 10m, UomId = 1, FinishedGoodsReceiptId = 1, QualityReleaseId = 1, Quantity = 10m, BundleId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateFinishedGoodsReceiptItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateFinishedGoodsReceiptItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteFinishedGoodsReceiptItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteFinishedGoodsReceiptItemCommandValidator().Validate(new DeleteFinishedGoodsReceiptItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptItemCommand(null!, 1, 1, 1);
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenFinishedGoodsReceiptIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.FinishedGoodsReceiptId = 0;
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleId = 0;
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptItemCommandValidator_WhenQualityReleaseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityReleaseId = 0;
        var result = new CreateFinishedGoodsReceiptItemCommandValidator().Validate(new CreateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptItemCommand(null!, 1, 1, 1);
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenFinishedGoodsReceiptIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.FinishedGoodsReceiptId = 0;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleId = 0;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptItemCommandValidator_WhenQualityReleaseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityReleaseId = 0;
        var result = new UpdateFinishedGoodsReceiptItemCommandValidator().Validate(new UpdateFinishedGoodsReceiptItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteFinishedGoodsReceiptItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptItemCommand(0, 1, 1, 1);
        var result = new DeleteFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsReceiptItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptItemCommand(1, 0, 1, 1);
        var result = new DeleteFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsReceiptItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptItemCommand(1, 1, 0, 1);
        var result = new DeleteFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsReceiptItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptItemCommand(1, 1, 1, 0);
        var result = new DeleteFinishedGoodsReceiptItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
