using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingOrder.Validation;

public class PackingOrderValidationTests
{
    private static PackingOrderRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingOrderRecordDto { IsActive = true, RequestKey = Guid.NewGuid(), StatusId = 1, PlannedDate = DateOnly.FromDateTime(DateTime.UtcNow), SalesOrderId = 1, ProductionOrderId = 1, PackingOrderNo = "TEST-PackingOrderNo" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingOrderValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingOrderRecordCommandValidator().Validate(new CreatePackingOrderRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingOrderValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingOrderCommandValidator().Validate(new UpdatePackingOrderCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingOrderValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingOrderCommandValidator().Validate(new DeletePackingOrderCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingOrderRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingOrderRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingOrderRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingOrderRecordCommand(null!, 1, 1, 1);
        var result = new CreatePackingOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenPackingOrderNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingOrderNo = "";
        var result = new CreatePackingOrderRecordCommandValidator().Validate(new CreatePackingOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenProductionOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionOrderId = 0;
        var result = new CreatePackingOrderRecordCommandValidator().Validate(new CreatePackingOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreatePackingOrderRecordCommandValidator().Validate(new CreatePackingOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingOrderCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingOrderCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingOrderCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingOrderCommand(null!, 1, 1, 1);
        var result = new UpdatePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingOrderCommandValidator().Validate(new UpdatePackingOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenPackingOrderNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingOrderNo = "";
        var result = new UpdatePackingOrderCommandValidator().Validate(new UpdatePackingOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenProductionOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionOrderId = 0;
        var result = new UpdatePackingOrderCommandValidator().Validate(new UpdatePackingOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdatePackingOrderCommandValidator().Validate(new UpdatePackingOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingOrderCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderCommand(0, 1, 1, 1);
        var result = new DeletePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingOrderCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderCommand(1, 0, 1, 1);
        var result = new DeletePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingOrderCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderCommand(1, 1, 0, 1);
        var result = new DeletePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingOrderCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderCommand(1, 1, 1, 0);
        var result = new DeletePackingOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
