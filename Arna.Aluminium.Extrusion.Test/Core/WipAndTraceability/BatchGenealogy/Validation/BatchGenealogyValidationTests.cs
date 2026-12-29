using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.BatchGenealogy.Validation;

public class BatchGenealogyValidationTests
{
    private static BatchGenealogyRecordDto CreateValidDto(int id = 0)
    {
        var dto = new BatchGenealogyRecordDto { IsActive = true, TransactionDateTime = DateTime.UtcNow, ProductionOperationId = 1, ParentBatchId = 1, UomId = 1, Quantity = 10m, ChildBatchId = 1, GenealogyType = "TEST-GenealogyType", EventKey = Guid.NewGuid(), PerformedByUserId = 1, Weight = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateBatchGenealogyValidator_WhenValid_ShouldPass()
    {
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateBatchGenealogyValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteBatchGenealogyValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteBatchGenealogyCommandValidator().Validate(new DeleteBatchGenealogyCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateBatchGenealogyCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateBatchGenealogyCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateBatchGenealogyCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateBatchGenealogyCommand(null!, 1, 1, 1);
        var result = new CreateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenParentBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ParentBatchId = 0;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenChildBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ChildBatchId = 0;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenGenealogyTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.GenealogyType = "";
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ProductionOperationId = 0;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Quantity = -1m;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.Weight = -1m;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateBatchGenealogyCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.PerformedByUserId = 0;
        var result = new CreateBatchGenealogyCommandValidator().Validate(new CreateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBatchGenealogyCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBatchGenealogyCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateBatchGenealogyCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateBatchGenealogyCommand(null!, 1, 1, 1);
        var result = new UpdateBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenParentBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ParentBatchId = 0;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenChildBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ChildBatchId = 0;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenGenealogyTypeIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.GenealogyType = "";
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenProductionOperationIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ProductionOperationId = 0;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenQuantityIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Quantity = -1m;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenWeightIsNegative_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Weight = -1m;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateBatchGenealogyCommandValidator_WhenPerformedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.PerformedByUserId = 0;
        var result = new UpdateBatchGenealogyCommandValidator().Validate(new UpdateBatchGenealogyCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteBatchGenealogyCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBatchGenealogyCommand(0, 1, 1, 1);
        var result = new DeleteBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBatchGenealogyCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBatchGenealogyCommand(1, 0, 1, 1);
        var result = new DeleteBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBatchGenealogyCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBatchGenealogyCommand(1, 1, 0, 1);
        var result = new DeleteBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteBatchGenealogyCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteBatchGenealogyCommand(1, 1, 1, 0);
        var result = new DeleteBatchGenealogyCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
