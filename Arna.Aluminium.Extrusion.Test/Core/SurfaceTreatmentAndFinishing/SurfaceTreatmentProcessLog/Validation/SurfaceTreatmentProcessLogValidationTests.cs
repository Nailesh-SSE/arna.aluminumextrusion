using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Validation;

public class SurfaceTreatmentProcessLogValidationTests
{
    private static SurfaceTreatmentProcessLogRecordDto CreateValidDto(int id = 0)
    {
        var dto = new SurfaceTreatmentProcessLogRecordDto { OperatorUserId = 1, SurfaceTreatmentItemId = 1, OutputWeight = 10m, StartTime = DateTime.UtcNow, InputWeight = 10m, SequenceNo = 1, OutputQuantity = 10m, MachineId = 1, SurfaceTreatmentOrderId = 1, ParameterData = "TEST-ParameterData", InputQuantity = 10m, StatusId = 1, EndTime = DateTime.UtcNow, TreatmentMasterId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateSurfaceTreatmentProcessLogValidator_WhenValid_ShouldPass()
    {
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceTreatmentProcessLogValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceTreatmentProcessLogValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteSurfaceTreatmentProcessLogCommandValidator().Validate(new DeleteSurfaceTreatmentProcessLogCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentProcessLogCommand(null!, 1, 1, 1);
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenSurfaceTreatmentOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SurfaceTreatmentOrderId = 0;
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(new CreateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenTreatmentMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TreatmentMasterId = 0;
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(new CreateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(new CreateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentProcessLogCommandValidator_WhenSurfaceTreatmentItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SurfaceTreatmentItemId = 0;
        var result = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(new CreateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentProcessLogCommand(null!, 1, 1, 1);
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(new UpdateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenSurfaceTreatmentOrderIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SurfaceTreatmentOrderId = 0;
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(new UpdateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenTreatmentMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TreatmentMasterId = 0;
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(new UpdateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(new UpdateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentProcessLogCommandValidator_WhenSurfaceTreatmentItemIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SurfaceTreatmentItemId = 0;
        var result = new UpdateSurfaceTreatmentProcessLogCommandValidator().Validate(new UpdateSurfaceTreatmentProcessLogCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceTreatmentProcessLogCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentProcessLogCommand(0, 1, 1, 1);
        var result = new DeleteSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentProcessLogCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentProcessLogCommand(1, 0, 1, 1);
        var result = new DeleteSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentProcessLogCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentProcessLogCommand(1, 1, 0, 1);
        var result = new DeleteSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentProcessLogCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentProcessLogCommand(1, 1, 1, 0);
        var result = new DeleteSurfaceTreatmentProcessLogCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
