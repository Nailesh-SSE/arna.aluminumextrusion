using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Supplier : BaseEntity
{
    public int? CompanyId { get; set; }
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
}

