using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransferReceipt.Validation;

public class WIPTransferReceiptValidationTests
{
    private static WIPTransferReceiptRecordDto CreateValidDto(int id = 0)
    {
        var dto = new WIPTransferReceiptRecordDto { ReversalOfReceiptId = 1, IsActive = true, ReceivedByUserId = 1, UomId = 1, ReceivedDateTime = DateTime.UtcNow, ReceiptNo = "TEST-ReceiptNo", ReceivedQuantity = 10m, RequestKey = Guid.NewGuid(), WIPTransferId = 1, ReceivedWeight = 10m, ReasonCodeId = 1, DestinationWIPBatchId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateWIPTransferReceiptValidator_WhenValid_ShouldPass()
    {
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateWIPTransferReceiptValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteWIPTransferReceiptValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteWIPTransferReceiptCommandValidator().Validate(new DeleteWIPTransferReceiptCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransferReceiptCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransferReceiptCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransferReceiptCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateWIPTransferReceiptCommand(null!, 1, 1, 1);
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenReceiptNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReceiptNo = "";
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenWIPTransferIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WIPTransferId = 0;
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenDestinationWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.DestinationWIPBatchId = 0;
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenReceivedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReceivedQuantity = -1m;
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenReceivedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReceivedWeight = -1m;
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransferReceiptCommandValidator_WhenReceivedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReceivedByUserId = 0;
        var result = new CreateWIPTransferReceiptCommandValidator().Validate(new CreateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransferReceiptCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransferReceiptCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransferReceiptCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateWIPTransferReceiptCommand(null!, 1, 1, 1);
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenReceiptNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReceiptNo = "";
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenWIPTransferIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WIPTransferId = 0;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenDestinationWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.DestinationWIPBatchId = 0;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenReceivedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReceivedQuantity = -1m;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenReceivedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReceivedWeight = -1m;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransferReceiptCommandValidator_WhenReceivedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReceivedByUserId = 0;
        var result = new UpdateWIPTransferReceiptCommandValidator().Validate(new UpdateWIPTransferReceiptCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteWIPTransferReceiptCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferReceiptCommand(0, 1, 1, 1);
        var result = new DeleteWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransferReceiptCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferReceiptCommand(1, 0, 1, 1);
        var result = new DeleteWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransferReceiptCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferReceiptCommand(1, 1, 0, 1);
        var result = new DeleteWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransferReceiptCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransferReceiptCommand(1, 1, 1, 0);
        var result = new DeleteWIPTransferReceiptCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
