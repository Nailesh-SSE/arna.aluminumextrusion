using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.ProductionBatchRawMaterial.Validation;

public class ProductionBatchRawMaterialValidationTests
{
    private static ProductionBatchRawMaterialRecordDto CreateValidDto(int id = 0)
    {
        var dto = new ProductionBatchRawMaterialRecordDto { RawMaterialLotId = 1, BilletHeatingChargeItemId = 1, MaterialIssueItemId = 1, UomId = 1, ConsumptionDateTime = DateTime.UtcNow, ProductionBatchId = 1, Quantity = 10m, ExtrusionRunItemId = 1, IsActive = true, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateProductionBatchRawMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateProductionBatchRawMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteProductionBatchRawMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteProductionBatchRawMaterialCommandValidator().Validate(new DeleteProductionBatchRawMaterialCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateProductionBatchRawMaterialCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateProductionBatchRawMaterialCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateProductionBatchRawMaterialCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateProductionBatchRawMaterialCommand(null!, 1, 1, 1);
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenRawMaterialLotIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RawMaterialLotId = 0;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenMaterialIssueItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MaterialIssueItemId = 0;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateProductionBatchRawMaterialCommandValidator_WhenExtrusionRunItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ExtrusionRunItemId = 0;
        var result = new CreateProductionBatchRawMaterialCommandValidator().Validate(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateProductionBatchRawMaterialCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateProductionBatchRawMaterialCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateProductionBatchRawMaterialCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateProductionBatchRawMaterialCommand(null!, 1, 1, 1);
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenRawMaterialLotIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RawMaterialLotId = 0;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenMaterialIssueItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MaterialIssueItemId = 0;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateProductionBatchRawMaterialCommandValidator_WhenExtrusionRunItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ExtrusionRunItemId = 0;
        var result = new UpdateProductionBatchRawMaterialCommandValidator().Validate(new UpdateProductionBatchRawMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteProductionBatchRawMaterialCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteProductionBatchRawMaterialCommand(0, 1, 1, 1);
        var result = new DeleteProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteProductionBatchRawMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteProductionBatchRawMaterialCommand(1, 0, 1, 1);
        var result = new DeleteProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteProductionBatchRawMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteProductionBatchRawMaterialCommand(1, 1, 0, 1);
        var result = new DeleteProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteProductionBatchRawMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteProductionBatchRawMaterialCommand(1, 1, 1, 0);
        var result = new DeleteProductionBatchRawMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
