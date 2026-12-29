using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransfer.Validation;

public class WIPTransferValidationTests
{
    private static WIPTransferRecordDto CreateValidDto(int id = 0)
    {
        var dto = new WIPTransferRecordDto { StatusId = 1, IsActive = true, TransferQuantity = 10m, TransferredByUserId = 1, UomId = 1, ToProductionOperationId = 1, ToLocationId = 1, FromProductionOperationId = 1, FromLocationId = 1, TransferDateTime = DateTime.UtcNow, RequestKey = Guid.NewGuid(), TransferNo = "TEST-TransferNo", TransferWeight = 10m, SourceWIPBatchId = 1, ReasonCodeId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateWIPTransferValidator_WhenValid_ShouldPass()
    {
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateWIPTransferValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteWIPTransferValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteWIPTransferCommandValidator().Validate(new DeleteWIPTransferCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransferRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateWIPTransferRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransferRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateWIPTransferRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransferRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateWIPTransferRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateWIPTransferRecordCommand(null!, 1, 1, 1);
        var result = new CreateWIPTransferRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenTransferNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TransferNo = "";
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenFromProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.FromProductionOperationId = 0;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenToProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ToProductionOperationId = 0;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenTransferQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TransferQuantity = -1m;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenTransferWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TransferWeight = -1m;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateWIPTransferRecordCommandValidator().Validate(new CreateWIPTransferRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransferCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransferCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransferCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateWIPTransferCommand(null!, 1, 1, 1);
        var result = new UpdateWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenTransferNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TransferNo = "";
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenFromProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.FromProductionOperationId = 0;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenToProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ToProductionOperationId = 0;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenTransferQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TransferQuantity = -1m;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenTransferWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TransferWeight = -1m;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateWIPTransferCommandValidator().Validate(new UpdateWIPTransferCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteWIPTransferCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferCommand(0, 1, 1, 1);
        var result = new DeleteWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransferCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferCommand(1, 0, 1, 1);
        var result = new DeleteWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransferCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferCommand(1, 1, 0, 1);
        var result = new DeleteWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransferCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferCommand(1, 1, 1, 0);
        var result = new DeleteWIPTransferCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
