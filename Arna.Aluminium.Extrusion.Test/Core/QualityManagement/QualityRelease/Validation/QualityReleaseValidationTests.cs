using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityRelease.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityRelease.Validation;

public class QualityReleaseValidationTests
{
    private static QualityReleaseRecordDto CreateValidDto(int id = 0)
    {
        var dto = new QualityReleaseRecordDto { ReleasedQuantity = 10m, ReleasedWeight = 10m, QualityCheckId = 1, UomId = 1, ProductionBatchId = 1, WIPBatchId = 1, StatusId = 1, ReleaseDate = DateTime.UtcNow, ReleaseNo = "TEST-ReleaseNo", ReleasedByUserId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateQualityReleaseValidator_WhenValid_ShouldPass()
    {
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateQualityReleaseValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteQualityReleaseValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteQualityReleaseCommandValidator().Validate(new DeleteQualityReleaseCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityReleaseCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityReleaseCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateQualityReleaseCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateQualityReleaseCommand(null!, 1, 1, 1);
        var result = new CreateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionBatchId = 0;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenReleaseNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReleaseNo = "";
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenReleasedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReleasedByUserId = 0;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenReleasedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReleasedQuantity = -1m;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenReleasedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReleasedWeight = -1m;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenQualityCheckIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.QualityCheckId = 0;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.WIPBatchId = 0;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateQualityReleaseCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateQualityReleaseCommandValidator().Validate(new CreateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityReleaseCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityReleaseCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateQualityReleaseCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateQualityReleaseCommand(null!, 1, 1, 1);
        var result = new UpdateQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenProductionBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionBatchId = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenReleaseNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReleaseNo = "";
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenReleasedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReleasedByUserId = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenReleasedQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReleasedQuantity = -1m;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenReleasedWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReleasedWeight = -1m;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenQualityCheckIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.QualityCheckId = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenWIPBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.WIPBatchId = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateQualityReleaseCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateQualityReleaseCommandValidator().Validate(new UpdateQualityReleaseCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteQualityReleaseCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityReleaseCommand(0, 1, 1, 1);
        var result = new DeleteQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityReleaseCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityReleaseCommand(1, 0, 1, 1);
        var result = new DeleteQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityReleaseCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityReleaseCommand(1, 1, 0, 1);
        var result = new DeleteQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteQualityReleaseCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteQualityReleaseCommand(1, 1, 1, 0);
        var result = new DeleteQualityReleaseCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
