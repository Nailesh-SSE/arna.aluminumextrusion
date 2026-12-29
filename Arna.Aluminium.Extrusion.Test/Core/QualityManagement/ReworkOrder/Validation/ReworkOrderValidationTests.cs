using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ReworkOrder.Validation;

public class ReworkOrderValidationTests
{
    private static ReworkOrderRecordDto CreateValidDto(int id = 0)
    {
        var dto = new ReworkOrderRecordDto { PlannedWeight = 10m, IsActive = true, UomId = 1, ReworkNo = "TEST-ReworkNo", SourceWIPBatchId = 1, ProductionBatchId = 1, PlannedQuantity = 10m, StatusId = 1, NonConformanceId = 1, PlannedByUserId = 1, ReworkProcessId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateReworkOrderValidator_WhenValid_ShouldPass()
    {
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateReworkOrderValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteReworkOrderValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteReworkOrderCommandValidator().Validate(new DeleteReworkOrderCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateReworkOrderRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateReworkOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateReworkOrderRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateReworkOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateReworkOrderRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateReworkOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateReworkOrderRecordCommand(null!, 1, 1, 1);
        var result = new CreateReworkOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenReworkNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReworkNo = "";
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenNonConformanceIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.NonConformanceId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenReworkProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReworkProcessId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenPlannedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PlannedQuantity = -1m;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenPlannedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PlannedByUserId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateReworkOrderRecordCommandValidator_WhenPlannedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PlannedWeight = -1m;
        var result = new CreateReworkOrderRecordCommandValidator().Validate(new CreateReworkOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateReworkOrderCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateReworkOrderCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateReworkOrderCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateReworkOrderCommand(null!, 1, 1, 1);
        var result = new UpdateReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenReworkNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReworkNo = "";
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenNonConformanceIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.NonConformanceId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenReworkProcessIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReworkProcessId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenPlannedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PlannedQuantity = -1m;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenPlannedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PlannedByUserId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateReworkOrderCommandValidator_WhenPlannedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PlannedWeight = -1m;
        var result = new UpdateReworkOrderCommandValidator().Validate(new UpdateReworkOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteReworkOrderCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkOrderCommand(0, 1, 1, 1);
        var result = new DeleteReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteReworkOrderCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkOrderCommand(1, 0, 1, 1);
        var result = new DeleteReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteReworkOrderCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkOrderCommand(1, 1, 0, 1);
        var result = new DeleteReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteReworkOrderCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteReworkOrderCommand(1, 1, 1, 0);
        var result = new DeleteReworkOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
