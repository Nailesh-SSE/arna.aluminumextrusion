using Arna.Aluminium.Extrusion.Application.Common.Mappings.WipAndTraceability;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Queries;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Queries;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Queries;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public class Module08WipAndTraceabilityTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M08_{Guid.NewGuid():N}")
            .Options;
        var ctx = new ApplicationDbContext(opts);
        ctx.Company.AddRange(
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 10, CompanyCode = "HO1", CompanyName = "HO 1", IsActive = true, IsDelete = false },
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 20, CompanyCode = "HO2", CompanyName = "HO 2", IsActive = true, IsDelete = false });
        ctx.Branch.AddRange(
            new BranchEntity { Id = 1, CompanyId = 10, Name = "HO1-Co1", IsActive = true, IsDelete = false },
            new BranchEntity { Id = 2, CompanyId = 20, Name = "HO2-Co2", IsActive = true, IsDelete = false });
        ctx.Plant.AddRange(
            new PlantEntity { Id = 1, BranchId = 1, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false },
            new PlantEntity { Id = 2, BranchId = 2, PlantCode = "P2", PlantName = "Plant 2", IsActive = true, IsDelete = false });
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public async Task ProductionBatchRawMaterial_FullCrud_And_CrossScopeIsolation()
    {
        await using var ctx = CreateDb();
        var dto = new ProductionBatchRawMaterialRecordDto
        {
            ProductionBatchId = 1, RawMaterialLotId = 10, MaterialIssueItemId = 5,
            Quantity = 25, UomId = 1, Weight = 950, ExtrusionRunItemId = 3,
            ConsumptionDateTime = DateTime.UtcNow, IsActive = true
        };

        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx)
            .Handle(new CreateProductionBatchRawMaterialCommand(dto, 1, 1, 1), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var fetched = await new GetProductionBatchRawMaterialByIdQueryHandler(ctx)
            .Handle(new GetProductionBatchRawMaterialByIdQuery(created.Data, 1, 1, 10), CancellationToken.None);
        Assert.True(fetched.IsSuccess);
        Assert.Equal(950m, fetched.Data!.Weight);

        // Cross-scope read denied
        var denied = await new GetProductionBatchRawMaterialByIdQueryHandler(ctx)
            .Handle(new GetProductionBatchRawMaterialByIdQuery(created.Data, 2, 2, 20), CancellationToken.None);
        Assert.False(denied.IsSuccess);

        // Update
        fetched.Data.Weight = 900m;
        var updated = await new UpdateProductionBatchRawMaterialCommandHandler(ctx)
            .Handle(new UpdateProductionBatchRawMaterialCommand(fetched.Data, 1, 1, 1), CancellationToken.None);
        Assert.True(updated.IsSuccess);

        // Cross-scope delete denied
        var deniedDel = await new DeleteProductionBatchRawMaterialCommandHandler(ctx)
            .Handle(new DeleteProductionBatchRawMaterialCommand(created.Data, 2, 2, 2), CancellationToken.None);
        Assert.False(deniedDel.IsSuccess);

        // Soft delete succeeds in own scope
        var deleted = await new DeleteProductionBatchRawMaterialCommandHandler(ctx)
            .Handle(new DeleteProductionBatchRawMaterialCommand(created.Data, 1, 1, 1), CancellationToken.None);
        Assert.True(deleted.IsSuccess);

        var list = await new GetAllProductionBatchRawMaterialRecordsQueryHandler(ctx)
            .Handle(new GetAllProductionBatchRawMaterialRecordsQuery(1, 1, 10), CancellationToken.None);
        Assert.Empty(list);
    }

    [Fact]
    public async Task WipTransfer_ValidatesQuantity_And_IsIdempotentByRequestKey()
    {
        await using var ctx = CreateDb();
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-001",
            ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1,
            Quantity = 100, UomId = 1, Weight = 500, StatusId = 1, ReceivedDateTime = DateTime.UtcNow,
            IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var handler = new CreateWipTransferCommandHandler(ctx);

        // Exceeding available WIP quantity fails
        var over = await handler.Handle(new CreateWipTransferCommand(new CreateWipTransferDto
        {
            SourceWIPBatchId = 1, ToProductionOperationId = 2, TransferQuantity = 150, TransferWeight = 750
        }, 1, 1, 1), CancellationToken.None);
        Assert.False(over.IsSuccess);
        Assert.Contains("exceeds", over.Message);

        // Idempotent RequestKey
        var key = Guid.NewGuid();
        var dto = new CreateWipTransferDto
        {
            SourceWIPBatchId = 1, ToProductionOperationId = 2, TransferQuantity = 60, TransferWeight = 300, RequestKey = key
        };
        var r1 = await handler.Handle(new CreateWipTransferCommand(dto, 1, 1, 1), CancellationToken.None);
        var r2 = await handler.Handle(new CreateWipTransferCommand(dto, 1, 1, 1), CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);
        Assert.Equal(r1.Data, r2.Data);
    }

    [Fact]
    public void Validators_And_Mapper_EnforceRules_And_RoundTrip()
    {
        var createVal = new CreateWIPBatchCommandValidator();
        var bad = createVal.Validate(new CreateWIPBatchCommand(new WIPBatchRecordDto { WIPBatchNo = "", Quantity = -5 }, 0, 0, 0));
        Assert.False(bad.IsValid);

        var delVal = new DeleteScrapRecoveryCommandValidator();
        Assert.False(delVal.Validate(new DeleteScrapRecoveryCommand(0, 1, 1, 1)).IsValid);
        Assert.True(delVal.Validate(new DeleteScrapRecoveryCommand(1, 1, 1, 1)).IsValid);

        var entity = new WIPBatch { Id = 7, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-7", Quantity = 12, Weight = 60, IsActive = true };
        var dto = entity.ToDto();
        Assert.Equal("WIP-7", dto.WIPBatchNo);
        dto.Weight = 55;
        entity.ApplyFrom(dto);
        Assert.Equal(55m, entity.Weight);
    }
}
