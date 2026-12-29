using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using FluentValidation.TestHelper;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialIssueTests.Validation;

public class MaterialIssueValidationTests
{
    private readonly CreateMaterialIssueCommandValidator _createValidator = new();
    private readonly UpdateMaterialIssueCommandValidator _updateValidator = new();

    [Fact]
    public void CreateMaterialIssue_WhenIssuedByUserIdZero_ShouldFail()
    {
        var command = new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssuedByUserId = 0,
            StatusId = 1,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new() { ItemId = 1, WarehouseId = 1, IssuedQuantity = 10, UomId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.IssuedByUserId);
    }

    [Fact]
    public void CreateMaterialIssue_WhenItemsEmpty_ShouldFail()
    {
        var command = new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssuedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialIssueItemDto>()
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Items);
    }

    [Fact]
    public void CreateMaterialIssue_WhenLineItemQuantityZeroOrNegative_ShouldFail()
    {
        var command = new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssuedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new() { ItemId = 1, WarehouseId = 1, IssuedQuantity = 0, UomId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].IssuedQuantity");
    }

    [Fact]
    public void CreateMaterialIssue_WhenLineItemWarehouseZero_ShouldFail()
    {
        var command = new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssuedByUserId = 1,
            StatusId = 1,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new() { ItemId = 1, WarehouseId = 0, IssuedQuantity = 10, UomId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor("Dto.Items[0].WarehouseId");
    }

    [Fact]
    public void CreateMaterialIssue_WhenValid_ShouldPass()
    {
        var command = new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = 1,
            PlantId = 1,
            IssuedByUserId = 1,
            StatusId = 1,
            MaterialRequestId = 1,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new() { ItemId = 1, WarehouseId = 1, IssuedQuantity = 10, UomId = 1 }
            }
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateMaterialIssue_WhenIdZero_ShouldFail()
    {
        var command = new UpdateMaterialIssueCommand(new UpdateMaterialIssueDto
        {
            Id = 0,
            BranchId = 1,
            PlantId = 1,
            StatusId = 1,
            MaterialRequestId = 1
        });

        var result = _updateValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Id);
    }

    [Fact]
    public void UpdateMaterialIssue_WhenValid_ShouldPass()
    {
        var command = new UpdateMaterialIssueCommand(new UpdateMaterialIssueDto
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            StatusId = 1,
            MaterialRequestId = 1
        });

        var result = _updateValidator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}

