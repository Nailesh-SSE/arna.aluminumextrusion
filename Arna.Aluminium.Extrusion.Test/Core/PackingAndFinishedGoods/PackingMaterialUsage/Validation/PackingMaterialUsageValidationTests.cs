using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingMaterialUsage.Validation;

public class PackingMaterialUsageValidationTests
{
    private static PackingMaterialUsageRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingMaterialUsageRecordDto { IsActive = true, UomId = 1, StockBalanceId = 1, BundleId = 1, PackingMaterialId = 1, Quantity = 10m, RequestKey = Guid.NewGuid(), ReversalOfUsageId = 1, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingMaterialUsageValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(new CreatePackingMaterialUsageCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingMaterialUsageValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingMaterialUsageValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingMaterialUsageCommandValidator().Validate(new DeletePackingMaterialUsageCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingMaterialUsageCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingMaterialUsageCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingMaterialUsageCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingMaterialUsageCommand(null!, 1, 1, 1);
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleId = 0;
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(new CreatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenPackingMaterialIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingMaterialId = 0;
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(new CreatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenStockBalanceIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StockBalanceId = 0;
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(new CreatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(new CreatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingMaterialUsageCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreatePackingMaterialUsageCommandValidator().Validate(new CreatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingMaterialUsageCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingMaterialUsageCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingMaterialUsageCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingMaterialUsageCommand(null!, 1, 1, 1);
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleId = 0;
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenPackingMaterialIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingMaterialId = 0;
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenStockBalanceIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StockBalanceId = 0;
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingMaterialUsageCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdatePackingMaterialUsageCommandValidator().Validate(new UpdatePackingMaterialUsageCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingMaterialUsageCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingMaterialUsageCommand(0, 1, 1, 1);
        var result = new DeletePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingMaterialUsageCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingMaterialUsageCommand(1, 0, 1, 1);
        var result = new DeletePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingMaterialUsageCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingMaterialUsageCommand(1, 1, 0, 1);
        var result = new DeletePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingMaterialUsageCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingMaterialUsageCommand(1, 1, 1, 0);
        var result = new DeletePackingMaterialUsageCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
