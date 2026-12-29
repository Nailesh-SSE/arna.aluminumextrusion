using System.ComponentModel.DataAnnotations;
using Arna.Aluminium.Extrusion.Share.Enums;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class UserViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required")]
    public string LastName { get; set; } = string.Empty;

    public string FullName
    {
        get => string.IsNullOrWhiteSpace(LastName) ? FirstName : $"{FirstName} {LastName}".Trim();
        set
        {
            var parts = (value ?? "").Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            FirstName = parts.Length > 0 ? parts[0] : "";
            LastName = parts.Length > 1 ? parts[1] : "";
        }
    }

    [Required(ErrorMessage = "Username is required")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email Address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string EmailId { get; set; } = string.Empty;
    public string Email { get => EmailId; set => EmailId = value; }

    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Contact Number is required")]
    [RegularExpression(@"^(0|\+91[\-\s]?)?[6-9]\d{9}$", ErrorMessage = "Please enter a valid 10-digit contact number (e.g. 9876543210 or +91 9876543210)")]
    [StringLength(20, ErrorMessage = "Contact Number cannot exceed 20 characters")]
    public string ContactNo { get; set; } = string.Empty;
    public string PhoneNumber { get => ContactNo; set => ContactNo = value; }

    public bool IsLoginAllowed { get; set; } = true;
    public string? UserType { get; set; }

    public int RoleId { get; set; } = 1;
    public string RoleName { get; set; } = string.Empty;

    public int? BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public bool IsGlobal { get; set; } = false;

    /// <summary>Primary plant on Users row (first of SelectedPlantIds or null for Branch-wide).</summary>
    public int? PlantId { get; set; }

    /// <summary>Branch-wide or Plant-restricted access scope.</summary>
    public AccessScope AccessScope { get; set; } = AccessScope.Branch;

    /// <summary>Multi-plant dropdown selections for Plant-scoped users.</summary>
    public List<int> SelectedPlantIds { get; set; } = new() { 0 };

    public string PlantNamesDisplay { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

