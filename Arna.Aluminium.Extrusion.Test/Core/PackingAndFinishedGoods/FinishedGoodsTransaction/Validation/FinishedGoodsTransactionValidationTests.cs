using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Validation;

public class FinishedGoodsTransactionValidationTests
{
    private static FinishedGoodsTransactionRecordDto CreateValidDto(int id = 0)
    {
        var dto = new FinishedGoodsTransactionRecordDto { WarehouseId = 1, TransactionType = "TEST-TransactionType", UomId = 1, ReversalOfTransactionId = 1, BundleId = 1, TransactionDate = DateTime.UtcNow, Quantity = 10m, RequestKey = Guid.NewGuid(), IsActive = true, FromLocationId = 1, PerformedByUserId = 1, ToLocationId = 1, FinishedGoodsReceiptItemId = 1, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateFinishedGoodsTransactionValidator_WhenValid_ShouldPass()
    {
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateFinishedGoodsTransactionValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteFinishedGoodsTransactionValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteFinishedGoodsTransactionCommandValidator().Validate(new DeleteFinishedGoodsTransactionCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsTransactionCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsTransactionCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsTransactionCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsTransactionCommand(null!, 1, 1, 1);
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleId = 0;
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenTransactionTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TransactionType = "";
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PerformedByUserId = 0;
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsTransactionCommandValidator_WhenWarehouseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WarehouseId = 0;
        var result = new CreateFinishedGoodsTransactionCommandValidator().Validate(new CreateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsTransactionCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsTransactionCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsTransactionCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsTransactionCommand(null!, 1, 1, 1);
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleId = 0;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenTransactionTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TransactionType = "";
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PerformedByUserId = 0;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsTransactionCommandValidator_WhenWarehouseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WarehouseId = 0;
        var result = new UpdateFinishedGoodsTransactionCommandValidator().Validate(new UpdateFinishedGoodsTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteFinishedGoodsTransactionCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsTransactionCommand(0, 1, 1, 1);
        var result = new DeleteFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsTransactionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsTransactionCommand(1, 0, 1, 1);
        var result = new DeleteFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsTransactionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsTransactionCommand(1, 1, 0, 1);
        var result = new DeleteFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsTransactionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsTransactionCommand(1, 1, 1, 0);
        var result = new DeleteFinishedGoodsTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
