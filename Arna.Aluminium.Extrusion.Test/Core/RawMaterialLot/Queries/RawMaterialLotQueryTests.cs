using Arna.Aluminium.Extrusion.Application.Core.RawMaterialLot.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.RawMaterialLotTests.Queries;

public class RawMaterialLotQueryTests
{
    [Fact]
    public async Task GetAllLots_ShouldOnlyReturnActiveNonDeletedLots()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.RawMaterialLot.AddRange(
            new RawMaterialLot { BranchId = 1, PlantId = 1, LotNumber = "LOT-ACT-1", HeatNumber = "H1", ItemId = 1, AlloyId = 1, ReceivedPieces = 20, CurrentPieces = 20, StatusId = 1, IsActive = true, IsDelete = false },
            new RawMaterialLot { BranchId = 1, PlantId = 1, LotNumber = "LOT-INACT", HeatNumber = "H2", ItemId = 1, AlloyId = 1, ReceivedPieces = 20, CurrentPieces = 20, StatusId = 1, IsActive = false, IsDelete = false },
            new RawMaterialLot { BranchId = 1, PlantId = 1, LotNumber = "LOT-DEL", HeatNumber = "H3", ItemId = 1, AlloyId = 1, ReceivedPieces = 20, CurrentPieces = 20, StatusId = 1, IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllRawMaterialLotsQueryHandler(context);
        var result = await handler.Handle(new GetAllRawMaterialLotsQuery(1, 1), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("LOT-ACT-1", result[0].LotNumber);
    }

    [Fact]
    public async Task GetLotById_WhenFound_ReturnsAccurateLotDetails()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var lot = new RawMaterialLot
        {
            BranchId = 1,
            PlantId = 1,
            LotNumber = "LOT-BYID-01",
            HeatNumber = "HEAT-999",
            ItemId = 1,
            AlloyId = 1,
            DiameterMm = 178m,
            ReceivedPieces = 50,
            CurrentPieces = 35,
            ReceivedWeightKg = 2000,
            CurrentWeightKg = 1400,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.RawMaterialLot.Add(lot);
        await context.SaveChangesAsync();

        var handler = new GetRawMaterialLotByIdQueryHandler(context);
        var result = await handler.Handle(new GetRawMaterialLotByIdQuery(lot.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("LOT-BYID-01", result.LotNumber);
        Assert.Equal("HEAT-999", result.HeatNumber);
        Assert.Equal(35m, result.CurrentPieces);
        Assert.Equal(1400m, result.CurrentWeightKg);
    }
}

