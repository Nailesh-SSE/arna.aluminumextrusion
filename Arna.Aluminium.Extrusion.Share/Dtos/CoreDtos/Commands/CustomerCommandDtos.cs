using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateCustomerDto
{
    public int BranchId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNo { get; set; }
    public string? GSTNo { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
    public List<CreateCustomerDeliveryAddressDto> Addresses { get; set; } = new();
}

public class UpdateCustomerDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNo { get; set; }
    public string? GSTNo { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;
}

public class CreateCustomerDeliveryAddressDto
{
    public int BranchId { get; set; }
    public int CustomerId { get; set; }
    public string AddressType { get; set; } = "Shipping";
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public int? StateId { get; set; }
    public string Country { get; set; } = "India";
    public string? Pincode { get; set; }
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
}

public class UpdateCustomerDeliveryAddressDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int CustomerId { get; set; }
    public string AddressType { get; set; } = "Shipping";
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public int? StateId { get; set; }
    public string Country { get; set; } = "India";
    public string? Pincode { get; set; }
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
    public int UpdatedBy { get; set; } = 1;
}
