using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Validation;

public class SurfaceTreatmentOrderValidationTests
{
    private static SurfaceTreatmentOrderRecordDto CreateValidDto(int id = 0)
    {
        var dto = new SurfaceTreatmentOrderRecordDto { SalesOrderId = 1, TreatmentMasterId = 1, IsActive = true, ProductionOperationId = 1, RequiredDate = DateOnly.FromDateTime(DateTime.UtcNow), OperatorUserId = 1, RequestKey = Guid.NewGuid(), StatusId = 1, IsOutsourced = true, OrderNo = "TEST-OrderNo", VendorSupplierId = 1, FinishMasterId = 1 };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateSurfaceTreatmentOrderValidator_WhenValid_ShouldPass()
    {
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceTreatmentOrderValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceTreatmentOrderValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteSurfaceTreatmentOrderCommandValidator().Validate(new DeleteSurfaceTreatmentOrderCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateSurfaceTreatmentOrderRecordCommand(null!, 1, 1, 1);
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenOrderNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.OrderNo = "";
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(new CreateSurfaceTreatmentOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenFinishMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.FinishMasterId = 0;
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(new CreateSurfaceTreatmentOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenTreatmentMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TreatmentMasterId = 0;
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(new CreateSurfaceTreatmentOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.StatusId = 0;
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(new CreateSurfaceTreatmentOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateSurfaceTreatmentOrderRecordCommandValidator_WhenProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionOperationId = 0;
        var result = new CreateSurfaceTreatmentOrderRecordCommandValidator().Validate(new CreateSurfaceTreatmentOrderRecordCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateSurfaceTreatmentOrderCommand(null!, 1, 1, 1);
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenOrderNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.OrderNo = "";
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenFinishMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.FinishMasterId = 0;
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenTreatmentMasterIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TreatmentMasterId = 0;
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenStatusIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.StatusId = 0;
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateSurfaceTreatmentOrderCommandValidator_WhenProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionOperationId = 0;
        var result = new UpdateSurfaceTreatmentOrderCommandValidator().Validate(new UpdateSurfaceTreatmentOrderCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteSurfaceTreatmentOrderCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentOrderCommand(0, 1, 1, 1);
        var result = new DeleteSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentOrderCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentOrderCommand(1, 0, 1, 1);
        var result = new DeleteSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentOrderCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentOrderCommand(1, 1, 0, 1);
        var result = new DeleteSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteSurfaceTreatmentOrderCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteSurfaceTreatmentOrderCommand(1, 1, 1, 0);
        var result = new DeleteSurfaceTreatmentOrderCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
