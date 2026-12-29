using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateSalesOrderDto
{
    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Manufacturing plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Sales order number is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Order number must be between 2 and 50 characters.")]
    public string OrderNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid customer.")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Shipping destination is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid delivery destination.")]
    public int ShipToAddressId { get; set; }

    [StringLength(50, ErrorMessage = "Customer PO Number cannot exceed 50 characters.")]
    public string? CustomerPONo { get; set; }

    public DateTime? CustomerPODate { get; set; }

    [StringLength(100, ErrorMessage = "Payment terms cannot exceed 100 characters.")]
    public string? PaymentTerms { get; set; }

    [StringLength(100, ErrorMessage = "Delivery terms cannot exceed 100 characters.")]
    public string? DeliveryTerms { get; set; }

    [Range(0.0, 50.0, ErrorMessage = "Tolerance must be between 0% and 50%.")]
    public decimal? TolerancePercent { get; set; }

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }

    [Required(ErrorMessage = "Order date is required.")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow.Date;

    public DateTime? RequiredDeliveryDate { get; set; }

    [Required(ErrorMessage = "Order status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an order status.")]
    public int StatusId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;

    public List<CreateSalesOrderItemDto> Items { get; set; } = new();
}

public class UpdateSalesOrderDto
{
    [Required(ErrorMessage = "Order identifier is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid order identifier.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch.")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Manufacturing plant is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plant.")]
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Sales order number is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Order number must be between 2 and 50 characters.")]
    public string OrderNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid customer.")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Shipping destination is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid delivery destination.")]
    public int ShipToAddressId { get; set; }

    [StringLength(50, ErrorMessage = "Customer PO Number cannot exceed 50 characters.")]
    public string? CustomerPONo { get; set; }

    public DateTime? CustomerPODate { get; set; }

    [StringLength(100, ErrorMessage = "Payment terms cannot exceed 100 characters.")]
    public string? PaymentTerms { get; set; }

    [StringLength(100, ErrorMessage = "Delivery terms cannot exceed 100 characters.")]
    public string? DeliveryTerms { get; set; }

    [Range(0.0, 50.0, ErrorMessage = "Tolerance must be between 0% and 50%.")]
    public decimal? TolerancePercent { get; set; }

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }

    [Required(ErrorMessage = "Order date is required.")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow.Date;

    public DateTime? RequiredDeliveryDate { get; set; }

    [Required(ErrorMessage = "Order status is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an order status.")]
    public int StatusId { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;

    public List<UpdateSalesOrderItemDto> Items { get; set; } = new();
}

public class CreateSalesOrderItemDto
{
    public int LineNo { get; set; }

    [Required(ErrorMessage = "Product / Item is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid product/item.")]
    public int ItemId { get; set; }

    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TemperId { get; set; }
    public int? FinishMasterId { get; set; }

    [Range(100.0, 15000.0, ErrorMessage = "Extrusion length must be between 100 mm and 15,000 mm.")]
    public decimal? RequiredLengthMm { get; set; }

    [Required(ErrorMessage = "Order quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Order quantity must be greater than zero.")]
    public decimal OrderQuantity { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [StringLength(500, ErrorMessage = "Customer specification cannot exceed 500 characters.")]
    public string? CustomerSpecification { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public int StatusId { get; set; }

    [StringLength(50, ErrorMessage = "Drawing revision cannot exceed 50 characters.")]
    public string? DrawingRevision { get; set; }

    [StringLength(500, ErrorMessage = "Drawing document path cannot exceed 500 characters.")]
    public string? DrawingDocumentPath { get; set; }

    [Range(1, 1000000, ErrorMessage = "Piece count must be at least 1.")]
    public int? PieceCount { get; set; }

    public decimal? TheoreticalWeightPerPieceKg { get; set; }
    public decimal? TotalWeightKg { get; set; }

    [Range(0.0, 1000000.0, ErrorMessage = "Unit price cannot be negative.")]
    public decimal UnitPrice { get; set; }

    [Range(0.0, 100.0, ErrorMessage = "Tax percentage must be between 0% and 100%.")]
    public decimal TaxPercent { get; set; }

    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateSalesOrderItemDto
{
    public int Id { get; set; }
    public int LineNo { get; set; }

    [Required(ErrorMessage = "Product / Item is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid product/item.")]
    public int ItemId { get; set; }

    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TemperId { get; set; }
    public int? FinishMasterId { get; set; }

    [Range(100.0, 15000.0, ErrorMessage = "Extrusion length must be between 100 mm and 15,000 mm.")]
    public decimal? RequiredLengthMm { get; set; }

    [Required(ErrorMessage = "Order quantity is required.")]
    [Range(0.01, 1000000.0, ErrorMessage = "Order quantity must be greater than zero.")]
    public decimal OrderQuantity { get; set; }

    [Required(ErrorMessage = "UOM is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid UOM.")]
    public int UomId { get; set; }

    [StringLength(500, ErrorMessage = "Customer specification cannot exceed 500 characters.")]
    public string? CustomerSpecification { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    public int StatusId { get; set; }

    [StringLength(50, ErrorMessage = "Drawing revision cannot exceed 50 characters.")]
    public string? DrawingRevision { get; set; }

    [StringLength(500, ErrorMessage = "Drawing document path cannot exceed 500 characters.")]
    public string? DrawingDocumentPath { get; set; }

    [Range(1, 1000000, ErrorMessage = "Piece count must be at least 1.")]
    public int? PieceCount { get; set; }

    public decimal? TheoreticalWeightPerPieceKg { get; set; }
    public decimal? TotalWeightKg { get; set; }

    [Range(0.0, 1000000.0, ErrorMessage = "Unit price cannot be negative.")]
    public decimal UnitPrice { get; set; }

    [Range(0.0, 100.0, ErrorMessage = "Tax percentage must be between 0% and 100%.")]
    public decimal TaxPercent { get; set; }

    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}
