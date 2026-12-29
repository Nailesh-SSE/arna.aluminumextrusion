using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ReworkResult.Validation;

public class ReworkResultValidationTests
{
    private static ReworkResultRecordDto CreateValidDto(int id = 0)
    {
        var dto = new ReworkResultRecordDto { IsActive = true, GoodWeight = 10m, OutputWIPBatchId = 1, ReworkOrderId = 1, GoodQuantity = 10m, CompletedByUserId = 1, CompletionDate = DateTime.UtcNow, ProductionRejectionId = 1, RejectedWeight = 10m, RejectedQuantity = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateReworkResultValidator_WhenValid_ShouldPass()
    {
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateReworkResultValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteReworkResultValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteReworkResultCommandValidator().Validate(new DeleteReworkResultCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateReworkResultCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateReworkResultCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateReworkResultCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateReworkResultCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateReworkResultCommand(null!, 1, 1, 1);
        var result = new CreateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenReworkOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReworkOrderId = 0;
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenGoodQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.GoodQuantity = -1m;
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenRejectedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RejectedQuantity = -1m;
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenCompletedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.CompletedByUserId = 0;
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenGoodWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.GoodWeight = -1m;
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkResultCommandValidator_WhenRejectedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RejectedWeight = -1m;
        var result = new CreateReworkResultCommandValidator().Validate(new CreateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateReworkResultCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateReworkResultCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateReworkResultCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateReworkResultCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateReworkResultCommand(null!, 1, 1, 1);
        var result = new UpdateReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenReworkOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReworkOrderId = 0;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenGoodQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.GoodQuantity = -1m;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenRejectedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RejectedQuantity = -1m;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenCompletedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.CompletedByUserId = 0;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenGoodWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.GoodWeight = -1m;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkResultCommandValidator_WhenRejectedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RejectedWeight = -1m;
        var result = new UpdateReworkResultCommandValidator().Validate(new UpdateReworkResultCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteReworkResultCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkResultCommand(0, 1, 1, 1);
        var result = new DeleteReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteReworkResultCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkResultCommand(1, 0, 1, 1);
        var result = new DeleteReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteReworkResultCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkResultCommand(1, 1, 0, 1);
        var result = new DeleteReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteReworkResultCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkResultCommand(1, 1, 1, 0);
        var result = new DeleteReworkResultCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
