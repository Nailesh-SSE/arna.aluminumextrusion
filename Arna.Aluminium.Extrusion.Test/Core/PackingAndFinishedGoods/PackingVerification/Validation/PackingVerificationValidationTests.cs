using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingVerification.Validation;

public class PackingVerificationValidationTests
{
    private static PackingVerificationRecordDto CreateValidDto(int id = 0)
    {
        var dto = new PackingVerificationRecordDto { VerifiedOn = DateTime.UtcNow, VerifiedByUserId = 1, VerifiedQuantity = 10m, BundleId = 1, VerifiedWeight = 10m, IsActive = true, ResultStatus = "TEST-ResultStatus" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreatePackingVerificationValidator_WhenValid_ShouldPass()
    {
        var result = new CreatePackingVerificationCommandValidator().Validate(new CreatePackingVerificationCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdatePackingVerificationValidator_WhenValid_ShouldPass()
    {
        var result = new UpdatePackingVerificationCommandValidator().Validate(new UpdatePackingVerificationCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeletePackingVerificationValidator_WhenValid_ShouldPass()
    {
        var result = new DeletePackingVerificationCommandValidator().Validate(new DeletePackingVerificationCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingVerificationCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingVerificationCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreatePackingVerificationCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreatePackingVerificationCommand(null!, 1, 1, 1);
        var result = new CreatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BundleId = 0;
        var result = new CreatePackingVerificationCommandValidator().Validate(new CreatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenVerifiedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.VerifiedByUserId = 0;
        var result = new CreatePackingVerificationCommandValidator().Validate(new CreatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreatePackingVerificationCommandValidator_WhenResultStatusIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ResultStatus = "";
        var result = new CreatePackingVerificationCommandValidator().Validate(new CreatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingVerificationCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingVerificationCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdatePackingVerificationCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdatePackingVerificationCommand(null!, 1, 1, 1);
        var result = new UpdatePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdatePackingVerificationCommandValidator().Validate(new UpdatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenBundleIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BundleId = 0;
        var result = new UpdatePackingVerificationCommandValidator().Validate(new UpdatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenVerifiedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.VerifiedByUserId = 0;
        var result = new UpdatePackingVerificationCommandValidator().Validate(new UpdatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdatePackingVerificationCommandValidator_WhenResultStatusIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ResultStatus = "";
        var result = new UpdatePackingVerificationCommandValidator().Validate(new UpdatePackingVerificationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeletePackingVerificationCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingVerificationCommand(0, 1, 1, 1);
        var result = new DeletePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingVerificationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingVerificationCommand(1, 0, 1, 1);
        var result = new DeletePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingVerificationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingVerificationCommand(1, 1, 0, 1);
        var result = new DeletePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeletePackingVerificationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeletePackingVerificationCommand(1, 1, 1, 0);
        var result = new DeletePackingVerificationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
