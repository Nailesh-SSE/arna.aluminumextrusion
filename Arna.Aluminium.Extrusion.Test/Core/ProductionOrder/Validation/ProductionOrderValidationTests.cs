using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using FluentValidation.TestHelper;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProductionOrderTests.Validation;

public class ProductionOrderValidationTests
{
    private readonly CreateProductionOrderCommandValidator _createValidator = new();

    [Fact]
    public void CreateProductionOrder_WhenNoItems_ShouldHaveValidationError()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            ProductionOrderNo = "PO-01",
            StatusId = 1,
            Items = new List<CreateProductionOrderItemDto>()
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Items);
    }

    [Fact]
    public void CreateProductionOrder_WhenLineRouteZero_ShouldHaveValidationError()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            ProductionOrderNo = "PO-01",
            StatusId = 1,
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 0 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].ProcessRouteId");
    }

    [Fact]
    public void CreateProductionOrder_WhenOrderTypeEmpty_ShouldFail()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            OrderType = "",
            StatusId = 1,
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.OrderType);
    }

    [Fact]
    public void CreateProductionOrder_WhenRequiredLengthZeroOrNegative_ShouldFail()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            OrderType = "MAKE_TO_ORDER",
            StatusId = 1,
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 1, RequiredLengthMm = 0m }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].RequiredLengthMm");
    }

    [Fact]
    public void CreateProductionOrder_WhenFinishBeforeStart_ShouldFail()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            OrderType = "MAKE_TO_ORDER",
            StatusId = 1,
            PlannedStartDateTime = DateTime.UtcNow,
            PlannedFinishDateTime = DateTime.UtcNow.AddDays(-1),
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto");
    }

    [Fact]
    public void CreateProductionOrder_WhenStartDateInPast_ShouldFail()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            OrderType = "MAKE_TO_ORDER",
            StatusId = 1,
            PlannedStartDateTime = DateTime.UtcNow.AddDays(-2),
            PlannedFinishDateTime = DateTime.UtcNow.AddDays(5),
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.PlannedStartDateTime);
    }

    [Fact]
    public void CreateProductionOrder_WhenFinishDateInPast_ShouldFail()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            OrderType = "MAKE_TO_ORDER",
            StatusId = 1,
            PlannedStartDateTime = DateTime.UtcNow,
            PlannedFinishDateTime = DateTime.UtcNow.AddDays(-3),
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.PlannedFinishDateTime);
    }

    [Fact]
    public void CreateProductionOrder_WhenDatesCurrentOrFuture_ShouldPassDateValidation()
    {
        var command = new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1,
            PlantId = 1,
            OrderType = "MAKE_TO_ORDER",
            StatusId = 1,
            PlannedStartDateTime = DateTime.UtcNow.Date,
            PlannedFinishDateTime = DateTime.UtcNow.Date.AddDays(7),
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { ItemId = 1, PlannedQuantity = 100, UomId = 1, ProcessRouteId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldNotHaveValidationErrorFor(x => x.Dto.PlannedStartDateTime);
        result.ShouldNotHaveValidationErrorFor(x => x.Dto.PlannedFinishDateTime);
        result.ShouldNotHaveValidationErrorFor("Dto");
    }
}

