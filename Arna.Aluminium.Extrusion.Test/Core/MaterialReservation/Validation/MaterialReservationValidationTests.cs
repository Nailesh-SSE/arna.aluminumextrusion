using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialReservation.Validation;

public class MaterialReservationValidationTests
{
    [Fact]
    public void CreateValidator_WhenValid_ShouldPass()
    {
        var cmd = new CreateMaterialReservationCommand
        {
            Dto = new CreateMaterialReservationDto { MaterialRequestItemId = 1, WarehouseId = 1, ReservedQuantity = 10m }
        };
        Assert.True(new CreateMaterialReservationCommandValidator().Validate(cmd).IsValid);
    }

    [Theory]
    [InlineData(0, 1, 10)]
    [InlineData(1, 0, 10)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, -5)]
    public void CreateValidator_WhenInvalidFields_ShouldFail(int reqItemId, int warehouseId, decimal qty)
    {
        var cmd = new CreateMaterialReservationCommand
        {
            Dto = new CreateMaterialReservationDto { MaterialRequestItemId = reqItemId, WarehouseId = warehouseId, ReservedQuantity = qty }
        };
        Assert.False(new CreateMaterialReservationCommandValidator().Validate(cmd).IsValid);
    }

    [Fact]
    public void AutoAllocateValidator_ValidAndInvalid()
    {
        Assert.True(new AutoAllocateMaterialReservationCommandValidator().Validate(new AutoAllocateMaterialReservationCommand(1, 1)).IsValid);
        Assert.False(new AutoAllocateMaterialReservationCommandValidator().Validate(new AutoAllocateMaterialReservationCommand(0, 1)).IsValid);
        Assert.False(new AutoAllocateMaterialReservationCommandValidator().Validate(new AutoAllocateMaterialReservationCommand(-1, 1)).IsValid);
    }

    [Fact]
    public void CancelValidator_ValidAndInvalid()
    {
        Assert.True(new CancelMaterialReservationCommandValidator().Validate(new CancelMaterialReservationCommand(1, 1)).IsValid);
        Assert.False(new CancelMaterialReservationCommandValidator().Validate(new CancelMaterialReservationCommand(0, 1)).IsValid);
        Assert.False(new CancelMaterialReservationCommandValidator().Validate(new CancelMaterialReservationCommand(-1, 1)).IsValid);
    }
}
