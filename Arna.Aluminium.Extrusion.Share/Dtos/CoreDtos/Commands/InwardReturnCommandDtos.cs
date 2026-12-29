using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateInwardReturnItemDto
{
    public int LineNo { get; set; }
    public int? QualityCheckItemId { get; set; }
    public int? RawMaterialLotId { get; set; }

    [Range(0.0001, 10000000.0, ErrorMessage = "Return quantity must be greater than zero.")]
    public decimal ReturnQuantity { get; set; }

    [Range(0, 10000000.0, ErrorMessage = "Return weight cannot be negative.")]
    public decimal? ReturnWeightKg { get; set; }

    public int? ReasonCodeId { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }
}

public class CreateInwardReturnDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Branch is required.")]
    public int BranchId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Plant is required.")]
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Return number is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string ReturnNo { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string ReturnType { get; set; } = "MATERIAL_RETURN";

    public int? QualityCheckId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Supplier is required.")]
    public int SupplierId { get; set; }

    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

    [StringLength(50)]
    public string? VehicleNumber { get; set; }

    [StringLength(50)]
    public string? GatePassNo { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    public int CreatedBy { get; set; } = 1;
    public List<CreateInwardReturnItemDto> Items { get; set; } = new();
}

public class ApproveInwardReturnDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Range(1, int.MaxValue)]
    public int BranchId { get; set; }
    public int ApprovedByUserId { get; set; } = 1;
    [StringLength(500)]
    public string? Remarks { get; set; }
}

public class DispatchInwardReturnDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Range(1, int.MaxValue)]
    public int BranchId { get; set; }
    public DateTime DispatchedDate { get; set; } = DateTime.UtcNow;
    [StringLength(50)]
    public string? VehicleNumber { get; set; }
    [StringLength(50)]
    public string? GatePassNo { get; set; }
    [StringLength(500)]
    public string? Remarks { get; set; }
    public int UpdatedBy { get; set; } = 1;
}

public class MarkInwardReturnReplacedDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Range(1, int.MaxValue)]
    public int BranchId { get; set; }
    public int? ReplacementGrnId { get; set; }
    [StringLength(500)]
    public string? Remarks { get; set; }
    public int UpdatedBy { get; set; } = 1;
}

public class CancelInwardReturnDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Range(1, int.MaxValue)]
    public int BranchId { get; set; }
    [StringLength(500)]
    public string? Remarks { get; set; }
    public int UpdatedBy { get; set; } = 1;
}
