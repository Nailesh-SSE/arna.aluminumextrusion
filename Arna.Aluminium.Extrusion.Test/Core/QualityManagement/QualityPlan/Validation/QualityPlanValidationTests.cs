using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlan.Validation;

public class QualityPlanValidationTests
{
    private static QualityPlanRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityPlanRecordDto { QualityPlanCode = "TEST-QualityPlanCode", VersionNo = 1, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), StatusId = 1, CustomerId = 1, EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow), IsActive = true, ProfileId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityPlanValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityPlanRecordCommandValidator().Validate(new CreateQualityPlanRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityPlanValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityPlanCommandValidator().Validate(new UpdateQualityPlanCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityPlanValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityPlanCommandValidator().Validate(new DeleteQualityPlanCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityPlanRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityPlanRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityPlanRecordCommand(null!, 1, 1, 1);
        var result = new CreateQualityPlanRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanRecordCommandValidator_WhenQualityPlanCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityPlanCode = "";
        var result = new CreateQualityPlanRecordCommandValidator().Validate(new CreateQualityPlanRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityPlanRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateQualityPlanRecordCommandValidator().Validate(new CreateQualityPlanRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityPlanCommand(null!, 1, 1, 1);
        var result = new UpdateQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityPlanCommandValidator().Validate(new UpdateQualityPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenQualityPlanCodeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityPlanCode = "";
        var result = new UpdateQualityPlanCommandValidator().Validate(new UpdateQualityPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityPlanCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateQualityPlanCommandValidator().Validate(new UpdateQualityPlanCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityPlanCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCommand(0, 1, 1, 1);
        var result = new DeleteQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCommand(1, 0, 1, 1);
        var result = new DeleteQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCommand(1, 1, 0, 1);
        var result = new DeleteQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityPlanCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityPlanCommand(1, 1, 1, 0);
        var result = new DeleteQualityPlanCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
