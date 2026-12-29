using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Validation;

public class FinishedGoodsReceiptValidationTests
{
    private static FinishedGoodsReceiptRecordDto CreateValidDto(int id = 0)
    {
        var dto = new FinishedGoodsReceiptRecordDto { WarehouseId = 1, ReceiptByUserId = 1, StatusId = 1, ReceiptNo = "TEST-ReceiptNo", ReceiptDateTime = DateTime.UtcNow, WarehouseLocationId = 1, IsActive = true, ProductionOrderId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateFinishedGoodsReceiptValidator_WhenValid_ShouldPass()
    {
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateFinishedGoodsReceiptValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteFinishedGoodsReceiptValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteFinishedGoodsReceiptCommandValidator().Validate(new DeleteFinishedGoodsReceiptCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateFinishedGoodsReceiptRecordCommand(null!, 1, 1, 1);
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenReceiptNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReceiptNo = "";
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(new CreateFinishedGoodsReceiptRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenProductionOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionOrderId = 0;
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(new CreateFinishedGoodsReceiptRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenWarehouseLocationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WarehouseLocationId = 0;
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(new CreateFinishedGoodsReceiptRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(new CreateFinishedGoodsReceiptRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateFinishedGoodsReceiptRecordCommandValidator_WhenWarehouseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WarehouseId = 0;
        var result = new CreateFinishedGoodsReceiptRecordCommandValidator().Validate(new CreateFinishedGoodsReceiptRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateFinishedGoodsReceiptCommand(null!, 1, 1, 1);
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenReceiptNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReceiptNo = "";
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenProductionOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionOrderId = 0;
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenWarehouseLocationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WarehouseLocationId = 0;
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateFinishedGoodsReceiptCommandValidator_WhenWarehouseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WarehouseId = 0;
        var result = new UpdateFinishedGoodsReceiptCommandValidator().Validate(new UpdateFinishedGoodsReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteFinishedGoodsReceiptCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptCommand(0, 1, 1, 1);
        var result = new DeleteFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsReceiptCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptCommand(1, 0, 1, 1);
        var result = new DeleteFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsReceiptCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptCommand(1, 1, 0, 1);
        var result = new DeleteFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteFinishedGoodsReceiptCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteFinishedGoodsReceiptCommand(1, 1, 1, 0);
        var result = new DeleteFinishedGoodsReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
