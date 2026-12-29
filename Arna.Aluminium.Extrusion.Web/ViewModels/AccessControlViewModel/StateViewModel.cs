using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class StateViewModel
{
    public int Id { get; set; }

    public int BranchId { get; set; } = 1;
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country Name is required")]
    [StringLength(100, ErrorMessage = "Country Name cannot exceed 100 characters")]
    public string CountryName { get; set; } = "India";

    public string CountryCode
    {
        get => CountryName;
        set => CountryName = value;
    }

    [Required(ErrorMessage = "State Code is required")]
    [StringLength(20, ErrorMessage = "State Code cannot exceed 20 characters")]
    public string StateCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "State Name is required")]
    [StringLength(100, ErrorMessage = "State Name cannot exceed 100 characters")]
    public string StateName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
