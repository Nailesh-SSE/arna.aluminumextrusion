using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class BranchViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch Name is required")]
    [StringLength(150, ErrorMessage = "Branch Name cannot exceed 150 characters")]
    public string Name { get; set; } = string.Empty;
    public string BranchName { get => Name; set => Name = value; }

    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid Phone Number")]
    public string PhoneNo { get; set; } = string.Empty;
    public string PhoneNumber { get => PhoneNo; set => PhoneNo = value; }

    [Required(ErrorMessage = "Address Line 1 is required")]
    public string Address1 { get; set; } = string.Empty;
    public string BranchAddress { get => Address1; set => Address1 = value; }
    public string Address2 { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid State")]
    public int? StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pincode is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be a 6-digit number")]
    public string Pincode { get; set; } = string.Empty;

    [Required(ErrorMessage = "GST Number is required")]
    [RegularExpression(@"^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[0-9A-Za-z]{1}[Zz][0-9A-Za-z]{1}$", ErrorMessage = "Invalid GST Number format (e.g. 24ABCDE1234F1Z5)")]
    public string GSTNo { get; set; } = string.Empty;
    public string GSTNumber { get => GSTNo; set => GSTNo = value; }
    public string PANNumber { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactPersonPhone { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
