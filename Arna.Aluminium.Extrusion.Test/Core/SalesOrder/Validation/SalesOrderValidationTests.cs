using Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SalesOrder.Validation;

public class SalesOrderValidationTests
{
    private readonly CreateSalesOrderCommandValidator _createValidator = new();
    private readonly UpdateSalesOrderCommandValidator _updateValidator = new();

    [Fact]
    public void CreateSalesOrder_WhenValid_ShouldPassValidation()
    {
        var command = new CreateSalesOrderCommand(new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = 10,
            ShipToAddressId = 5,
            OrderNo = "SO-2026-001",
            CustomerPONo = "PO-APEX-99",
            OrderDate = DateTime.Today,
            RequiredDeliveryDate = DateTime.Today.AddDays(15),
            StatusId = 1,
            Items = new List<CreateSalesOrderItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    ProfileId = 2,
                    AlloyId = 1,
                    TemperId = 1,
                    FinishMasterId = 1,
                    RequiredLengthMm = 6000m,
                    OrderQuantity = 1500m,
                    UomId = 1
                }
            }
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateSalesOrder_WhenRequiredHeaderFieldsMissing_ShouldFail()
    {
        var command = new CreateSalesOrderCommand(new CreateSalesOrderDto
        {
            BranchId = 0,
            PlantId = 0,
            CustomerId = 0,
            OrderNo = "",
            Items = new List<CreateSalesOrderItemDto>()
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("CustomerId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("OrderNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Items"));
    }

    [Fact]
    public void CreateSalesOrder_WhenLineQuantityInvalid_ShouldFail()
    {
        var command = new CreateSalesOrderCommand(new CreateSalesOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = 1,
            OrderNo = "SO-INVALID-QTY",
            OrderDate = DateTime.Today,
            Items = new List<CreateSalesOrderItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    OrderQuantity = 0m, // Invalid: must be > 0
                    UomId = 1
                }
            }
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("greater than zero"));
    }
}
