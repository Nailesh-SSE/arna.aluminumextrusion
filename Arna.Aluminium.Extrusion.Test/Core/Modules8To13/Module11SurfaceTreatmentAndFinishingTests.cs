using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public class Module11SurfaceTreatmentAndFinishingTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M11_{Guid.NewGuid():N}")
            .Options;
        var ctx = new ApplicationDbContext(opts);
        ctx.Company.Add(new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 10, CompanyCode = "HO1", CompanyName = "HO 1", IsActive = true, IsDelete = false });
        ctx.Branch.Add(new BranchEntity { Id = 1, CompanyId = 10, Name = "Co1", IsActive = true, IsDelete = false });
        ctx.Plant.Add(new PlantEntity { Id = 1, BranchId = 1, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false });
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public async Task SurfaceTreatmentOrder_Requires_Vendor_When_Outsourced_And_Is_Idempotent()
    {
        await using var ctx = CreateDb();
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-S1",
            ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, Quantity = 30, UomId = 1, Weight = 150,
            StatusId = 1, ReceivedDateTime = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var h = new CreateSurfaceTreatmentOrderCommandHandler(ctx);
        var noVendor = await h.Handle(new CreateSurfaceTreatmentOrderCommand(new CreateSurfaceTreatmentOrderDto
        {
            FinishMasterId = 1, TreatmentMasterId = 1, ProductionOperationId = 1, IsOutsourced = true,
            Items = [new CreateSurfaceTreatmentItemDto { SourceWIPBatchId = 1, InputQuantity = 30, InputWeight = 150 }]
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(noVendor.IsSuccess);
        Assert.Contains("VendorSupplierId", noVendor.Message);

        var key = Guid.NewGuid();
        var dto = new CreateSurfaceTreatmentOrderDto
        {
            FinishMasterId = 1, TreatmentMasterId = 1, ProductionOperationId = 1, IsOutsourced = true, VendorSupplierId = 7, RequestKey = key,
            Items = [new CreateSurfaceTreatmentItemDto { SourceWIPBatchId = 1, InputQuantity = 30, InputWeight = 150 }]
        };
        var r1 = await h.Handle(new CreateSurfaceTreatmentOrderCommand(dto, 1, 1, 1), CancellationToken.None);
        var r2 = await h.Handle(new CreateSurfaceTreatmentOrderCommand(dto, 1, 1, 1), CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);
        Assert.Equal(r1.Data, r2.Data);
    }

    [Fact]
    public async Task SurfaceTreatmentProcessLog_Crud_And_Validator()
    {
        await using var ctx = CreateDb();
        var bad = new CreateSurfaceTreatmentProcessLogCommandValidator().Validate(
            new CreateSurfaceTreatmentProcessLogCommand(new SurfaceTreatmentProcessLogRecordDto(), 0, 1, 1));
        Assert.False(bad.IsValid);

        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(new SurfaceTreatmentProcessLogRecordDto
            {
                SurfaceTreatmentOrderId = 1, SurfaceTreatmentItemId = 1, TreatmentMasterId = 1, SequenceNo = 1, StatusId = 1
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var rows = await new GetAllSurfaceTreatmentProcessLogRecordsQueryHandler(ctx)
            .Handle(new GetAllSurfaceTreatmentProcessLogRecordsQuery(1, 1, 10), CancellationToken.None);
        Assert.Single(rows);

        var del = await new DeleteSurfaceTreatmentProcessLogCommandHandler(ctx)
            .Handle(new DeleteSurfaceTreatmentProcessLogCommand(created.Data, 1, 1, 1), CancellationToken.None);
        Assert.True(del.IsSuccess);
    }
}
