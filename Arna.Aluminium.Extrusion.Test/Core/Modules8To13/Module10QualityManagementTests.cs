using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Queries;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public class Module10QualityManagementTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M10_{Guid.NewGuid():N}")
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
    public async Task ProductionQualityCheck_Uses_Dedicated_Table_Separate_From_Inward_QualityCheck()
    {
        await using var ctx = CreateDb();
        ctx.QualityCheck.Add(new QualityCheck
        {
            Id = 1, BranchId = 1, PlantId = 1, CheckNo = "INW-101", CheckType = "INWARD_MATERIAL",
            StatusId = 1, CheckDate = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var save = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto
            {
                SubjectType = "AGEING", ProductionBatchId = 5, InspectedQuantity = 40, InspectedWeight = 160
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(save.IsSuccess);

        // Verify physically stored in ProductionQualityCheck, NOT QualityCheck
        Assert.Equal(1, await ctx.ProductionQualityCheck.CountAsync());
        Assert.Equal(1, await ctx.QualityCheck.CountAsync());

        var comp = await new CompleteProductionQualityCheckCommandHandler(ctx).Handle(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto
            {
                QualityCheckId = save.Data, OverallResult = "CONDITIONAL", Remarks = "Approved under deviation"
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(comp.IsSuccess);

        var prodList = await new GetAllProductionQualityChecksQueryHandler(ctx)
            .Handle(new GetAllProductionQualityChecksQuery(1, 1, 10), CancellationToken.None);
        Assert.Single(prodList);
        Assert.Equal("CONDITIONAL", prodList[0].OverallResult);

        var inwList = await new GetAllQualityChecksQueryHandler(ctx)
            .Handle(new GetAllQualityChecksQuery(1, 1), CancellationToken.None);
        Assert.Single(inwList);
        Assert.Equal("INW-101", inwList[0].CheckNo);
    }

    [Fact]
    public async Task QualityPlan_Rejects_Overlapping_Approved_EffectiveDates()
    {
        await using var ctx = CreateDb();
        var h = new CreateQualityPlanCommandHandler(ctx);
        var p1 = await h.Handle(new CreateQualityPlanCommand(new CreateQualityPlanDto
        {
            QualityPlanCode = "QP-1", ProfileId = 10, VersionNo = 1,
            EffectiveFrom = new DateOnly(2026, 1, 1), EffectiveTo = new DateOnly(2026, 12, 31),
            ActivateImmediately = true
        }, 1, 1, 1), CancellationToken.None);
        Assert.True(p1.IsSuccess);

        var pOverlap = await h.Handle(new CreateQualityPlanCommand(new CreateQualityPlanDto
        {
            QualityPlanCode = "QP-2", ProfileId = 10, VersionNo = 2,
            EffectiveFrom = new DateOnly(2026, 6, 1), EffectiveTo = new DateOnly(2027, 5, 31),
            ActivateImmediately = true
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(pOverlap.IsSuccess);
        Assert.Contains("overlaps", pOverlap.Message);
    }

    [Fact]
    public async Task QualityParameter_Crud_And_ProductionQc_Validators()
    {
        await using var ctx = CreateDb();
        var badSave = new SaveProductionQualityCheckCommandValidator().Validate(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = "INVALID" }, 1, 1, 1));
        Assert.False(badSave.IsValid);

        var badComp = new CompleteProductionQualityCheckCommandValidator().Validate(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto { QualityCheckId = 1, OverallResult = "UNKNOWN" }, 1, 1, 1));
        Assert.False(badComp.IsValid);

        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(new QualityParameterMasterRecordDto
            {
                ParameterCode = "WALL", ParameterName = "Wall Thickness", ParameterType = "NUMERIC"
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var list = await new GetAllQualityParameterMasterRecordsQueryHandler(ctx)
            .Handle(new GetAllQualityParameterMasterRecordsQuery(1, 1, 10), CancellationToken.None);
        Assert.Single(list);
    }
}
