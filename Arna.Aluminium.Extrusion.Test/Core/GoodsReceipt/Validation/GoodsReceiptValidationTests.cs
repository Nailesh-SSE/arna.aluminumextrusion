using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using FluentValidation.TestHelper;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.GoodsReceiptTests.Validation;

public class GoodsReceiptValidationTests
{
    private readonly CreateGoodsReceiptCommandValidator _createValidator = new();

    private CreateGoodsReceiptItemDto CreateValidItem() => new()
    {
        ItemId = 1,
        AlloyId = 1,
        ReceivedQuantity = 10,
        UomId = 1,
        ReceivedWeightKg = 500m,
        HeatNumber = "HT-TEST-001",
        DiameterMm = 178m,
        LengthMm = 6000m,
        WarehouseId = 1
    };

    [Fact]
    public void CreateGoodsReceipt_WhenSupplierZero_ShouldFail()
    {
        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 0,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { CreateValidItem() }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.SupplierId);
    }

    [Fact]
    public void CreateGoodsReceipt_WhenPackingSlipEmpty_ShouldFail()
    {
        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { CreateValidItem() }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.PackingSlipNo);
    }

    [Fact]
    public void CreateGoodsReceipt_WhenVehicleNumberEmpty_ShouldFail()
    {
        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "",
            Items = new List<CreateGoodsReceiptItemDto> { CreateValidItem() }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.VehicleNumber);
    }

    [Fact]
    public void CreateGoodsReceipt_WhenItemsEmpty_ShouldFail()
    {
        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto>()
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Items);
    }

    [Fact]
    public void CreateGoodsReceipt_WhenLineReceivedQuantityZero_ShouldFail()
    {
        var item = CreateValidItem();
        item.ReceivedQuantity = 0;

        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { item }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].ReceivedQuantity");
    }

    [Fact]
    public void CreateGoodsReceipt_WhenAlloyMissing_ShouldFail()
    {
        var item = CreateValidItem();
        item.AlloyId = null;

        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { item }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].AlloyId");
    }

    [Fact]
    public void CreateGoodsReceipt_WhenReceivedWeightMissing_ShouldFail()
    {
        var item = CreateValidItem();
        item.ReceivedWeightKg = null;

        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { item }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].ReceivedWeightKg");
    }

    [Fact]
    public void CreateGoodsReceipt_WhenHeatNumberEmpty_ShouldFail()
    {
        var item = CreateValidItem();
        item.HeatNumber = "";

        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { item }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].HeatNumber");
    }

    [Fact]
    public void CreateGoodsReceipt_WhenDiameterZero_ShouldFail()
    {
        var item = CreateValidItem();
        item.DiameterMm = 0m;

        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { item }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].DiameterMm");
    }

    [Fact]
    public void CreateGoodsReceipt_WhenWarehouseMissing_ShouldFail()
    {
        var item = CreateValidItem();
        item.WarehouseId = null;

        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = "INV-100",
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { item }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].WarehouseId");
    }

    [Fact]
    public void CreateGoodsReceipt_WhenPackingSlipTooLong_ShouldFail()
    {
        var command = new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            SupplierId = 1,
            StatusId = 1,
            PackingSlipNo = new string('A', 51),
            VehicleNumber = "GJ-01-AB-1234",
            Items = new List<CreateGoodsReceiptItemDto> { CreateValidItem() }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.PackingSlipNo);
    }
}
