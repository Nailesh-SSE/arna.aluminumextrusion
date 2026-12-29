using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class CustomerDeliveryAddressViewModel
{
    public int Id { get; set; }
    public int BranchId { get; set; } = 1;
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Address Type is required")]
    [StringLength(50, ErrorMessage = "Address Type cannot exceed 50 characters")]
    public string AddressType { get; set; } = "Shipping";

    [Required(ErrorMessage = "Address is required")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
    public string Address { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    public string? City { get; set; }

    public int? StateId { get; set; }
    public string? StateName { get; set; }

    [Required(ErrorMessage = "Country is required")]
    [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
    public string Country { get; set; } = "India";

    [StringLength(20, ErrorMessage = "Pincode cannot exceed 20 characters")]
    [RegularExpression(@"^(\d{6})?$", ErrorMessage = "Pincode must be a 6-digit number")]
    public string? Pincode { get; set; }

    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CustomerViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid branch")]
    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer Code is required")]
    [StringLength(50, ErrorMessage = "Customer Code cannot exceed 50 characters")]
    public string CustomerCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Business Name is required")]
    [StringLength(200, ErrorMessage = "Business Name cannot exceed 200 characters")]
    public string BusinessName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact Person Name is required")]
    [StringLength(200, ErrorMessage = "Contact Person Name cannot exceed 200 characters")]
    public string ContactPersonName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email Address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number is required")]
    [RegularExpression(@"^[+0-9\s\-()]{7,20}$", ErrorMessage = "Please enter a valid phone number (e.g. +91 98765 43210)")]
    [StringLength(50, ErrorMessage = "Phone Number cannot exceed 50 characters")]
    public string PhoneNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "GST Number is required")]
    [RegularExpression(@"^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[0-9A-Za-z]{1}[Zz][0-9A-Za-z]{1}$", ErrorMessage = "Invalid GST Number format (e.g. 24ABCDE1234F1Z5)")]
    [StringLength(50, ErrorMessage = "GST Number cannot exceed 50 characters")]
    public string GSTNo { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public List<CustomerDeliveryAddressViewModel> Addresses { get; set; } = new();
}
