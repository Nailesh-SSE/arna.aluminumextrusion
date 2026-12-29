using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Queries;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Queries;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public class Module12PackingAndFinishedGoodsTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M12_{Guid.NewGuid():N}")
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
    public async Task PackingSpecification_FullCrud_And_ScopeIsolation()
    {
        await using var ctx = CreateDb();
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(new PackingSpecificationRecordDto
            {
                PackingSpecificationCode = "PS-01", PackingSpecificationName = "Export Bundle",
                PackingTypeId = 1, PackingBasis = "PIECE", BundleQuantity = 20, BundleQuantityUomId = 1,
                EffectiveFrom = new DateOnly(2026, 1, 1), StatusId = 1
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var other = await new GetAllPackingSpecificationRecordsQueryHandler(ctx)
            .Handle(new GetAllPackingSpecificationRecordsQuery(2, 2, 20), CancellationToken.None);
        Assert.Empty(other);

        var del = await new DeletePackingSpecificationCommandHandler(ctx)
            .Handle(new DeletePackingSpecificationCommand(created.Data, 1, 1, 1), CancellationToken.None);
        Assert.True(del.IsSuccess);
    }

    [Fact]
    public async Task BarcodeLabel_Crud_And_Validator()
    {
        await using var ctx = CreateDb();
        var invalid = new CreateBarcodeLabelCommandValidator().Validate(
            new CreateBarcodeLabelCommand(new BarcodeLabelRecordDto { BarcodeValue = "" }, 1, 1, 1));
        Assert.False(invalid.IsValid);

        var created = await new CreateBarcodeLabelCommandHandler(ctx).Handle(
            new CreateBarcodeLabelCommand(new BarcodeLabelRecordDto
            {
                BarcodeType = "QR", BarcodeValue = "QR-TEST-001", EntityType = "BUNDLE", EntityId = 5,
                LabelType = "PACKAGE", PrintStatus = "PENDING", IsPrimary = true
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(created.IsSuccess);

        var found = await new GetBarcodeLabelByIdQueryHandler(ctx)
            .Handle(new GetBarcodeLabelByIdQuery(created.Data, 1, 1, 10), CancellationToken.None);
        Assert.True(found.IsSuccess);
        Assert.Equal("QR-TEST-001", found.Data!.BarcodeValue);
    }
}
