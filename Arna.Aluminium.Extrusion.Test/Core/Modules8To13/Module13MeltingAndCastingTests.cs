using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Queries;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public class Module13MeltingAndCastingTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M13_{Guid.NewGuid():N}")
            .Options;
        var ctx = new ApplicationDbContext(opts);
        ctx.Company.AddRange(
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 10, CompanyCode = "HO1", CompanyName = "HO 1", IsActive = true, IsDelete = false },
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 20, CompanyCode = "HO2", CompanyName = "HO 2", IsActive = true, IsDelete = false });
        ctx.Branch.AddRange(
            new BranchEntity { Id = 1, CompanyId = 10, Name = "Co1", IsActive = true, IsDelete = false },
            new BranchEntity { Id = 2, CompanyId = 20, Name = "Co2", IsActive = true, IsDelete = false });
        ctx.Plant.AddRange(
            new PlantEntity { Id = 1, BranchId = 1, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false },
            new PlantEntity { Id = 2, BranchId = 2, PlantCode = "P2", PlantName = "Plant 2", IsActive = true, IsDelete = false });
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public async Task BilletCastMaster_FullCrud_Validator_And_ScopeIsolation()
    {
        await using var ctx = CreateDb();
        var bad = new CreateBilletCastMasterCommandValidator().Validate(
            new CreateBilletCastMasterCommand(new BilletCastMasterRecordDto { BilletCode = "" }, 1, 1, 1));
        Assert.False(bad.IsValid);

        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(new BilletCastMasterRecordDto
            {
                BilletCode = "BLT-6063-152", AlloyId = 1, DiameterMm = 152, StandardLengthMm = 6000
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Cross-scope blocked
        var denied = await new GetBilletCastMasterByIdQueryHandler(ctx)
            .Handle(new GetBilletCastMasterByIdQuery(created.Data, 2, 2, 20), CancellationToken.None);
        Assert.False(denied.IsSuccess);

        var ok = await new GetBilletCastMasterByIdQueryHandler(ctx)
            .Handle(new GetBilletCastMasterByIdQuery(created.Data, 1, 1, 10), CancellationToken.None);
        Assert.True(ok.IsSuccess);

        ok.Data!.StandardLengthMm = 5800;
        Assert.True((await new UpdateBilletCastMasterCommandHandler(ctx)
            .Handle(new UpdateBilletCastMasterCommand(ok.Data, 1, 1, 1), CancellationToken.None)).IsSuccess);

        Assert.True((await new DeleteBilletCastMasterCommandHandler(ctx)
            .Handle(new DeleteBilletCastMasterCommand(created.Data, 1, 1, 1), CancellationToken.None)).IsSuccess);

        Assert.Empty(await new GetAllBilletCastMasterRecordsQueryHandler(ctx)
            .Handle(new GetAllBilletCastMasterRecordsQuery(1, 1, 10), CancellationToken.None));
    }

    [Fact]
    public async Task MeltingBatch_Blocks_Duplicate_HeatNo_In_Same_Plant()
    {
        await using var ctx = CreateDb();
        var h = new CreateMeltingBatchCommandHandler(ctx);
        var r1 = await h.Handle(new CreateMeltingBatchCommand(new CreateMeltingBatchDto
        {
            HeatNo = "HEAT-900", MachineId = 1, TargetAlloyId = 1, TotalInputWeight = 1000
        }, 1, 1, 1), CancellationToken.None);
        Assert.True(r1.IsSuccess);

        var dup = await h.Handle(new CreateMeltingBatchCommand(new CreateMeltingBatchDto
        {
            HeatNo = "HEAT-900", MachineId = 1, TargetAlloyId = 1, TotalInputWeight = 1000
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(dup.IsSuccess);
        Assert.Contains("already exists", dup.Message);
    }
}
