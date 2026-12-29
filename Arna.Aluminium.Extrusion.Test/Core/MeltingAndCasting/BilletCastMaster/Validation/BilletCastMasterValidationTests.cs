using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.BilletCastMaster.Validation;

public class BilletCastMasterValidationTests
{
    private static BilletCastMasterRecordDto CreateValidDto(int id = 0)
    {
        var dto = new BilletCastMasterRecordDto { BilletCode = "TEST-BilletCode", StandardLengthMm = 10m, AlloyId = 1, DiameterMm = 10m, Description = "TEST-Description", IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateBilletCastMasterValidator_WhenValid_ShouldPass()
    {
        var result = new CreateBilletCastMasterCommandValidator().Validate(new CreateBilletCastMasterCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateBilletCastMasterValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateBilletCastMasterCommandValidator().Validate(new UpdateBilletCastMasterCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteBilletCastMasterValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteBilletCastMasterCommandValidator().Validate(new DeleteBilletCastMasterCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateBilletCastMasterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateBilletCastMasterCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBilletCastMasterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateBilletCastMasterCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBilletCastMasterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateBilletCastMasterCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBilletCastMasterCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateBilletCastMasterCommand(null!, 1, 1, 1);
        var result = new CreateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBilletCastMasterCommandValidator_WhenBilletCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BilletCode = "";
        var result = new CreateBilletCastMasterCommandValidator().Validate(new CreateBilletCastMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBilletCastMasterCommandValidator_WhenAlloyIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AlloyId = 0;
        var result = new CreateBilletCastMasterCommandValidator().Validate(new CreateBilletCastMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBilletCastMasterCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBilletCastMasterCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBilletCastMasterCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateBilletCastMasterCommand(null!, 1, 1, 1);
        var result = new UpdateBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateBilletCastMasterCommandValidator().Validate(new UpdateBilletCastMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenBilletCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BilletCode = "";
        var result = new UpdateBilletCastMasterCommandValidator().Validate(new UpdateBilletCastMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBilletCastMasterCommandValidator_WhenAlloyIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AlloyId = 0;
        var result = new UpdateBilletCastMasterCommandValidator().Validate(new UpdateBilletCastMasterCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteBilletCastMasterCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBilletCastMasterCommand(0, 1, 1, 1);
        var result = new DeleteBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBilletCastMasterCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBilletCastMasterCommand(1, 0, 1, 1);
        var result = new DeleteBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBilletCastMasterCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBilletCastMasterCommand(1, 1, 0, 1);
        var result = new DeleteBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBilletCastMasterCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBilletCastMasterCommand(1, 1, 1, 0);
        var result = new DeleteBilletCastMasterCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
