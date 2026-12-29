using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialReservation.Queries;

public class MaterialReservationQueryTests
{
    [Fact]
    public async Task GetAllMaterialReservations_ShouldFilterByBranchAndPlant_AndExcludeDeleted()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        ctx.MaterialReservation.AddRange(
            new Domain.Entities.Core.MaterialReservation { Id = 1, BranchId = 1, PlantId = 1, MaterialRequestItemId = 1, WarehouseId = 1, ReservedQuantity = 10, StatusId = 1, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.MaterialReservation { Id = 2, BranchId = 2, PlantId = 2, MaterialRequestItemId = 2, WarehouseId = 2, ReservedQuantity = 20, StatusId = 1, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.MaterialReservation { Id = 3, BranchId = 1, PlantId = 1, MaterialRequestItemId = 3, WarehouseId = 1, ReservedQuantity = 30, StatusId = 1, IsActive = false, IsDelete = true });
        await ctx.SaveChangesAsync();

        var b1 = await new GetAllMaterialReservationsQueryHandler(ctx).Handle(new GetAllMaterialReservationsQuery(BranchId: 1, PlantId: 1), CancellationToken.None);
        Assert.Single(b1);
        Assert.Equal(1, b1[0].Id);
    }

    [Fact]
    public async Task GetMaterialReservationById_WhenMissingOrDeleted_ReturnsNull()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        ctx.MaterialReservation.Add(new Domain.Entities.Core.MaterialReservation { Id = 10, BranchId = 1, PlantId = 1, MaterialRequestItemId = 1, WarehouseId = 1, ReservedQuantity = 5, StatusId = 1, IsActive = true, IsDelete = true });
        await ctx.SaveChangesAsync();

        Assert.Null(await new GetMaterialReservationByIdQueryHandler(ctx).Handle(new GetMaterialReservationByIdQuery(10), CancellationToken.None));
        Assert.Null(await new GetMaterialReservationByIdQueryHandler(ctx).Handle(new GetMaterialReservationByIdQuery(999999), CancellationToken.None));
    }
}
