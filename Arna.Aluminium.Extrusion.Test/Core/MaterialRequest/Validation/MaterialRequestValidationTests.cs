using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using FluentValidation.TestHelper;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialRequestTests.Validation;

public class MaterialRequestValidationTests
{
    private readonly CreateMaterialRequestCommandValidator _createValidator = new();

    [Fact]
    public void CreateMaterialRequest_WhenRequesterZero_ShouldFail()
    {
        var command = new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestedByUserId = 0,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new() { ItemId = 1, RequestedQuantity = 10, UomId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.RequestedByUserId);
    }

    [Fact]
    public void CreateMaterialRequest_WhenItemsEmpty_ShouldFail()
    {
        var command = new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>()
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Items);
    }

    [Fact]
    public void CreateMaterialRequest_WhenLineQuantityZeroOrNull_ShouldFail()
    {
        var command = new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new() { ItemId = 1, RequestedQuantity = 0, UomId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].RequestedQuantity");
    }

    [Fact]
    public void CreateMaterialRequest_WhenPriorityZeroOrNegative_ShouldFail()
    {
        var command = new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new() { ItemId = 1, RequestedQuantity = 10, UomId = 1, Priority = 0 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].Priority");
    }

    [Fact]
    public void CreateMaterialRequest_WhenRequestedWeightNegative_ShouldFail()
    {
        var command = new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new() { ItemId = 1, RequestedQuantity = 10, UomId = 1, RequestedWeight = -5 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].RequestedWeight");
    }
}

