using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class CustomerDeliveryAddress : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int CustomerId { get; set; }
    public string AddressType { get; set; } = "Shipping";
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public int? StateId { get; set; }
    public string Country { get; set; } = "India";
    public string? Pincode { get; set; }
    public bool IsDefault { get; set; } = false;
}
