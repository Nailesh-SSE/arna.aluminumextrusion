using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingObservation.Validation;

public class MeltingObservationValidationTests
{
    private static MeltingObservationRecordDto CreateValidDto(int id = 0)
    {
        var dto = new MeltingObservationRecordDto { UomId = 1, ObservationValue = "TEST-ObservationValue", ObservedByUserId = 1, ObservationCode = "TEST-ObservationCode", ObservedAt = DateTime.UtcNow, MeltingBatchId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateMeltingObservationValidator_WhenValid_ShouldPass()
    {
        var result = new CreateMeltingObservationCommandValidator().Validate(new CreateMeltingObservationCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingObservationValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateMeltingObservationCommandValidator().Validate(new UpdateMeltingObservationCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingObservationValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteMeltingObservationCommandValidator().Validate(new DeleteMeltingObservationCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingObservationCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingObservationCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingObservationCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateMeltingObservationCommand(null!, 1, 1, 1);
        var result = new CreateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeltingBatchId = 0;
        var result = new CreateMeltingObservationCommandValidator().Validate(new CreateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenObservationCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ObservationCode = "";
        var result = new CreateMeltingObservationCommandValidator().Validate(new CreateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingObservationCommandValidator_WhenObservedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ObservedByUserId = 0;
        var result = new CreateMeltingObservationCommandValidator().Validate(new CreateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingObservationCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingObservationCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingObservationCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateMeltingObservationCommand(null!, 1, 1, 1);
        var result = new UpdateMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateMeltingObservationCommandValidator().Validate(new UpdateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeltingBatchId = 0;
        var result = new UpdateMeltingObservationCommandValidator().Validate(new UpdateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenObservationCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ObservationCode = "";
        var result = new UpdateMeltingObservationCommandValidator().Validate(new UpdateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingObservationCommandValidator_WhenObservedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ObservedByUserId = 0;
        var result = new UpdateMeltingObservationCommandValidator().Validate(new UpdateMeltingObservationCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingObservationCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingObservationCommand(0, 1, 1, 1);
        var result = new DeleteMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingObservationCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingObservationCommand(1, 0, 1, 1);
        var result = new DeleteMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingObservationCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingObservationCommand(1, 1, 0, 1);
        var result = new DeleteMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingObservationCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingObservationCommand(1, 1, 1, 0);
        var result = new DeleteMeltingObservationCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
