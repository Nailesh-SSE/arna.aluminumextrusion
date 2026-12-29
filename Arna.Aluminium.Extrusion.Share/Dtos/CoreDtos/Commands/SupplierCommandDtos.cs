namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateSupplierDto
{
    public int BranchId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? GstNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? PaymentTerms { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
}

public class UpdateSupplierDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? GstNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? PaymentTerms { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;
}

