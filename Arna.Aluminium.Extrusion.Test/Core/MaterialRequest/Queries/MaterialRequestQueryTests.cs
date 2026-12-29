using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialRequestTests.Queries;

public class MaterialRequestQueryTests
{
    [Fact]
    public async Task GetAllMaterialRequests_ShouldOnlyReturnActiveAndNonDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.MaterialRequest.AddRange(
            new MaterialRequest { BranchId = 1, PlantId = 1, RequestNo = "MR-ACT-1", RequestedByUserId = 1, RequestDate = DateTime.UtcNow, StatusId = 1, IsActive = true, IsDelete = false },
            new MaterialRequest { BranchId = 1, PlantId = 1, RequestNo = "MR-INACT", RequestedByUserId = 1, RequestDate = DateTime.UtcNow, StatusId = 1, IsActive = false, IsDelete = false },
            new MaterialRequest { BranchId = 1, PlantId = 1, RequestNo = "MR-DEL", RequestedByUserId = 1, RequestDate = DateTime.UtcNow, StatusId = 1, IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllMaterialRequestsQueryHandler(context);
        var result = await handler.Handle(new GetAllMaterialRequestsQuery(1, 1), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.RequestNo == "MR-DEL");
    }
}

