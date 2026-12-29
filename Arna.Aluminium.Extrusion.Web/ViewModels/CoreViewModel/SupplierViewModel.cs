using System;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class SupplierViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a branch")]
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Supplier Code is required")]
    [StringLength(50, ErrorMessage = "Supplier Code cannot exceed 50 characters")]
    public string SupplierCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Supplier Name is required")]
    [StringLength(200, ErrorMessage = "Supplier Name cannot exceed 200 characters")]
    public string SupplierName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact Person is required")]
    [StringLength(100, ErrorMessage = "Contact Person cannot exceed 100 characters")]
    public string ContactPerson { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email Address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address (e.g. vendor@supplier.com)")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number is required")]
    [RegularExpression(@"^[+0-9\s\-()]{7,20}$", ErrorMessage = "Please enter a valid phone number (e.g. +91 98765 43210)")]
    [StringLength(50, ErrorMessage = "Phone cannot exceed 50 characters")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Office & Plant Address is required")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "GST Number is required")]
    [RegularExpression(@"^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[0-9A-Za-z]{1}[Zz][0-9A-Za-z]{1}$", ErrorMessage = "Invalid GST format (e.g. 24AAACV1234F1Z5)")]
    [StringLength(50, ErrorMessage = "GST Number cannot exceed 50 characters")]
    public string GstNumber { get; set; } = string.Empty;

    [RegularExpression(@"^[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}$", ErrorMessage = "Invalid PAN format (e.g. AAACV1234F)")]
    [StringLength(50, ErrorMessage = "PAN Number cannot exceed 50 characters")]
    public string? PanNumber { get; set; }

    [Required(ErrorMessage = "Payment Terms are required")]
    [StringLength(100, ErrorMessage = "Payment Terms cannot exceed 100 characters")]
    public string PaymentTerms { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; }
}

