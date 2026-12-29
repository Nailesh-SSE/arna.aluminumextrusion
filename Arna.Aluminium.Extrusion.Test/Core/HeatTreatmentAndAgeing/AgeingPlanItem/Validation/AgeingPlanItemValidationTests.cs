using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Validation;

public class AgeingPlanItemValidationTests
{
    private static AgeingPlanItemRecordDto CreateValidDto(int id = 0)
    {
        var dto = new AgeingPlanItemRecordDto { TemperId = 1, ProductionBatchId = 1, UomId = 1, SourceWIPBatchId = 1, PlannedWeight = 10m, PlannedQuantity = 10m, AgeingPlanId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateAgeingPlanItemValidator_WhenValid_ShouldPass()
    {
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingPlanItemValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingPlanItemValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteAgeingPlanItemCommandValidator().Validate(new DeleteAgeingPlanItemCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingPlanItemCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingPlanItemCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateAgeingPlanItemCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateAgeingPlanItemCommand(null!, 1, 1, 1);
        var result = new CreateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenAgeingPlanIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.AgeingPlanId = 0;
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SourceWIPBatchId = 0;
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenPlannedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PlannedQuantity = -1m;
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateAgeingPlanItemCommandValidator_WhenPlannedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PlannedWeight = -1m;
        var result = new CreateAgeingPlanItemCommandValidator().Validate(new CreateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanItemCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanItemCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanItemCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateAgeingPlanItemCommand(null!, 1, 1, 1);
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenAgeingPlanIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.AgeingPlanId = 0;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenSourceWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SourceWIPBatchId = 0;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenPlannedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PlannedQuantity = -1m;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateAgeingPlanItemCommandValidator_WhenPlannedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PlannedWeight = -1m;
        var result = new UpdateAgeingPlanItemCommandValidator().Validate(new UpdateAgeingPlanItemCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteAgeingPlanItemCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanItemCommand(0, 1, 1, 1);
        var result = new DeleteAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingPlanItemCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanItemCommand(1, 0, 1, 1);
        var result = new DeleteAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingPlanItemCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanItemCommand(1, 1, 0, 1);
        var result = new DeleteAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteAgeingPlanItemCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteAgeingPlanItemCommand(1, 1, 1, 0);
        var result = new DeleteAgeingPlanItemCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
