using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.ScrapRecovery.Validation;

public class ScrapRecoveryValidationTests
{
    private static ScrapRecoveryRecordDto CreateValidDto(int id = 0)
    {
        var dto = new ScrapRecoveryRecordDto { RecoveryDateTime = DateTime.UtcNow, WarehouseLocationId = 1, RecoveryNo = "TEST-RecoveryNo", UomId = 1, RecoveryQuantity = 10m, ProductionRejectionId = 1, DestinationItemId = 1, RecoveredByUserId = 1, WIPBatchId = 1, RecoveryWeight = 10m, StatusId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateScrapRecoveryValidator_WhenValid_ShouldPass()
    {
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateScrapRecoveryValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteScrapRecoveryValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteScrapRecoveryCommandValidator().Validate(new DeleteScrapRecoveryCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateScrapRecoveryCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateScrapRecoveryCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateScrapRecoveryCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateScrapRecoveryCommand(null!, 1, 1, 1);
        var result = new CreateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenProductionRejectionIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionRejectionId = 0;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenDestinationItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.DestinationItemId = 0;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenRecoveryNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RecoveryNo = "";
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenRecoveryQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RecoveryQuantity = -1m;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenRecoveryWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RecoveryWeight = -1m;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenWarehouseLocationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WarehouseLocationId = 0;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenRecoveredByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RecoveredByUserId = 0;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateScrapRecoveryCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateScrapRecoveryCommandValidator().Validate(new CreateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateScrapRecoveryCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateScrapRecoveryCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateScrapRecoveryCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateScrapRecoveryCommand(null!, 1, 1, 1);
        var result = new UpdateScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenProductionRejectionIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionRejectionId = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenDestinationItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.DestinationItemId = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenRecoveryNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RecoveryNo = "";
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenRecoveryQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RecoveryQuantity = -1m;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenRecoveryWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RecoveryWeight = -1m;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenWarehouseLocationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WarehouseLocationId = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenRecoveredByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RecoveredByUserId = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateScrapRecoveryCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateScrapRecoveryCommandValidator().Validate(new UpdateScrapRecoveryCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteScrapRecoveryCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteScrapRecoveryCommand(0, 1, 1, 1);
        var result = new DeleteScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteScrapRecoveryCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteScrapRecoveryCommand(1, 0, 1, 1);
        var result = new DeleteScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteScrapRecoveryCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteScrapRecoveryCommand(1, 1, 0, 1);
        var result = new DeleteScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteScrapRecoveryCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteScrapRecoveryCommand(1, 1, 1, 0);
        var result = new DeleteScrapRecoveryCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
