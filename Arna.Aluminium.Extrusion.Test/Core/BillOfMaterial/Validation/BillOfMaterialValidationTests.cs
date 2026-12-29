using Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.BillOfMaterial.Validation;

public class BillOfMaterialValidationTests
{
    private readonly CreateBillOfMaterialCommandValidator _createValidator = new();
    private readonly UpdateBillOfMaterialCommandValidator _updateValidator = new();

    [Fact]
    public void CreateBOM_WhenValid_ShouldPassValidation()
    {
        var command = new CreateBillOfMaterialCommand(new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-6063-T6",
            BOMName = "Standard Extrusion BOM",
            ParentItemId = 1,
            ProfileId = 1,
            VersionNo = 1,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = 1,
            StatusId = 1,
            EffectiveFrom = DateTime.Today,
            EffectiveTo = DateTime.Today.AddYears(1),
            IsDefault = true,
            Items = new List<CreateBillOfMaterialItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ComponentItemId = 2,
                    QuantityPerBase = 1020m,
                    UomId = 1,
                    ScrapPercent = 2.0m,
                    IsRequired = true
                }
            },
            DieAssignments = new List<CreateBOMDieAssignmentDto>
            {
                new()
                {
                    DieId = 1,
                    PriorityNo = 1,
                    EffectiveFrom = DateTime.Today,
                    IsDefault = true
                }
            }
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateBOM_WhenRequiredFieldsMissing_ShouldFail()
    {
        var command = new CreateBillOfMaterialCommand(new CreateBillOfMaterialDto
        {
            BranchId = 0,
            PlantId = 0,
            BOMCode = "",
            BOMName = "",
            ParentItemId = 0,
            VersionNo = 0,
            BaseQuantity = 0,
            StatusId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BOMCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BOMName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ParentItemId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("VersionNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BaseQuantity"));
    }

    [Fact]
    public void CreateBOM_WhenEffectiveToIsBeforeEffectiveFrom_ShouldFail()
    {
        var command = new CreateBillOfMaterialCommand(new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-DATE-ERR",
            BOMName = "Date Error BOM",
            ParentItemId = 1,
            VersionNo = 1,
            BaseQuantity = 100m,
            BaseUomId = 1,
            StatusId = 1,
            EffectiveFrom = DateTime.Today.AddDays(10),
            EffectiveTo = DateTime.Today // Invalid: Before EffectiveFrom!
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Effective to date must be on or after"));
    }

    [Fact]
    public void CreateBOM_WhenComponentQuantityOrScrapInvalid_ShouldFail()
    {
        var command = new CreateBillOfMaterialCommand(new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-ITEM-ERR",
            BOMName = "Invalid Item Line BOM",
            ParentItemId = 1,
            VersionNo = 1,
            BaseQuantity = 100m,
            BaseUomId = 1,
            StatusId = 1,
            EffectiveFrom = DateTime.Today,
            Items = new List<CreateBillOfMaterialItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ComponentItemId = 2,
                    QuantityPerBase = -5m, // Invalid!
                    ScrapPercent = -1m, // Invalid!
                    UomId = 1
                }
            }
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Quantity per base must be greater than zero"));
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Scrap percentage cannot be negative"));
    }
}
