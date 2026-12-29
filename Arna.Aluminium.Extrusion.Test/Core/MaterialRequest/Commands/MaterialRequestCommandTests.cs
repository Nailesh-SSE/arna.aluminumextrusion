using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialRequestTests.Commands;

public class MaterialRequestCommandTests
{
    [Fact]
    public async Task CreateMaterialRequest_WithValidItems_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var handler = new CreateMaterialRequestCommandHandler(context);
        var dto = new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestNo = "MR-UNIT-01",
            RequestedByUserId = 1,
            RequestDate = DateTime.UtcNow,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = 1,
                    RequestedQuantity = 15m,
                    UomId = 1,
                    Priority = 1
                }
            }
        };

        var result = await handler.Handle(new CreateMaterialRequestCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var request = await context.MaterialRequest.FirstAsync(m => m.Id == result.Data);
        Assert.Equal("MR-UNIT-01", request.RequestNo);
        var reqItems = await context.MaterialRequestItem.Where(mi => mi.MaterialRequestId == request.Id).ToListAsync();
        Assert.Single(reqItems);
    }

    [Fact]
    public async Task DeleteMaterialRequest_WhenValid_SetsIsDeleteTrueAndIsActiveFalse()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var createHandler = new CreateMaterialRequestCommandHandler(context);
        var createResult = await createHandler.Handle(new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = 1,
            PlantId = 1,
            RequestNo = "MR-DEL-01",
            RequestedByUserId = 1,
            RequestDate = DateTime.UtcNow,
            StatusId = 1,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new() { LineNo = 1, ItemId = 1, RequestedQuantity = 5, UomId = 1 }
            }
        }), CancellationToken.None);

        var deleteHandler = new DeleteMaterialRequestCommandHandler(context);
        var delResult = await deleteHandler.Handle(new DeleteMaterialRequestCommand(createResult.Data, 1), CancellationToken.None);

        Assert.True(delResult.IsSuccess);

        var req = await context.MaterialRequest.FirstAsync(m => m.Id == createResult.Data);
        Assert.True(req.IsDelete);
        Assert.False(req.IsActive); // MANDATORY RULE

        var items = await context.MaterialRequestItem.Where(i => i.MaterialRequestId == req.Id).ToListAsync();
        Assert.All(items, i => { Assert.True(i.IsDelete); Assert.False(i.IsActive); });
    }

    [Fact]
    public async Task DeleteMaterialRequest_WhenIssuesExist_ShouldBeBlocked()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var mr = new MaterialRequest
        {
            BranchId = 1,
            PlantId = 1,
            RequestNo = "MR-LOCKED-01",
            RequestedByUserId = 1,
            RequestDate = DateTime.UtcNow,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.MaterialRequest.Add(mr);
        await context.SaveChangesAsync();

        var issuedStatus = new Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster
        {
            BranchId = 1,
            StatusGroup = "MATERIAL_ISSUE",
            StatusCode = "ISSUED",
            StatusName = "Issued",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(issuedStatus);
        await context.SaveChangesAsync();

        context.MaterialIssue.Add(new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-BLOCK-DEL",
            MaterialRequestId = mr.Id,
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = issuedStatus.Id,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteMaterialRequestCommandHandler(context);
        var delResult = await deleteHandler.Handle(new DeleteMaterialRequestCommand(mr.Id, 1), CancellationToken.None);

        Assert.False(delResult.IsSuccess);
        Assert.Contains("material issues exist", delResult.Message);
    }
}
