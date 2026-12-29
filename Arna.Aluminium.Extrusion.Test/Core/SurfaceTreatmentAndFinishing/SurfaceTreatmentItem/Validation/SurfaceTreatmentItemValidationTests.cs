using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Validation;

public class SurfaceTreatmentItemValidationTests
{
    private static SurfaceTreatmentItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new SurfaceTreatmentItemRecordDto { CoatingWeight = 10m, IsActive = true, OutputWeight = 10m, UomId = 1, OutputWIPBatchId = 1, InputWeight = 10m, RequiredColourCode = "TEST-RequiredColourCode", OutputQuantity = 10m, ProductionBatchId = 1, SurfaceTreatmentOrderId = 1, InputQuantity = 10m, ProductionRejectionId = 1, SourceWIPBatchId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateSurfaceTreatmentItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceTreatmentItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceTreatmentItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteSurfaceTreatmentItemCommandValidator().Validate(new DeleteSurfaceTreatmentItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentItemCommand(null!, 1, 1, 1);
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenSurfaceTreatmentOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SurfaceTreatmentOrderId = 0;
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenInputQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.InputQuantity = -1m;
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenInputWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.InputWeight = -1m;
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateSurfaceTreatmentItemCommandValidator().Validate(new CreateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentItemCommand(null!, 1, 1, 1);
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenSurfaceTreatmentOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SurfaceTreatmentOrderId = 0;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenInputQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.InputQuantity = -1m;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenInputWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.InputWeight = -1m;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateSurfaceTreatmentItemCommandValidator().Validate(new UpdateSurfaceTreatmentItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceTreatmentItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentItemCommand(0, 1, 1, 1);
        var result = new DeleteSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentItemCommand(1, 0, 1, 1);
        var result = new DeleteSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentItemCommand(1, 1, 0, 1);
        var result = new DeleteSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentItemCommand(1, 1, 1, 0);
        var result = new DeleteSurfaceTreatmentItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
