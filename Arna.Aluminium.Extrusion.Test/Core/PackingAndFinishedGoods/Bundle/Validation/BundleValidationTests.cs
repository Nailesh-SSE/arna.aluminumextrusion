using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Bundle.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.Bundle.Validation;

public class BundleValidationTests
{
    private static BundleRecordDto CreateValidDto(int id = 0)
    {
        var dto = new BundleRecordDto { BarcodeId = 1, PackingTypeId = 1, PackedOn = DateTime.UtcNow, ItemId = 1, GrossWeight = 10m, UomId = 1, CustomerId = 1, BundleNo = "TEST-BundleNo", ProductionBatchId = 1, Quantity = 10m, SalesOrderItemId = 1, StatusId = 1, IsActive = true, ProfileId = 1, PackingSpecificationId = 1, PackingOrderId = 1, PackedByUserId = 1, NetWeight = 10m, PackingOrderItemId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateBundleValidator_WhenValid_ShouldPass()
    {
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateBundleValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteBundleValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteBundleCommandValidator().Validate(new DeleteBundleCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateBundleRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateBundleRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateBundleRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateBundleRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateBundleRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateBundleRecordCommand(null!, 1, 1, 1);
        var result = new CreateBundleRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenBundleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleNo = "";
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenPackingOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingOrderId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ItemId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingTypeId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenNetWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.NetWeight = -1m;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenGrossWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.GrossWeight = -1m;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBundleRecordCommandValidator_WhenPackingOrderItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingOrderItemId = 0;
        var result = new CreateBundleRecordCommandValidator().Validate(new CreateBundleRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateBundleCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBundleCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateBundleCommand(null!, 1, 1, 1);
        var result = new UpdateBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenBundleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleNo = "";
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenPackingOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingOrderId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ItemId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingTypeId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenNetWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.NetWeight = -1m;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenGrossWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.GrossWeight = -1m;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBundleCommandValidator_WhenPackingOrderItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingOrderItemId = 0;
        var result = new UpdateBundleCommandValidator().Validate(new UpdateBundleCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteBundleCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleCommand(0, 1, 1, 1);
        var result = new DeleteBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleCommand(1, 0, 1, 1);
        var result = new DeleteBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleCommand(1, 1, 0, 1);
        var result = new DeleteBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBundleCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBundleCommand(1, 1, 1, 0);
        var result = new DeleteBundleCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
