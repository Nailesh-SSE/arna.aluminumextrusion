using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Validation;

public class SurfaceVendorMovementValidationTests
{
    private static SurfaceVendorMovementRecordDto CreateValidDto(int id = 0)
    {
        var dto = new SurfaceVendorMovementRecordDto { DocumentNo = "TEST-DocumentNo", SurfaceTreatmentItemId = 1, MovementDateTime = DateTime.UtcNow, DispatchId = 1, UomId = 1, MovementType = "TEST-MovementType", Quantity = 10m, RequestKey = Guid.NewGuid(), IsActive = true, PerformedByUserId = 1, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateSurfaceVendorMovementValidator_WhenValid_ShouldPass()
    {
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceVendorMovementValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceVendorMovementValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteSurfaceVendorMovementCommandValidator().Validate(new DeleteSurfaceVendorMovementCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceVendorMovementCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceVendorMovementCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceVendorMovementCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateSurfaceVendorMovementCommand(null!, 1, 1, 1);
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenSurfaceTreatmentItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SurfaceTreatmentItemId = 0;
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenMovementTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MovementType = "";
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenDocumentNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.DocumentNo = "";
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceVendorMovementCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PerformedByUserId = 0;
        var result = new CreateSurfaceVendorMovementCommandValidator().Validate(new CreateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceVendorMovementCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceVendorMovementCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceVendorMovementCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateSurfaceVendorMovementCommand(null!, 1, 1, 1);
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenSurfaceTreatmentItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SurfaceTreatmentItemId = 0;
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenMovementTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MovementType = "";
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenDocumentNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.DocumentNo = "";
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceVendorMovementCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PerformedByUserId = 0;
        var result = new UpdateSurfaceVendorMovementCommandValidator().Validate(new UpdateSurfaceVendorMovementCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceVendorMovementCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceVendorMovementCommand(0, 1, 1, 1);
        var result = new DeleteSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceVendorMovementCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceVendorMovementCommand(1, 0, 1, 1);
        var result = new DeleteSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceVendorMovementCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceVendorMovementCommand(1, 1, 0, 1);
        var result = new DeleteSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceVendorMovementCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceVendorMovementCommand(1, 1, 1, 0);
        var result = new DeleteSurfaceVendorMovementCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
