using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Queries;
using Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Queries;
using Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Queries;
using Arna.Aluminium.Extrusion.Application.Core.JobCard.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionRejection.Queries;
using Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Module07UserIsolationTests
{
    [Fact]
    public async Task AllModule07Queries_FilterByUserId_IsolatesPerOperator_AndAdminSeesAll()
    {
        using var db = await TestDbContextFactory.CreateAsync();

        db.Users.AddRange(
            new Users { Id = 101, BranchId = 1, FirstName = "Op", LastName = "One", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new Users { Id = 102, BranchId = 1, FirstName = "Op", LastName = "Two", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );

        db.ProductionOperation.AddRange(
            new ProductionOperation { Id = 501, BranchId = 1, PlantId = 1, ProductionOrderItemId = 1, SequenceNo = 1, ProcessId = 1, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new ProductionOperation { Id = 502, BranchId = 1, PlantId = 1, ProductionOrderItemId = 1, SequenceNo = 2, ProcessId = 1, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );
        db.ProductionOperationOperator.Add(
            new ProductionOperationOperator { Id = 601, BranchId = 1, PlantId = 1, ProductionOperationId = 501, UserId = 101, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );

        db.JobCard.AddRange(
            new JobCard { Id = 701, BranchId = 1, PlantId = 1, ProductionOrderId = 1, JobCardNo = "JC-101", AssignedUserId = 101, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new JobCard { Id = 702, BranchId = 1, PlantId = 1, ProductionOrderId = 1, JobCardNo = "JC-102", AssignedUserId = 102, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );
        db.JobCardWorker.Add(
            new JobCardWorker { Id = 751, BranchId = 1, PlantId = 1, JobCardId = 702, ProductionOperationId = 502, UserId = 102, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );

        db.BilletHeatingCharge.AddRange(
            new BilletHeatingCharge { Id = 801, BranchId = 1, PlantId = 1, ChargeNo = "BH-101", ProductionOrderId = 1, OperatorUserId = 101, ChargeWeight = 100, ChargeWeightUomId = 1, StatusId = 1, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new BilletHeatingCharge { Id = 802, BranchId = 1, PlantId = 1, ChargeNo = "BH-102", ProductionOrderId = 1, OperatorUserId = 102, ChargeWeight = 100, ChargeWeightUomId = 1, StatusId = 1, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        db.ExtrusionRun.AddRange(
            new ExtrusionRun { Id = 901, BranchId = 1, PlantId = 1, RunNo = "ER-101", PressMachineId = 1, DieId = 1, OperatorUserId = 101, StatusId = 1, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new ExtrusionRun { Id = 902, BranchId = 1, PlantId = 1, RunNo = "ER-102", PressMachineId = 1, DieId = 1, OperatorUserId = 102, StatusId = 1, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        db.CoolingLog.AddRange(
            new CoolingLog { Id = 1001, BranchId = 1, PlantId = 1, ProductionOperationId = 501, ExtrusionRunId = 901, OperatorUserId = 101, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new CoolingLog { Id = 1002, BranchId = 1, PlantId = 1, ProductionOperationId = 502, ExtrusionRunId = 902, OperatorUserId = 102, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        db.StretchingLog.AddRange(
            new StretchingLog { Id = 1101, BranchId = 1, PlantId = 1, ExtrusionRunId = 901, MachineId = 1, ProductionOperationId = 501, OperatorUserId = 101, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new StretchingLog { Id = 1102, BranchId = 1, PlantId = 1, ExtrusionRunId = 902, MachineId = 1, ProductionOperationId = 502, OperatorUserId = 102, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        db.CuttingLog.AddRange(
            new CuttingLog { Id = 1201, BranchId = 1, PlantId = 1, ProductionOperationId = 501, MachineId = 1, OperatorUserId = 101, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new CuttingLog { Id = 1202, BranchId = 1, PlantId = 1, ProductionOperationId = 502, MachineId = 1, OperatorUserId = 102, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        db.ProductionOutput.AddRange(
            new ProductionOutput { Id = 1301, BranchId = 1, PlantId = 1, ProductionBatchId = 1, ProductionOperationId = 501, OperatorUserId = 101, Quantity = 10, UomId = 1, Weight = 50, StatusId = 1, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new ProductionOutput { Id = 1302, BranchId = 1, PlantId = 1, ProductionBatchId = 1, ProductionOperationId = 502, OperatorUserId = 102, Quantity = 20, UomId = 1, Weight = 90, StatusId = 1, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        db.ProductionRejection.AddRange(
            new ProductionRejection { Id = 1401, BranchId = 1, PlantId = 1, ProductionOperationId = 501, OperatorUserId = 101, ReasonCodeId = 1, RejectedQuantity = 1, UomId = 1, RejectedWeight = 5, CreatedBy = 101, CreatedOn = DateTime.UtcNow },
            new ProductionRejection { Id = 1402, BranchId = 1, PlantId = 1, ProductionOperationId = 502, OperatorUserId = 102, ReasonCodeId = 1, RejectedQuantity = 2, UomId = 1, RejectedWeight = 8, CreatedBy = 102, CreatedOn = DateTime.UtcNow }
        );

        await db.SaveChangesAsync();

        var opUser101 = await new GetAllProductionOperationsQueryHandler(db).Handle(new GetAllProductionOperationsQuery(1, 1, null, 101), CancellationToken.None);
        var opAdmin = await new GetAllProductionOperationsQueryHandler(db).Handle(new GetAllProductionOperationsQuery(1, 1, null, null), CancellationToken.None);
        Assert.Single(opUser101);
        Assert.Equal(501, opUser101[0].Id);
        Assert.Equal(2, opAdmin.Count);

        var jcUser101 = await new GetAllJobCardsQueryHandler(db).Handle(new GetAllJobCardsQuery(1, 1, null, 101), CancellationToken.None);
        var jcAdmin = await new GetAllJobCardsQueryHandler(db).Handle(new GetAllJobCardsQuery(1, 1, null, null), CancellationToken.None);
        Assert.Single(jcUser101);
        Assert.Equal(701, jcUser101[0].Id);
        Assert.Equal(2, jcAdmin.Count);

        var bhUser101 = await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, 1, null, 101), CancellationToken.None);
        var bhAdmin = await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, 1, null, null), CancellationToken.None);
        Assert.Single(bhUser101);
        Assert.Equal(801, bhUser101[0].Id);
        Assert.Equal(2, bhAdmin.Count);

        var erUser101 = await new GetAllExtrusionRunsQueryHandler(db).Handle(new GetAllExtrusionRunsQuery(1, 1, null, 101), CancellationToken.None);
        Assert.Single(erUser101);
        Assert.Equal(901, erUser101[0].Id);

        var clUser101 = await new GetAllCoolingLogsQueryHandler(db).Handle(new GetAllCoolingLogsQuery(1, 1, null, 101), CancellationToken.None);
        Assert.Single(clUser101);
        Assert.Equal(1001, clUser101[0].Id);

        var slUser101 = await new GetAllStretchingLogsQueryHandler(db).Handle(new GetAllStretchingLogsQuery(1, 1, null, 101), CancellationToken.None);
        Assert.Single(slUser101);
        Assert.Equal(1101, slUser101[0].Id);

        var cutUser101 = await new GetAllCuttingLogsQueryHandler(db).Handle(new GetAllCuttingLogsQuery(1, 1, null, 101), CancellationToken.None);
        var cutAdmin = await new GetAllCuttingLogsQueryHandler(db).Handle(new GetAllCuttingLogsQuery(1, 1, null, null), CancellationToken.None);
        Assert.Single(cutUser101);
        Assert.Equal(1201, cutUser101[0].Id);
        Assert.Equal(2, cutAdmin.Count);

        var outUser101 = await new GetAllProductionOutputsQueryHandler(db).Handle(new GetAllProductionOutputsQuery(1, 1, null, 101), CancellationToken.None);
        var outAdmin = await new GetAllProductionOutputsQueryHandler(db).Handle(new GetAllProductionOutputsQuery(1, 1, null, null), CancellationToken.None);
        Assert.Single(outUser101);
        Assert.Equal(1301, outUser101[0].Id);
        Assert.Equal(2, outAdmin.Count);

        var rejUser101 = await new GetAllProductionRejectionsQueryHandler(db).Handle(new GetAllProductionRejectionsQuery(1, 1, null, 101), CancellationToken.None);
        var rejAdmin = await new GetAllProductionRejectionsQueryHandler(db).Handle(new GetAllProductionRejectionsQuery(1, 1, null, null), CancellationToken.None);
        Assert.Single(rejUser101);
        Assert.Equal(1401, rejUser101[0].Id);
        Assert.Equal(2, rejAdmin.Count);
    }

    [Fact]
    public async Task ResolveOperatorFilterUserIdAsync_ReturnsNullForAdmins_AndUserIdForRegularUsers()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        db.Role.AddRange(
            new Role { Id = 20, RoleName = "Admin", RoleLevel = 2, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new Role { Id = 21, RoleName = "User", RoleLevel = 4, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );
        db.Users.AddRange(
            new Users { Id = 101, BranchId = 1, FirstName = "Admin", LastName = "One", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new Users { Id = 102, BranchId = 1, FirstName = "Regular", LastName = "Two", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );
        db.UsersInRole.AddRange(
            new UsersInRole { Id = 201, UserId = 101, RoleId = 20, BranchId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow },
            new UsersInRole { Id = 202, UserId = 102, RoleId = 21, BranchId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();

        var services = new ServiceCollection().AddSingleton(db).BuildServiceProvider();

        var adminCtx = new DefaultHttpContext { RequestServices = services };
        adminCtx.Request.Headers["X-User-Id"] = "101";
        adminCtx.Request.Headers["X-User-Role-Id"] = "20";
        Assert.Null(await adminCtx.Request.ResolveOperatorFilterUserIdAsync());

        var userCtx = new DefaultHttpContext { RequestServices = services };
        userCtx.Request.Headers["X-User-Id"] = "102";
        userCtx.Request.Headers["X-User-Role-Id"] = "21";
        Assert.Equal(102, await userCtx.Request.ResolveOperatorFilterUserIdAsync());

        // Spoofed admin role header for a regular user must still be filtered to that user
        var spoofCtx = new DefaultHttpContext { RequestServices = services };
        spoofCtx.Request.Headers["X-User-Id"] = "102";
        spoofCtx.Request.Headers["X-User-Role-Id"] = "20";
        Assert.Equal(102, await spoofCtx.Request.ResolveOperatorFilterUserIdAsync());

        var globalCtx = new DefaultHttpContext { RequestServices = services };
        globalCtx.Request.Headers["X-User-Id"] = "102";
        globalCtx.Request.Headers["X-User-Role-Id"] = "21";
        globalCtx.Request.Headers["X-Is-Global"] = "true";
        Assert.Null(await globalCtx.Request.ResolveOperatorFilterUserIdAsync());
    }
}
