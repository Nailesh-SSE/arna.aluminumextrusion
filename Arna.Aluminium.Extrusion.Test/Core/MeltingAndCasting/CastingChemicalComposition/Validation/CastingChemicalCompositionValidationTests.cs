using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingChemicalComposition.Validation;

public class CastingChemicalCompositionValidationTests
{
    private static CastingChemicalCompositionRecordDto CreateValidDto(int id = 0)
    {
        var dto = new CastingChemicalCompositionRecordDto { IsActive = true, UomId = 1, ChemicalValue = 10m, ChemicalKey = "TEST-ChemicalKey", TestedByUserId = 1, UpperLimit = 10m, CastingBatchId = 1, TestedOn = DateTime.UtcNow, SampleNo = "TEST-SampleNo", IsWithinSpecification = true, LowerLimit = 10m };
        dto.Id = id;
        return dto;
    }

    [Fact]
    public void CreateCastingChemicalCompositionValidator_WhenValid_ShouldPass()
    {
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(new CreateCastingChemicalCompositionCommand(CreateValidDto(), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateCastingChemicalCompositionValidator_WhenValid_ShouldPass()
    {
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(CreateValidDto(1), 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DeleteCastingChemicalCompositionValidator_WhenValid_ShouldPass()
    {
        var result = new DeleteCastingChemicalCompositionCommandValidator().Validate(new DeleteCastingChemicalCompositionCommand(1, 1, 1, 1));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingChemicalCompositionCommand(CreateValidDto(), 0, 1, 1);
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingChemicalCompositionCommand(CreateValidDto(), 1, 0, 1);
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new CreateCastingChemicalCompositionCommand(CreateValidDto(), 1, 1, 0);
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new CreateCastingChemicalCompositionCommand(null!, 1, 1, 1);
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenCastingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.CastingBatchId = 0;
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(new CreateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenSampleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.SampleNo = "";
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(new CreateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenChemicalKeyIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.ChemicalKey = "";
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(new CreateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.UomId = 0;
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(new CreateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void CreateCastingChemicalCompositionCommandValidator_WhenTestedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto();
        dto.TestedByUserId = 0;
        var result = new CreateCastingChemicalCompositionCommandValidator().Validate(new CreateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingChemicalCompositionCommand(CreateValidDto(1), 0, 1, 1);
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingChemicalCompositionCommand(CreateValidDto(1), 1, 0, 1);
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new UpdateCastingChemicalCompositionCommand(CreateValidDto(1), 1, 1, 0);
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenDtoNull_ShouldFail()
    {
        var cmd = new UpdateCastingChemicalCompositionCommand(null!, 1, 1, 1);
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.Id = 0;
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenCastingBatchIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.CastingBatchId = 0;
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenSampleNoIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.SampleNo = "";
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenChemicalKeyIsEmpty_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.ChemicalKey = "";
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenUomIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.UomId = 0;
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }
    [Fact]
    public void UpdateCastingChemicalCompositionCommandValidator_WhenTestedByUserIdIsZero_ShouldFail()
    {
        var dto = CreateValidDto(1);
        dto.TestedByUserId = 0;
        var result = new UpdateCastingChemicalCompositionCommandValidator().Validate(new UpdateCastingChemicalCompositionCommand(dto, 1, 1, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteCastingChemicalCompositionCommandValidator_WhenIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingChemicalCompositionCommand(0, 1, 1, 1);
        var result = new DeleteCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingChemicalCompositionCommandValidator_WhenBranchIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingChemicalCompositionCommand(1, 0, 1, 1);
        var result = new DeleteCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingChemicalCompositionCommandValidator_WhenPlantIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingChemicalCompositionCommand(1, 1, 0, 1);
        var result = new DeleteCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }
    [Fact]
    public void DeleteCastingChemicalCompositionCommandValidator_WhenUserIdInvalid_ShouldFail()
    {
        var cmd = new DeleteCastingChemicalCompositionCommand(1, 1, 1, 0);
        var result = new DeleteCastingChemicalCompositionCommandValidator().Validate(cmd);
        Assert.False(result.IsValid);
    }

}
