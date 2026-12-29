using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ProductionQualityCheck.Validation;

public class ProductionQualityCheckValidationTests
{
    [Fact]
    public void SaveValidator_WhenValid_ShouldPass()
    {
        var res = new SaveProductionQualityCheckCommandValidator().Validate(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = "AGEING", ProductionBatchId = 1, InspectedQuantity = 10, InspectedWeight = 40 }, 1, 1, 1));
        Assert.True(res.IsValid);
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("")]
    public void SaveValidator_WhenSubjectTypeInvalid_ShouldFail(string subjectType)
    {
        var res = new SaveProductionQualityCheckCommandValidator().Validate(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = subjectType, ProductionBatchId = 1, InspectedQuantity = 10, InspectedWeight = 40 }, 1, 1, 1));
        Assert.False(res.IsValid);
    }

    [Fact]
    public void SaveValidator_WhenInvalidScope_ShouldFail()
    {
        var res = new SaveProductionQualityCheckCommandValidator().Validate(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = "AGEING", ProductionBatchId = 1, InspectedQuantity = 10, InspectedWeight = 40 }, 0, 0, 0));
        Assert.False(res.IsValid);
    }

    [Theory]
    [InlineData("UNKNOWN")]
    [InlineData("")]
    public void CompleteValidator_WhenResultInvalid_ShouldFail(string result)
    {
        var res = new CompleteProductionQualityCheckCommandValidator().Validate(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto { QualityCheckId = 1, OverallResult = result }, 1, 1, 1));
        Assert.False(res.IsValid);
    }

    [Fact]
    public void CompleteValidator_WhenValid_ShouldPass()
    {
        var res = new CompleteProductionQualityCheckCommandValidator().Validate(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto { QualityCheckId = 1, OverallResult = "PASS" }, 1, 1, 1));
        Assert.True(res.IsValid);
    }
}
