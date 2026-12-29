using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingChemicalComposition.Validation;

public class MeltingChemicalCompositionValidationTests
{
    private static MeltingChemicalCompositionRecordDto CreateValidDto(int id = 0)
    {
        var dto = new MeltingChemicalCompositionRecordDto { IsActive = true, TestedByUserId = 1, UomId = 1, ChemicalValue = 10m, ChemicalKey = "TEST-ChemicalKey", MeltingBatchId = 1, UpperLimit = 10m, TestedOn = DateTime.UtcNow, SampleNo = "TEST-SampleNo", IsWithinSpecification = true, LowerLimit = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateMeltingChemicalCompositionValidator_WhenValid_ShouldPass()
    {
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(new CreateMeltingChemicalCompositionCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingChemicalCompositionValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(new UpdateMeltingChemicalCompositionCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingChemicalCompositionValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteMeltingChemicalCompositionCommandValidator().Validate(new DeleteMeltingChemicalCompositionCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingChemicalCompositionCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingChemicalCompositionCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateMeltingChemicalCompositionCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateMeltingChemicalCompositionCommand(null!, 1, 1, 1);
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.MeltingBatchId = 0;
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(new CreateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenSampleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SampleNo = "";
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(new CreateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenChemicalKeyIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ChemicalKey = "";
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(new CreateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateMeltingChemicalCompositionCommandValidator_WhenTestedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TestedByUserId = 0;
        var result = new CreateMeltingChemicalCompositionCommandValidator().Validate(new CreateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingChemicalCompositionCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingChemicalCompositionCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateMeltingChemicalCompositionCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateMeltingChemicalCompositionCommand(null!, 1, 1, 1);
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(new UpdateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenMeltingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.MeltingBatchId = 0;
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(new UpdateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenSampleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SampleNo = "";
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(new UpdateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenChemicalKeyIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ChemicalKey = "";
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(new UpdateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateMeltingChemicalCompositionCommandValidator_WhenTestedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TestedByUserId = 0;
        var result = new UpdateMeltingChemicalCompositionCommandValidator().Validate(new UpdateMeltingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteMeltingChemicalCompositionCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingChemicalCompositionCommand(0, 1, 1, 1);
        var result = new DeleteMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingChemicalCompositionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingChemicalCompositionCommand(1, 0, 1, 1);
        var result = new DeleteMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingChemicalCompositionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingChemicalCompositionCommand(1, 1, 0, 1);
        var result = new DeleteMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteMeltingChemicalCompositionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteMeltingChemicalCompositionCommand(1, 1, 1, 0);
        var result = new DeleteMeltingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
