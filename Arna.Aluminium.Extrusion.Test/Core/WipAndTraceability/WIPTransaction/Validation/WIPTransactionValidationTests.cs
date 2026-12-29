using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransaction.Validation;

public class WIPTransactionValidationTests
{
    private static WIPTransactionRecordDto CreateValidDto(int id = 0)
    {
        var dto = new WIPTransactionRecordDto { ReversalOfTransactionId = 1, Direction = "TEST-Direction", ReferenceNo = "TEST-ReferenceNo", TransactionNo = "TEST-TransactionNo", ToLocationId = 1, ToProcessId = 1, IsActive = true, WIPTransferReceiptId = 1, RelatedWIPBatchId = 1, Quantity = 10m, UomId = 1, TransactionDate = DateTime.UtcNow, PerformedByUserId = 1, FromProcessId = 1, WIPTransferId = 1, TransactionType = "TEST-TransactionType", EventKey = Guid.NewGuid(), Weight = 10m, ReasonCodeId = 1, WIPBatchId = 1, ProductionOperationId = 1, FromLocationId = 1, ProductionOutputId = 1, LegNo = 1, ProductionRejectionId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateWIPTransactionValidator_WhenValid_ShouldPass()
    {
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateWIPTransactionValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteWIPTransactionValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteWIPTransactionCommandValidator().Validate(new DeleteWIPTransactionCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransactionCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransactionCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateWIPTransactionCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateWIPTransactionCommand(null!, 1, 1, 1);
        var result = new CreateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WIPBatchId = 0;
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenTransactionTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TransactionType = "";
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PerformedByUserId = 0;
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenTransactionNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TransactionNo = "";
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateWIPTransactionCommandValidator_WhenDirectionIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Direction = "";
        var result = new CreateWIPTransactionCommandValidator().Validate(new CreateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransactionCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransactionCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateWIPTransactionCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateWIPTransactionCommand(null!, 1, 1, 1);
        var result = new UpdateWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WIPBatchId = 0;
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenTransactionTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TransactionType = "";
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PerformedByUserId = 0;
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenTransactionNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TransactionNo = "";
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateWIPTransactionCommandValidator_WhenDirectionIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Direction = "";
        var result = new UpdateWIPTransactionCommandValidator().Validate(new UpdateWIPTransactionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteWIPTransactionCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransactionCommand(0, 1, 1, 1);
        var result = new DeleteWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransactionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransactionCommand(1, 0, 1, 1);
        var result = new DeleteWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransactionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransactionCommand(1, 1, 0, 1);
        var result = new DeleteWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteWIPTransactionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteWIPTransactionCommand(1, 1, 1, 0);
        var result = new DeleteWIPTransactionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
