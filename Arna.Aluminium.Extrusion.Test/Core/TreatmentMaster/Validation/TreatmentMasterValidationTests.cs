using Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.TreatmentMaster.Validation;

public class TreatmentMasterValidationTests
{
    private readonly CreateTreatmentMasterCommandValidator _createValidator = new();
    private readonly UpdateTreatmentMasterCommandValidator _updateValidator = new();

    [Fact]
    public void CreateTreatmentMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-ANOD-15",
            TreatmentName = "15 Micron Natural Anodizing",
            Description = "Clear architectural anodize"
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateTreatmentMasterValidator_WhenRequiredFieldsEmpty_ShouldFail()
    {
        var command = new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 0,
            TreatmentCode = "",
            TreatmentName = ""
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TreatmentCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TreatmentName"));
    }

    [Fact]
    public void CreateTreatmentMasterValidator_WhenLengthsExceeded_ShouldFail()
    {
        var command = new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = new string('T', 31),
            TreatmentName = new string('N', 101),
            Description = new string('D', 501)
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void UpdateTreatmentMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateTreatmentMasterCommand(new UpdateTreatmentMasterDto
        {
            Id = 1,
            BranchId = 1,
            TreatmentCode = "TRT-01",
            TreatmentName = "Treatment One"
        });

        var result = _updateValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateTreatmentMasterValidator_WhenIdZeroOrNegative_ShouldFail()
    {
        var command = new UpdateTreatmentMasterCommand(new UpdateTreatmentMasterDto
        {
            Id = 0,
            BranchId = 1,
            TreatmentCode = "TRT-01",
            TreatmentName = "Treatment One"
        });

        var result = _updateValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
