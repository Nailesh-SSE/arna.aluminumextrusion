using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPBatch.Validation;

public class WIPBatchValidationTests
{
    private static WIPBatchRecordDto CreateValidDto(int id = 0)
    {
        var dto = new WIPBatchRecordDto { StatusId = 1, WarehouseLocationId = 1, ProductionOperationId = 1, UomId = 1, ProductionBatchId = 1, Quantity = 10m, ProcessId = 1, IsActive = true, ProductionOutputId = 1, BarcodeId = 1, ReceivedDateTime = DateTime.UtcNow, ClosedDateTime = DateTime.UtcNow, Weight = 10m, WIPBatchNo = "TEST-WIPBatchNo" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateWIPBatchValidator_WhenValid_ShouldPass()
    {
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateWIPBatchValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteWIPBatchValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteWIPBatchCommandValidator().Validate(new DeleteWIPBatchCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateWIPBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPBatchCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPBatchCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPBatchCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateWIPBatchCommand(null!, 1, 1, 1);
        var result = new CreateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProcessId = 0;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenWIPBatchNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WIPBatchNo = "";
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPBatchCommandValidator_WhenProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionOperationId = 0;
        var result = new CreateWIPBatchCommandValidator().Validate(new CreateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPBatchCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPBatchCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPBatchCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateWIPBatchCommand(null!, 1, 1, 1);
        var result = new UpdateWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProcessId = 0;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenWIPBatchNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WIPBatchNo = "";
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPBatchCommandValidator_WhenProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionOperationId = 0;
        var result = new UpdateWIPBatchCommandValidator().Validate(new UpdateWIPBatchCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteWIPBatchCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPBatchCommand(0, 1, 1, 1);
        var result = new DeleteWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPBatchCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPBatchCommand(1, 0, 1, 1);
        var result = new DeleteWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPBatchCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPBatchCommand(1, 1, 0, 1);
        var result = new DeleteWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPBatchCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPBatchCommand(1, 1, 1, 0);
        var result = new DeleteWIPBatchCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
