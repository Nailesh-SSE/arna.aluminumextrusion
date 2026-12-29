using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateMaterialReservationDto
{
    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Material request line item is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid material request item.")]
    public int MaterialRequestItemId { get; set; }

    public int? RawMaterialLotId { get; set; }

    [Required(ErrorMessage = "Warehouse is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a source warehouse.")]
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "Reserved quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Reserved quantity must be greater than zero.")]
    public decimal ReservedQuantity { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Reserved weight must be greater than zero.")]
    public decimal? ReservedWeightKg { get; set; }

    public int StatusId { get; set; }
    public int CreatedBy { get; set; }
}

public class UpdateMaterialReservationDto
{
    [Required(ErrorMessage = "Reservation identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid reservation identifier.")]
    public int Id { get; set; }

    public int? RawMaterialLotId { get; set; }

    [Required(ErrorMessage = "Warehouse is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a warehouse.")]
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "Reserved quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Reserved quantity must be greater than zero.")]
    public decimal ReservedQuantity { get; set; }

    [Range(0.01, 1000000.0, ErrorMessage = "Reserved weight must be greater than zero.")]
    public decimal? ReservedWeightKg { get; set; }

    public int StatusId { get; set; }
    public int UpdatedBy { get; set; }
}
