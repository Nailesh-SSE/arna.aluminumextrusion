using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.BarcodeLabel.Validation;

public class BarcodeLabelValidationTests
{
    private static BarcodeLabelRecordDto CreateValidDto(int id = 0)
    {
        var dto = new BarcodeLabelRecordDto { PrintedOn = DateTime.UtcNow, IsActive = true, BarcodeValue = "TEST-BarcodeValue", LabelType = "TEST-LabelType", EntityType = "TEST-EntityType", IsPrimary = true, EntityId = 1, PrintStatus = "TEST-PrintStatus", EntityReferenceNo = "TEST-EntityReferenceNo", BarcodeType = "TEST-BarcodeType" };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateBarcodeLabelValidator_WhenValid_ShouldPass()
    {
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateBarcodeLabelValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteBarcodeLabelValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteBarcodeLabelCommandValidator().Validate(new DeleteBarcodeLabelCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateBarcodeLabelCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateBarcodeLabelCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateBarcodeLabelCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateBarcodeLabelCommand(null!, 1, 1, 1);
        var result = new CreateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenBarcodeTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BarcodeType = "";
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenBarcodeValueIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.BarcodeValue = "";
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenEntityTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.EntityType = "";
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenEntityIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.EntityId = 0;
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenLabelTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.LabelType = "";
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBarcodeLabelCommandValidator_WhenPrintStatusIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PrintStatus = "";
        var result = new CreateBarcodeLabelCommandValidator().Validate(new CreateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBarcodeLabelCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBarcodeLabelCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBarcodeLabelCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateBarcodeLabelCommand(null!, 1, 1, 1);
        var result = new UpdateBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenBarcodeTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BarcodeType = "";
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenBarcodeValueIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.BarcodeValue = "";
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenEntityTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.EntityType = "";
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenEntityIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.EntityId = 0;
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenLabelTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.LabelType = "";
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBarcodeLabelCommandValidator_WhenPrintStatusIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PrintStatus = "";
        var result = new UpdateBarcodeLabelCommandValidator().Validate(new UpdateBarcodeLabelCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteBarcodeLabelCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBarcodeLabelCommand(0, 1, 1, 1);
        var result = new DeleteBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBarcodeLabelCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBarcodeLabelCommand(1, 0, 1, 1);
        var result = new DeleteBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBarcodeLabelCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBarcodeLabelCommand(1, 1, 0, 1);
        var result = new DeleteBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBarcodeLabelCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBarcodeLabelCommand(1, 1, 1, 0);
        var result = new DeleteBarcodeLabelCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
