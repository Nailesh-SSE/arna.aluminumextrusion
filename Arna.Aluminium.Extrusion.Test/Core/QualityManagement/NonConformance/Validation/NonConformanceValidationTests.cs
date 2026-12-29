using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.NonConformance.Validation;

public class NonConformanceValidationTests
{
    private static NonConformanceRecordDto CreateValidDto(int id = 0)
    {
        var dto = new NonConformanceRecordDto { RawMaterialLotId = 1, NCRNo = "TEST-NCRNo", StatusId = 1, QualityCheckId = 1, Severity = "TEST-Severity", UomId = 1, Disposition = "TEST-Disposition", ProductionRejectionId = 1, ProductionBatchId = 1, RaisedByUserId = 1, WIPBatchId = 1, ProcessId = 1, AffectedQuantity = 10m, AffectedWeight = 10m, ReasonCodeId = 1, IsActive = true };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateNonConformanceValidator_WhenValid_ShouldPass()
    {
        var result = new CreateNonConformanceCommandValidator().Validate(new CreateNonConformanceCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateNonConformanceValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteNonConformanceValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteNonConformanceCommandValidator().Validate(new DeleteNonConformanceCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateNonConformanceCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateNonConformanceCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateNonConformanceCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateNonConformanceCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateNonConformanceCommand(null!, 1, 1, 1);
        var result = new CreateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenNCRNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.NCRNo = "";
        var result = new CreateNonConformanceCommandValidator().Validate(new CreateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenReasonCodeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ReasonCodeId = 0;
        var result = new CreateNonConformanceCommandValidator().Validate(new CreateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenSeverityIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Severity = "";
        var result = new CreateNonConformanceCommandValidator().Validate(new CreateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateNonConformanceCommandValidator().Validate(new CreateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateNonConformanceCommandValidator_WhenRaisedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.RaisedByUserId = 0;
        var result = new CreateNonConformanceCommandValidator().Validate(new CreateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateNonConformanceCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateNonConformanceCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateNonConformanceCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateNonConformanceCommand(null!, 1, 1, 1);
        var result = new UpdateNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenNCRNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.NCRNo = "";
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenReasonCodeIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ReasonCodeId = 0;
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenSeverityIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Severity = "";
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateNonConformanceCommandValidator_WhenRaisedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.RaisedByUserId = 0;
        var result = new UpdateNonConformanceCommandValidator().Validate(new UpdateNonConformanceCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteNonConformanceCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteNonConformanceCommand(0, 1, 1, 1);
        var result = new DeleteNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteNonConformanceCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteNonConformanceCommand(1, 0, 1, 1);
        var result = new DeleteNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteNonConformanceCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteNonConformanceCommand(1, 1, 0, 1);
        var result = new DeleteNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteNonConformanceCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteNonConformanceCommand(1, 1, 1, 0);
        var result = new DeleteNonConformanceCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
