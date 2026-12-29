using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingTypeMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingTypeMaterial.Validation;

public class PackingTypeMaterialValidationTests
{
    private static PackingTypeMaterialRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingTypeMaterialRecordDto { IsMandatory = true, UomId = 1, StandardQuantity = 10m, SequenceNo = 1, PackingMaterialId = 1, PackingTypeId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingTypeMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(new CreatePackingTypeMaterialCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingTypeMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(new UpdatePackingTypeMaterialCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingTypeMaterialValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingTypeMaterialCommandValidator().Validate(new DeletePackingTypeMaterialCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingTypeMaterialCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingTypeMaterialCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingTypeMaterialCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingTypeMaterialCommand(null!, 1, 1, 1);
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingTypeId = 0;
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(new CreatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenPackingMaterialIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingMaterialId = 0;
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(new CreatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingTypeMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreatePackingTypeMaterialCommandValidator().Validate(new CreatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingTypeMaterialCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingTypeMaterialCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingTypeMaterialCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingTypeMaterialCommand(null!, 1, 1, 1);
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(new UpdatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingTypeId = 0;
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(new UpdatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenPackingMaterialIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingMaterialId = 0;
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(new UpdatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingTypeMaterialCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdatePackingTypeMaterialCommandValidator().Validate(new UpdatePackingTypeMaterialCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingTypeMaterialCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingTypeMaterialCommand(0, 1, 1, 1);
        var result = new DeletePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingTypeMaterialCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingTypeMaterialCommand(1, 0, 1, 1);
        var result = new DeletePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingTypeMaterialCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingTypeMaterialCommand(1, 1, 0, 1);
        var result = new DeletePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingTypeMaterialCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingTypeMaterialCommand(1, 1, 1, 0);
        var result = new DeletePackingTypeMaterialCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
