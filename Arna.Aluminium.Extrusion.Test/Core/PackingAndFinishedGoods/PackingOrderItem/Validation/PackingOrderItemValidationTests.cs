using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingOrderItem.Validation;

public class PackingOrderItemValidationTests
{
    private static PackingOrderItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingOrderItemRecordDto { RequiredLengthMm = 10m, ItemId = 1, UomId = 1, CustomerSpecification = "TEST-CustomerSpecification", ProductionBatchId = 1, LineNo = 1, StatusId = 1, QualityReleaseId = 1, PackingSpecificationId = 1, SourceWIPBatchId = 1, PackingTypeId = 1, PackingOrderId = 1, IsActive = true, RequiredQuantity = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingOrderItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingOrderItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingOrderItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingOrderItemCommandValidator().Validate(new DeletePackingOrderItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingOrderItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingOrderItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingOrderItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingOrderItemCommand(null!, 1, 1, 1);
        var result = new CreatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenPackingOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingOrderId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ItemId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingTypeId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenRequiredQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RequiredQuantity = -1m;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenQualityReleaseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityReleaseId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingOrderItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreatePackingOrderItemCommandValidator().Validate(new CreatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingOrderItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingOrderItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingOrderItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingOrderItemCommand(null!, 1, 1, 1);
        var result = new UpdatePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenPackingOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingOrderId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ItemId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingTypeId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenRequiredQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RequiredQuantity = -1m;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenQualityReleaseIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityReleaseId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingOrderItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdatePackingOrderItemCommandValidator().Validate(new UpdatePackingOrderItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingOrderItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderItemCommand(0, 1, 1, 1);
        var result = new DeletePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingOrderItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderItemCommand(1, 0, 1, 1);
        var result = new DeletePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingOrderItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderItemCommand(1, 1, 0, 1);
        var result = new DeletePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingOrderItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingOrderItemCommand(1, 1, 1, 0);
        var result = new DeletePackingOrderItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
