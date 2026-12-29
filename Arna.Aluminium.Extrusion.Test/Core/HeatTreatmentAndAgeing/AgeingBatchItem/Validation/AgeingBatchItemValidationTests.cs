using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Validation;

public class AgeingBatchItemValidationTests
{
    private static AgeingBatchItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new AgeingBatchItemRecordDto { IsActive = true, OutputWeight = 10m, UomId = 1, OutputWIPBatchId = 1, OutputQuantity = 10m, TemperId = 1, AgeingPlanItemId = 1, ProductionBatchId = 1, ChargeWeight = 10m, ProductionRejectionId = 1, ChargeQuantity = 10m, SourceWIPBatchId = 1, AgeingBatchId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateAgeingBatchItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingBatchItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingBatchItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteAgeingBatchItemCommandValidator().Validate(new DeleteAgeingBatchItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingBatchItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingBatchItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingBatchItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateAgeingBatchItemCommand(null!, 1, 1, 1);
        var result = new CreateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenAgeingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AgeingBatchId = 0;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenChargeQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ChargeQuantity = -1m;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenChargeWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ChargeWeight = -1m;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenAgeingPlanItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AgeingPlanItemId = 0;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingBatchItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateAgeingBatchItemCommandValidator().Validate(new CreateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateAgeingBatchItemCommand(null!, 1, 1, 1);
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenAgeingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AgeingBatchId = 0;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenChargeQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ChargeQuantity = -1m;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenChargeWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ChargeWeight = -1m;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenAgeingPlanItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AgeingPlanItemId = 0;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingBatchItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateAgeingBatchItemCommandValidator().Validate(new UpdateAgeingBatchItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingBatchItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchItemCommand(0, 1, 1, 1);
        var result = new DeleteAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingBatchItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchItemCommand(1, 0, 1, 1);
        var result = new DeleteAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingBatchItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchItemCommand(1, 1, 0, 1);
        var result = new DeleteAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingBatchItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingBatchItemCommand(1, 1, 1, 0);
        var result = new DeleteAgeingBatchItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
