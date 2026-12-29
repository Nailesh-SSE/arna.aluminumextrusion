using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using FluentValidation.TestHelper;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.StockBalanceTests.Validation;

public class StockBalanceValidationTests
{
    private readonly AdjustStockBalanceCommandValidator _validator = new();

    [Fact]
    public void AdjustStockBalance_WhenIdZero_ShouldFail()
    {
        var command = new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = 0,
            AdjustedQuantity = 10,
            Reason = "Cycle count",
            UpdatedBy = 1
        });

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Id);
    }

    [Fact]
    public void AdjustStockBalance_WhenAdjustedQuantityNegative_ShouldFail()
    {
        var command = new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = 1,
            AdjustedQuantity = -1,
            Reason = "Cycle count",
            UpdatedBy = 1
        });

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.AdjustedQuantity);
    }

    [Fact]
    public void AdjustStockBalance_WhenReasonEmpty_ShouldFail()
    {
        var command = new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = 1,
            AdjustedQuantity = 10,
            Reason = "",
            UpdatedBy = 1
        });

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Reason);
    }

    [Fact]
    public void AdjustStockBalance_WhenAdjustedWeightNegative_ShouldFail()
    {
        var command = new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = 1,
            AdjustedQuantity = 10,
            AdjustedWeightKg = -5m,
            Reason = "Cycle count",
            UpdatedBy = 1
        });

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.AdjustedWeightKg);
    }

    [Fact]
    public void AdjustStockBalance_WhenValid_ShouldPass()
    {
        var command = new AdjustStockBalanceCommand(new StockAdjustmentDto
        {
            Id = 1,
            AdjustedQuantity = 15,
            AdjustedWeightKg = 250m,
            Reason = "Physical audit discrepancy resolved",
            UpdatedBy = 2
        });

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}

