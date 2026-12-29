using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingRejection.Validation;

public class CastingRejectionValidationTests
{
    private static CastingRejectionRecordDto CreateValidDto(int id = 0)
    {
        var dto = new CastingRejectionRecordDto { RejectionDate = DateTime.UtcNow, ReasonCodeId = 1, RejectionWeight = 10m, IsActive = true, CastingBatchId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateCastingRejectionValidator_WhenValid_ShouldPass()
    {
        var result = new CreateCastingRejectionCommandValidator().Validate(new CreateCastingRejectionCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateCastingRejectionValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateCastingRejectionCommandValidator().Validate(new UpdateCastingRejectionCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteCastingRejectionValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteCastingRejectionCommandValidator().Validate(new DeleteCastingRejectionCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingRejectionCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingRejectionCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingRejectionCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateCastingRejectionCommand(null!, 1, 1, 1);
        var result = new CreateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenCastingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.CastingBatchId = 0;
        var result = new CreateCastingRejectionCommandValidator().Validate(new CreateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenReasonCodeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReasonCodeId = 0;
        var result = new CreateCastingRejectionCommandValidator().Validate(new CreateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingRejectionCommandValidator_WhenRejectionWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RejectionWeight = -1m;
        var result = new CreateCastingRejectionCommandValidator().Validate(new CreateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingRejectionCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingRejectionCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingRejectionCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateCastingRejectionCommand(null!, 1, 1, 1);
        var result = new UpdateCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateCastingRejectionCommandValidator().Validate(new UpdateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenCastingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.CastingBatchId = 0;
        var result = new UpdateCastingRejectionCommandValidator().Validate(new UpdateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenReasonCodeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReasonCodeId = 0;
        var result = new UpdateCastingRejectionCommandValidator().Validate(new UpdateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingRejectionCommandValidator_WhenRejectionWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RejectionWeight = -1m;
        var result = new UpdateCastingRejectionCommandValidator().Validate(new UpdateCastingRejectionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteCastingRejectionCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingRejectionCommand(0, 1, 1, 1);
        var result = new DeleteCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingRejectionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingRejectionCommand(1, 0, 1, 1);
        var result = new DeleteCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingRejectionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingRejectionCommand(1, 1, 0, 1);
        var result = new DeleteCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingRejectionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingRejectionCommand(1, 1, 1, 0);
        var result = new DeleteCastingRejectionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
