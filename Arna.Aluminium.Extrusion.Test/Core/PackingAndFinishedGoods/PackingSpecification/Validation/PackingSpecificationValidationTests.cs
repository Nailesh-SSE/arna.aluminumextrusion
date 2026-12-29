using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingSpecification.Validation;

public class PackingSpecificationValidationTests
{
    private static PackingSpecificationRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingSpecificationRecordDto { PackingSpecificationName = "TEST-PackingSpecificationName", SpecialInstruction = "TEST-SpecialInstruction", EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), LabelRequired = true, BundleQuantityUomId = 1, LabelInstruction = "TEST-LabelInstruction", CustomerId = 1, EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow), ItemId = 1, StatusId = 1, IsActive = true, ProfileId = 1, PackingSpecificationCode = "TEST-PackingSpecificationCode", PackingTypeId = 1, PackingBasis = "TEST-PackingBasis", IsDefault = true, BundleQuantity = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingSpecificationValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingSpecificationValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingSpecificationValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingSpecificationCommandValidator().Validate(new DeletePackingSpecificationCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingSpecificationCommand(null!, 1, 1, 1);
        var result = new CreatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenPackingSpecificationCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingSpecificationCode = "";
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenPackingSpecificationNameIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingSpecificationName = "";
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingTypeId = 0;
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenPackingBasisIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PackingBasis = "";
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenBundleQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleQuantity = -1m;
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenBundleQuantityUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleQuantityUomId = 0;
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingSpecificationCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreatePackingSpecificationCommandValidator().Validate(new CreatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingSpecificationCommand(null!, 1, 1, 1);
        var result = new UpdatePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenPackingSpecificationCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingSpecificationCode = "";
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenPackingSpecificationNameIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingSpecificationName = "";
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenPackingTypeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingTypeId = 0;
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenPackingBasisIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PackingBasis = "";
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenBundleQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleQuantity = -1m;
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenBundleQuantityUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleQuantityUomId = 0;
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingSpecificationCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdatePackingSpecificationCommandValidator().Validate(new UpdatePackingSpecificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingSpecificationCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationCommand(0, 1, 1, 1);
        var result = new DeletePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingSpecificationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationCommand(1, 0, 1, 1);
        var result = new DeletePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingSpecificationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationCommand(1, 1, 0, 1);
        var result = new DeletePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingSpecificationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingSpecificationCommand(1, 1, 1, 0);
        var result = new DeletePackingSpecificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
