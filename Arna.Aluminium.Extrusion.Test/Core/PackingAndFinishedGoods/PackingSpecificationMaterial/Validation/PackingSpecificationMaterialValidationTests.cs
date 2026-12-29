using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Validation;

public class PackingSpecificationMaterialValidationTests
{
    private static PackingSpecificationMaterialRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingSpecificationMaterialRecordDto { IsMandatory = true, MaterialInstruction = "TEST-MaterialInstruction", UomId = 1, QuantityPerBundle = 10m, PackingSpecificationId = 1, PackingMaterialId = 1, SequenceNo = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingSpecificationMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(new CreatePackingSpecificationMaterialCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingSpecificationMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(new UpdatePackingSpecificationMaterialCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingSpecificationMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingSpecificationMaterialCommandValidator().Validate(new DeletePackingSpecificationMaterialCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationMaterialCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationMaterialCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationMaterialCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationMaterialCommand(null!, 1, 1, 1);
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenPackingSpecificationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingSpecificationId = 0;
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(new CreatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenPackingMaterialIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingMaterialId = 0;
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(new CreatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenQuantityPerBundleIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QuantityPerBundle = -1m;
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(new CreatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreatePackingSpecificationMaterialCommandValidator().Validate(new CreatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationMaterialCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationMaterialCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationMaterialCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationMaterialCommand(null!, 1, 1, 1);
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(new UpdatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenPackingSpecificationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingSpecificationId = 0;
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(new UpdatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenPackingMaterialIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingMaterialId = 0;
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(new UpdatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenQuantityPerBundleIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QuantityPerBundle = -1m;
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(new UpdatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdatePackingSpecificationMaterialCommandValidator().Validate(new UpdatePackingSpecificationMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingSpecificationMaterialCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationMaterialCommand(0, 1, 1, 1);
        var result = new DeletePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingSpecificationMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationMaterialCommand(1, 0, 1, 1);
        var result = new DeletePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingSpecificationMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationMaterialCommand(1, 1, 0, 1);
        var result = new DeletePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingSpecificationMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationMaterialCommand(1, 1, 1, 0);
        var result = new DeletePackingSpecificationMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
